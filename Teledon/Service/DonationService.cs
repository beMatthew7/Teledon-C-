namespace Teledon.Service;

public class DonationService
{
    private readonly IDonationRepository _donationRepository;
    
    public DonationService(IDonationRepository donationRepository)
    {
        _donationRepository = donationRepository;
    }
    
    public Donation SaveDonation(Donation donation)
    {
        return _donationRepository.Save(donation);
    }
}