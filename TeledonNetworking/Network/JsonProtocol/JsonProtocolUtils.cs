using TeledonModel.Domain;

namespace TeledonNetwork.Network.JsonProtocol;

public static class JsonProtocolUtils
{
    public static Request CreateLoginRequest(Volunteer volunteer) => new() { Type = RequestType.Login, Volunteer = volunteer };
    public static Request CreateLogoutRequest(Volunteer volunteer) => new() { Type = RequestType.Logout, Volunteer = volunteer };
    public static Request CreateGetAllCasesRequest() => new() { Type = RequestType.GetAllCases };
    public static Request CreateGetAllDonorsRequest() => new() { Type = RequestType.GetAllDonors };
    public static Request CreateFindDonorsByNameRequest(string name) => new() { Type = RequestType.FindDonorsByName, Name = name };
    public static Request CreateSaveDonationRequest(Donation donation) => new() { Type = RequestType.SaveDonation, Donation = donation };
    public static Request CreateUpdateDonorRequest(Donor donor) => new() { Type = RequestType.UpdateDonor, Donor = donor };
    public static Request CreateSaveDonorRequest(Donor donor) => new() { Type = RequestType.SaveDonor, Donor = donor };

    public static Response CreateOkResponse() => new() { Type = ResponseType.Ok };
    public static Response CreateErrorResponse(string message) => new() { Type = ResponseType.Error, ErrorMessage = message };
    public static Response CreateLoginResponse(Volunteer volunteer) => new() { Type = ResponseType.Ok, Volunteer = volunteer };
    public static Response CreateGetAllCasesResponse(CharityCase[] cases) => new() { Type = ResponseType.GetAllCases, Cases = cases };
    public static Response CreateGetAllDonorsResponse(Donor[] donors) => new() { Type = ResponseType.GetAllDonors, Donors = donors };
    public static Response CreateFindDonorsByNameResponse(Donor[] donors) => new() { Type = ResponseType.FindDonorsByName, Donors = donors };
    public static Response CreateSaveDonorResponse(Donor donor) => new() { Type = ResponseType.Ok, Donor = donor };

    public static Response CreateCasesUpdatedResponse(CharityCase updatedCase) => new() { Type = ResponseType.CasesUpdated, UpdatedCharityCase = updatedCase };
    public static Response CreateDonorUpdatedResponse(Donor updatedDonor) => new() { Type = ResponseType.DonorUpdated, UpdatedDonor = updatedDonor };
}