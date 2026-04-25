namespace TeledonClient.Gui;

using TeledonModel.Domain;
using TeledonServices;
using TeledonServices.Services;
 
public class MainController
{
    private readonly ITeledonServices _server;
 
    public MainController(ITeledonServices server)
    {
        _server = server;
    }
 

    public IEnumerable<CharityCase> GetAllCharityCases()
    {
        return _server.FindAllCharityCases();
    }
 

    public IEnumerable<Donor> GetAllDonors()
    {
        return _server.FindAllDonors();
    }
 

    public IEnumerable<Donor> SearchDonors(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return _server.FindAllDonors();
 
        return _server.FindDonorsByName(query);
    }
 

    public void SaveDonation(
        CharityCase selectedCase,
        string firstName, string lastName,
        string address, string phone,
        double amount,
        Donor? selectedDonor)
    {
        Donor donor;
 
        if (selectedDonor != null
            && selectedDonor.FirstName == firstName
            && selectedDonor.LastName  == lastName)
        {
            donor = selectedDonor;
        }
        else
        {
            donor = _server.SaveDonor(new Donor(firstName, lastName, address, phone));
        }
 
        var donation = new Donation(selectedCase, donor, amount)
        {
            Date = DateTime.Now
        };
 
        _server.SaveDonation(donation);
    }
 

    public void UpdateDonor(Donor donor,
        string firstName, string lastName,
        string address, string phone)
    {
        donor.FirstName   = firstName;
        donor.LastName    = lastName;
        donor.Address     = address;
        donor.PhoneNumber = phone;
 
        _server.UpdateDonor(donor);
    }

    public void Logout(Volunteer volunteer, ITeledonObserver observer)
    {
        _server.Logout(volunteer, observer);
    }
}