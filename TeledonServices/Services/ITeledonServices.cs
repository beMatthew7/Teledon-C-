using TeledonModel.Domain;

namespace TeledonServices.Services;

public interface ITeledonServices
{
    Volunteer Login(string username, string password, ITeledonObserver client);
    void Logout(Volunteer volunteer, ITeledonObserver client);
    
    IEnumerable<CharityCase> FindAllCharityCases();
    Donation SaveDonation(Donation donation);
    
    IEnumerable<Donor> FindAllDonors();
    IEnumerable<Donor> FindDonorsByName(string name);

    void UpdateDonor(Donor donor);
    void UpdateCharityCaseTotal(CharityCase charityCase);
    Donor SaveDonor(Donor donor);
}