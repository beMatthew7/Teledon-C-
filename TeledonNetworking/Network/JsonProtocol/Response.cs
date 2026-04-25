using TeledonModel.Domain;

namespace TeledonNetwork.Network.JsonProtocol;

public class Response
{
    public ResponseType Type { get; set; }
    public string? ErrorMessage { get; set; }
    public Volunteer? Volunteer { get; set; }
    public CharityCase[]? Cases { get; set; }
    public Donor[]? Donors { get; set; }
    public Donor? Donor { get; set; }
    
    public CharityCase? UpdatedCharityCase { get; set; }
    public Donor? UpdatedDonor { get; set; }
}