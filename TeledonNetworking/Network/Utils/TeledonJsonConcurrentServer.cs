using System.Net.Sockets;
using TeledonNetwork.Network.JsonProtocol;
using TeledonServices.Services;

namespace TeledonNetwork.Network.Utils;

public class TeledonJsonConcurrentServer : AbstractServer
{
    private readonly ITeledonServices _teledonServices;

    public TeledonJsonConcurrentServer(int port, ITeledonServices services) : base(port)
    {
        _teledonServices = services;
    }

    protected override void ProcessRequest(TcpClient client)
    {
        var worker = new TeledonClientJsonWorker(_teledonServices, client);
        
        
        Task.Run(() => worker.Run());
    }
}