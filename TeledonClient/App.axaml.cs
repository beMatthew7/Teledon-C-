using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System;
using TeledonClient.Gui;
using TeledonClient.GUI;
using TeledonNetwork.Network.Grpc;
using TeledonNetwork.Network.JsonProtocol;

namespace TeledonClient;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            string serverIP = "127.0.0.1"; 
            int serverPort = 55557; 

            try
            {
                Console.WriteLine($"Connecting to server at {serverIP}:{serverPort}...");

                var serverProxy = new TeledonGrpcProxy(serverIP, serverPort);

                desktop.MainWindow = new LoginWindow(serverProxy);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nu m-am putut conecta la server: " + ex.Message);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}