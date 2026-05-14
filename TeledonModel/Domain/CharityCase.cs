using System.Text.Json.Serialization;

namespace TeledonModel.Domain;

public class CharityCase : Entity<long?>
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("totalAmount")]
    public double TotalAmount { get; set; }

    public CharityCase(string name, double totalAmount = 0)
    {
        Name = name;
        TotalAmount = totalAmount;
    }

    public CharityCase()
    {
        
    }

    public override string ToString()
    {
        return $"CharityCase{{id={Id}, name='{Name}', totalAmount={TotalAmount}}}";
    }
}