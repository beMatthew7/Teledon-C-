namespace Teledon.Service;

public class CharityCaseService
{
    private readonly ICharityCaseRepository _charityCaseRepository;
    
    public CharityCaseService(ICharityCaseRepository charityCaseRepository)
    {
        _charityCaseRepository = charityCaseRepository;
    }
    
    public IEnumerable<CharityCase> GetAllCharityCases()
    {
        return _charityCaseRepository.FindAll();
    }
    
    public CharityCase UpdateCharityCase(CharityCase charityCase)
    {
        return _charityCaseRepository.Update(charityCase);
    }
}