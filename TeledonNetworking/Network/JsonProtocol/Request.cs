using TeledonModel.Domain;

namespace TeledonNetwork.Network.JsonProtocol;

public class Request
{
    public RequestType Type { get; set; }
    public Volunteer? Volunteer { get; set; }
    public Donation? Donation { get; set; }
    public Donor? Donor { get; set; }
    public string? Name { get; set; }
}