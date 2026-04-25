namespace Teledon.Service;

public class DonorService
{
    private readonly IDonorRepository _donorRepository;
    
    public DonorService(IDonorRepository donorRepository)
    {
        _donorRepository = donorRepository;
    }
    
    public IEnumerable<Donor> GetAllDonors()
    {
        return _donorRepository.FindAll();
    }
    
    public Donor SaveDonor(Donor donor)
    {
        return _donorRepository.Save(donor);
    }
    
    public IEnumerable<Donor> FindDonorsByName(string nameSubstring)
    {
        return _donorRepository.FindByNameContaining(nameSubstring);
    }
    
    public Donor UpdateDonor(Donor donor)
    {
        return _donorRepository.Update(donor);
    }
}