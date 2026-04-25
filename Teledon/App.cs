using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Themes.Fluent;
using Microsoft.Extensions.Configuration;
using Teledon.GUI;
using Teledon.Service;

namespace Teledon;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
 
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true)
                .Build();

            var connString = configuration.GetConnectionString("DefaultConnection")!;
            var donorRepo = new DonorDbRepository(connString);
            var charityCaseRepo = new CharityCaseDbRepository(connString);
            var volunteerRepo   = new VolunteerDbRepository(connString);
            var donationRepo    = new DonationDbRepository(connString, donorRepo, charityCaseRepo);
            
            
            var volunteerService = new VolunteerService(volunteerRepo);
            var donorService     = new DonorService(donorRepo);
            var charityCaseService = new CharityCaseService(charityCaseRepo);
            var donationService  = new DonationService(donationRepo);

            desktop.MainWindow = new LoginWindow(volunteerService, donationService, charityCaseService, donorService);
        }

        base.OnFrameworkInitializationCompleted();
    }
}