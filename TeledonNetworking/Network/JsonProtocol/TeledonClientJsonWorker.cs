using System.Net.Sockets;
using System.Text.Json;
using TeledonModel.Domain;
using TeledonServices.Services;

namespace TeledonNetwork.Network.JsonProtocol;
public class TeledonClientJsonWorker : ITeledonObserver
{
    private readonly ITeledonServices _server;
    private readonly TcpClient _connection;
    private readonly StreamReader _input;
    private readonly StreamWriter _output;
    private volatile bool _connected;
    private Volunteer? _loggedVolunteer;

    public TeledonClientJsonWorker(ITeledonServices server, TcpClient connection)
    {
        _server = server;
        _connection = connection;
        var stream = _connection.GetStream();
        _input = new StreamReader(stream);
        _output = new StreamWriter(stream) { AutoFlush = true }; 
        _connected = true;
    }

    public void Run() 
    {
        while (_connected)
        {
            try
            {
                string? requestLine = _input.ReadLine();
                if (requestLine == null)
                {
                    _connected = false;
                    break;
                }
                
                var request = JsonSerializer.Deserialize<Request>(requestLine);
                if (request != null)
                {
                    var response = HandleRequest(request);
                    if (response != null)
                    {
                        SendResponse(response);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Worker error: " + e.Message);
                _connected = false;
            }
        }

        if (_loggedVolunteer != null)
        {
            try { _server.Logout(_loggedVolunteer, this); }
            catch { }
        }

        _input.Close();
        _output.Close();
        _connection.Close();
    }


    public void CharityCaseUpdated(CharityCase updatedCharityCase)
    {
        var resp = JsonProtocolUtils.CreateCasesUpdatedResponse(updatedCharityCase);
        SendResponse(resp);
    }



    public void DonorUpdated(Donor updatedDonor)
    {
        var resp = JsonProtocolUtils.CreateDonorUpdatedResponse(updatedDonor);
        SendResponse(resp);
    }

    private Response HandleRequest(Request request)
    {
        try
        {
            switch (request.Type)
            {
                case RequestType.Login:
                    var logged = _server.Login(request.Volunteer!.Username, request.Volunteer.Password, this);
                    _loggedVolunteer = logged;
                    return JsonProtocolUtils.CreateLoginResponse(logged);

                case RequestType.Logout:
                    _server.Logout(request.Volunteer!, this);
                    _connected = false;
                    _loggedVolunteer = null;
                    return JsonProtocolUtils.CreateOkResponse();

                case RequestType.GetAllCases:
                    var cases = _server.FindAllCharityCases().ToArray();
                    return JsonProtocolUtils.CreateGetAllCasesResponse(cases);

                case RequestType.GetAllDonors:
                    var donors = _server.FindAllDonors().ToArray();
                    return JsonProtocolUtils.CreateGetAllDonorsResponse(donors);

                case RequestType.FindDonorsByName:
                    var filteredDonors = _server.FindDonorsByName(request.Name!).ToArray();
                    return JsonProtocolUtils.CreateFindDonorsByNameResponse(filteredDonors);

                case RequestType.SaveDonation:
                    _server.SaveDonation(request.Donation!);
                    return JsonProtocolUtils.CreateOkResponse();

                case RequestType.UpdateDonor:
                    _server.UpdateDonor(request.Donor!);
                    return JsonProtocolUtils.CreateOkResponse();

                case RequestType.SaveDonor:
                    var savedDonor = _server.SaveDonor(request.Donor!);
                    return JsonProtocolUtils.CreateSaveDonorResponse(savedDonor);

                default:
                    return JsonProtocolUtils.CreateErrorResponse("Unknown request type");
            }
        }
        catch (TeledonException e)
        {
            return JsonProtocolUtils.CreateErrorResponse(e.Message);
        }
    }

    private void SendResponse(Response response)
    {
        string responseLine = JsonSerializer.Serialize(response);
        lock (_output)
        {
            _output.WriteLine(responseLine);
        }
    }
}