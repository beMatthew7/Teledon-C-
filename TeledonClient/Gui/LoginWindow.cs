using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using TeledonClient.GUI;
using TeledonModel.Domain;
using TeledonServices.Services;

namespace TeledonClient.Gui;

public class LoginWindow : Window
{
    private readonly LoginController _controller;
 
    private readonly TextBox _usernameField;
    private readonly TextBox _passwordField;
    private readonly TextBlock _lblError;
 
    public LoginWindow(ITeledonServices server)
    {
        _controller = new LoginController(server);
 
        Title  = "Login";
        Width  = 400;
        Height = 300;
 
        var layout = new StackPanel
        {
            Spacing             = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center
        };
 
        _usernameField = new TextBox { PlaceholderText = "Username", Width = 200 };
        _passwordField = new TextBox { Watermark = "Password", PasswordChar = '*' };
 
        _lblError = new TextBlock
        {
            Foreground          = Brushes.Red,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsVisible           = false,
            TextWrapping        = TextWrapping.Wrap
        };
 
        var loginBtn = new Button
        {
            Content             = "Login",
            HorizontalAlignment = HorizontalAlignment.Center
        };
 
        loginBtn.Click += OnLoginClick;
 
        layout.Children.Add(_usernameField);
        layout.Children.Add(_passwordField);
        layout.Children.Add(_lblError);
        layout.Children.Add(loginBtn);
 
        Content = layout;
    }
 
    private void OnLoginClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _lblError.IsVisible = false;
 
        try
        {
            var (volunteer, mainWindow) = _controller.Login(
                _usernameField.Text ?? "",
                _passwordField.Text ?? "");
 
            mainWindow.Show();
            Close();
        }
        catch (TeledonException ex)
        {
            _lblError.Text      = ex.Message;
            _lblError.IsVisible = true;
        }
        catch (Exception ex)
        {
            _lblError.Text      = "Connection error: " + ex.Message;
            _lblError.IsVisible = true;
        }
    }
}
 