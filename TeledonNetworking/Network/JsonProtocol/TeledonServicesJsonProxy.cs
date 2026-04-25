using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json;
using TeledonModel.Domain;
using TeledonServices.Services;

namespace TeledonNetwork.Network.JsonProtocol;

public class TeledonServicesJsonProxy : ITeledonServices
{
    private readonly string _host;
    private readonly int _port;
    private ITeledonObserver? _client;
    private StreamReader? _input;
    private StreamWriter? _output;
    private TcpClient? _connection;
    

    private readonly BlockingCollection<Response> _qresponses;
    private volatile bool _finished;

    public TeledonServicesJsonProxy(string host, int port)
    {
        _host = host;
        _port = port;
        _qresponses = new BlockingCollection<Response>();
    }

    public Volunteer Login(string username, string password, ITeledonObserver client)
    {
        InitializeConnection();
        var vol = new Volunteer(username, password);
        var req = JsonProtocolUtils.CreateLoginRequest(vol);
        SendRequest(req);
        
        var response = ReadResponse();
        if (response.Type == ResponseType.Ok)
        {
            _client = client;
            return response.Volunteer!;
        }
        CloseConnection();
        throw new TeledonException(response.ErrorMessage!);
    }

    public void Logout(Volunteer volunteer, ITeledonObserver client)
    {
        var req = JsonProtocolUtils.CreateLogoutRequest(volunteer);
        SendRequest(req);
        var response = ReadResponse();
        CloseConnection();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
    }

    public IEnumerable<CharityCase> FindAllCharityCases()
    {
        var req = JsonProtocolUtils.CreateGetAllCasesRequest();
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
        return response.Cases!;
    }

    public IEnumerable<Donor> FindAllDonors()
    {
        var req = JsonProtocolUtils.CreateGetAllDonorsRequest();
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
        return response.Donors!;
    }

    public IEnumerable<Donor> FindDonorsByName(string name)
    {
        var req = JsonProtocolUtils.CreateFindDonorsByNameRequest(name);
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
        return response.Donors!;
    }

    public Donation SaveDonation(Donation donation)
    {
        var req = JsonProtocolUtils.CreateSaveDonationRequest(donation);
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
        return donation;
    }

    public void UpdateDonor(Donor donor)
    {
        var req = JsonProtocolUtils.CreateUpdateDonorRequest(donor);
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
    }

    public void UpdateCharityCaseTotal(CharityCase charityCase) { }

    public Donor SaveDonor(Donor donor)
    {
        var req = JsonProtocolUtils.CreateSaveDonorRequest(donor);
        SendRequest(req);
        var response = ReadResponse();
        if (response.Type == ResponseType.Error) throw new TeledonException(response.ErrorMessage!);
        return response.Donor!;
    }


    private void InitializeConnection()
    {
        try
        {
            _connection = new TcpClient(_host, _port);
            var stream = _connection.GetStream();
            _output = new StreamWriter(stream) { AutoFlush = true };
            _input = new StreamReader(stream);
            _finished = false;
            StartReader();
        }
        catch (Exception e)
        {
            throw new TeledonException("Connection error: " + e.Message);
        }
    }

    private void StartReader()
    {
        var thread = new Thread(RunReader);
        thread.Start();
    }

    private void SendRequest(Request request)
    {
        try
        {
            string reqLine = JsonSerializer.Serialize(request);
            _output!.WriteLine(reqLine);
        }
        catch (Exception e)
        {
            throw new TeledonException("Error sending request: " + e.Message);
        }
    }

    private Response ReadResponse()
    {
        try { return _qresponses.Take(); }
        catch (Exception e) { throw new TeledonException("Reading error: " + e.Message); }
    }

    private void CloseConnection()
    {
        _finished = true;
        try
        {
            _input?.Close();
            _output?.Close();
            _connection?.Close();
            _client = null;
        }
        catch (Exception e) { Console.WriteLine(e); }
    }

    private bool IsUpdate(Response response) => 
        response.Type == ResponseType.CasesUpdated || response.Type == ResponseType.DonorUpdated;

    private void HandleUpdate(Response response)
    {
        if (response.Type == ResponseType.CasesUpdated)
            _client?.CharityCaseUpdated(response.UpdatedCharityCase!);
        if (response.Type == ResponseType.DonorUpdated)
            _client?.DonorUpdated(response.UpdatedDonor!);
    }

    private void RunReader()
    {
        while (!_finished)
        {
            try
            {
                string? responseLine = _input!.ReadLine();
                if (responseLine == null) continue;
                
                var response = JsonSerializer.Deserialize<Response>(responseLine);
                if (response != null)
                {
                    if (IsUpdate(response))
                        HandleUpdate(response);
                    else
                        _qresponses.Add(response);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Reader error: " + e.Message);
            }
        }
    }
}