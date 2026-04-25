using TeledonClient.GUI;
using TeledonModel.Domain;
using TeledonServices.Services;

namespace TeledonClient.Gui;

public class LoginController
{
    private readonly ITeledonServices _server;
 
    public LoginController(ITeledonServices server)
    {
        _server = server;
    }
    
    public (Volunteer volunteer, MainWindow mainWindow) Login(string username, string password)
    {
        var mainWindow = new MainWindow(_server, new MainController(_server));
 
        var volunteer = _server.Login(username, password, mainWindow);
 
        mainWindow.SetVolunteer(volunteer);
 
        return (volunteer, mainWindow);
    }
}