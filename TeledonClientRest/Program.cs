using System.Net.Http.Json;
using TeledonClient.Rest;
using TeledonModel.Domain;

class Program
{
    static HttpClient client = new HttpClient(new LoggingHandler(new HttpClientHandler()));
    private static string URL = "http://localhost:8080/teledon/charity-cases";

    public static async Task Main(string[] args)
    {
        try
        {
            Console.WriteLine("TEST CREATE");
            var newCase = new CharityCase { Name = "Caz Test CSharp", TotalAmount = 4500.0 };
            var res1 = await client.PostAsJsonAsync(URL, newCase);
            var result = await res1.Content.ReadFromJsonAsync<CharityCase>();
            long id = result.Id.Value;

            Console.WriteLine("TEST GET BY ID");
            await client.GetAsync($"{URL}/{id}");

            Console.WriteLine("TEST UPDATE");
            result.Name = "Nume Actualizat CSharp";
            await client.PutAsJsonAsync($"{URL}/{id}", result);

            Console.WriteLine("TEST GET ALL");
            await client.GetAsync(URL);

            Console.WriteLine("TEST GET FILTERED (maxAmount=5000)");
            await client.GetAsync($"{URL}?maxAmount=5000");

            Console.WriteLine("TEST DELETE");
            await client.DeleteAsync($"{URL}/{id}");

            Console.WriteLine("TEST VERIFICARE FINALA");
            await client.GetAsync($"{URL}/{id}");
        }
        catch (Exception e)
        {
            Console.WriteLine("Eroare: " + e.Message);
        }
    }
}