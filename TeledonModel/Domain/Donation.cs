namespace TeledonModel.Domain;

public class Donation : Entity<long>
{
    public double Amount { get; set; }
    public DateTime Date { get; set; }
    public Donor Donor { get; set; }
    public CharityCase CharityCase { get; set; }

    public Donation(CharityCase charityCase, Donor donor, double amount)
    {
        CharityCase = charityCase;
        Donor = donor;
        Date = DateTime.Now; // Echivalentul lui LocalDateTime.now()
        Amount = amount;
    }

    public Donation()
    {
        
    }

    public override string ToString()
    {
        return $"Donation{{id={Id}, amount={Amount}, date={Date}, donor={Donor}, charityCase={CharityCase}}}";
    }
}