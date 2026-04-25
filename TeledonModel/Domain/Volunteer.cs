namespace TeledonModel.Domain;

public class Volunteer : Entity<long>
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    public Volunteer(string username, string password, string firstName, string lastName, string email, string phoneNumber)
    {
        Username = username;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public Volunteer()
    {
        
    }
    
    public Volunteer(string username, string password)
    {
        Username = username;
        Password = password;
        FirstName = "";
        LastName = "";
        Email = "";
        PhoneNumber = "";
    }

    public override string ToString()
    {
        return $"Volunteer{{id={Id}, username='{Username}', firstName='{FirstName}', lastName='{LastName}'}}";
    }
}