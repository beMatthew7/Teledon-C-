namespace TeledonModel.Domain;

public class Donor : Entity<long>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }

    public Donor(string firstName, string lastName, string address, string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Address = address;
        PhoneNumber = phoneNumber;
    }

    public Donor()
    {
        
    }

    public override string ToString()
    {
        return $"Donor{{id={Id}, firstName='{FirstName}', lastName='{LastName}', address='{Address}', phoneNumber='{PhoneNumber}'}}";
    }
}