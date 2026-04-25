using System.Collections.Concurrent;
using TeledonModel.Domain;
using TeledonPersistence.Repository;
using TeledonServices.Services;

namespace TeledonServer.Service;

public class TeledonServicesImpl : ITeledonServices
{
    private readonly IVolunteerRepository _volunteerRepository;
    private readonly IDonorRepository _donorRepository;
    private readonly IDonationRepository _donationRepository;
    private readonly ICharityCaseRepository _charityCaseRepository;

    private readonly ConcurrentDictionary<long, ITeledonObserver> _loggedVolunteers;

    public TeledonServicesImpl(
        IVolunteerRepository volunteerRepository, 
        IDonorRepository donorRepository, 
        IDonationRepository donationRepository, 
        ICharityCaseRepository charityCaseRepository)
    {
        _volunteerRepository = volunteerRepository;
        _donorRepository = donorRepository;
        _donationRepository = donationRepository;
        _charityCaseRepository = charityCaseRepository;
        _loggedVolunteers = new ConcurrentDictionary<long, ITeledonObserver>();
    }

    public Volunteer Login(string username, string password, ITeledonObserver client)
    {
        var volunteer = _volunteerRepository.FindByUsername(username);
        if (volunteer == null || !PasswordUtils.VerifyPassword(password, volunteer.Password))
        {
            throw new Exception("Invalid username or password.");
        }

        _loggedVolunteers.TryAdd(volunteer.Id,client);
        return volunteer;
    }

    public void Logout(Volunteer volunteer, ITeledonObserver client)
    {
        if (!_loggedVolunteers.ContainsKey(volunteer.Id))
        {
            throw new TeledonException("Volunteer not logged in.");
        }
        _loggedVolunteers.TryRemove(volunteer.Id, out _);
    }

    public IEnumerable<CharityCase> FindAllCharityCases()
    {
        return _charityCaseRepository.FindAll();
    }

    public Donation SaveDonation(Donation donation)
    {
        Donation savedDonation = _donationRepository.Save(donation);
        
        CharityCase charityCase = donation.CharityCase!;
        charityCase.TotalAmount += donation.Amount;
        _charityCaseRepository.Update(charityCase);

        foreach (var observer in _loggedVolunteers.Values)
        {

            Task.Run(() => 
            {
                try
                {
                    observer.CharityCaseUpdated(charityCase);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error notifying volunteer: " + e.Message);
                }
            });
        }
        return savedDonation;
    }

    public IEnumerable<Donor> FindAllDonors()
    {
        return _donorRepository.FindAll();
    }

    public IEnumerable<Donor> FindDonorsByName(string name)
    {
        return _donorRepository.FindByNameContaining(name);
    }

    public void UpdateDonor(Donor donor)
    {
        _donorRepository.Update(donor);
        NotifyDonorsUpdated(donor);
    }

    public void UpdateCharityCaseTotal(CharityCase charityCase)
    {
        _charityCaseRepository.Update(charityCase);
    }

    public Donor SaveDonor(Donor donor)
    {
        Donor savedDonor = _donorRepository.Save(donor);
        NotifyDonorsUpdated(savedDonor);
        return savedDonor;
    }
    private void NotifyDonorsUpdated(Donor donor)
    {
        foreach (var client in _loggedVolunteers.Values)
        {
            Task.Run(() => 
            {
                try
                {
                    client.DonorUpdated(donor);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Eroare la notificarea unui client: " + e.Message);
                }
            });
        }
    }
}