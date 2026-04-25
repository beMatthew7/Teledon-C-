using Avalonia;
using log4net.Config;

namespace Teledon;

class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>() 
            .UsePlatformDetect()
            .LogToTrace();
}