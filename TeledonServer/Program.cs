using Microsoft.Extensions.Configuration;
using TeledonNetwork.Network.Utils;
using TeledonPersistence.Repository;
using TeledonServer.Service;

namespace TeledonServer;

class Program
{
    static void Main(string[] args)
    {
        const int Port = 55557;

 
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", false, true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")!;
        Console.WriteLine("Server properties loaded. Connection String: " + connectionString);

        var volunteerRepo = new VolunteerDbRepository(connectionString);
        var charityCaseRepo = new CharityCaseDbRepository(connectionString);
        var donorRepo = new DonorDbRepository(connectionString);

        var donationRepo = new DonationDbRepository(connectionString,donorRepo, charityCaseRepo); 

        var services = new TeledonServicesImpl(
            volunteerRepo, donorRepo, donationRepo, charityCaseRepo);

        AbstractServer server = new TeledonJsonConcurrentServer(Port, services);

        try
        {
            server.Start();
        }
        catch (Exception e)
        {
            Console.WriteLine("Error starting server: " + e.Message);
        }
    }
}