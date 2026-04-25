namespace Teledon.Service;

public class VolunteerService
{
    private readonly IVolunteerRepository _volunteerRepository;

    public VolunteerService(IVolunteerRepository volunteerRepository)
    {
        _volunteerRepository = volunteerRepository;
    }

    public Volunteer Login(string username, string password)
    {
        var volunteer = _volunteerRepository.FindByUsername(username);
        if (volunteer == null || !PasswordUtils.VerifyPassword(password, volunteer.Password))
        {
            throw new Exception("Invalid username or password.");
        }

        return volunteer;
    }
    
}