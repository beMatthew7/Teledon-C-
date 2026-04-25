using Avalonia.Media;
using Teledon.Service;

namespace Teledon.GUI;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;
public class LoginWindow : Window
{
    private readonly VolunteerService _volunteerService;
    private readonly DonationService _donationService;
    private readonly CharityCaseService _charityCaseService;
    private readonly DonorService _donorService;

    private readonly TextBox _usernameField;
    private readonly TextBox _passwordField;

    private readonly TextBlock _lblError;
    
    public LoginWindow(VolunteerService volunteerService, DonationService donationService, CharityCaseService charityCaseService, DonorService donorService)
    {
        _volunteerService = volunteerService;
        _donationService = donationService;
        _charityCaseService = charityCaseService;
        _donorService = donorService;
        
        Title = "Login";
        Width = 400;
        Height = 300;

        var layout = new StackPanel
        {
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
                
        };

        _usernameField = new TextBox
        {
            Watermark = "Username",
            Width = 200


        };
        _passwordField = new TextBox
        {
            Watermark = "Password",
            PasswordChar = '*',
        };

        _lblError = new TextBlock
        {
            Foreground = Brushes.Red,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsVisible = false
        };

        var loginBtn = new Button
        {
            Content = "Login",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        
        loginBtn.Click += OnLoginClick;
        layout.Children.Add(_usernameField);
        layout.Children.Add(_passwordField);
        layout.Children.Add(_lblError);
        layout.Children.Add(loginBtn);

        this.Content = layout;

    }

    private void OnLoginClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _lblError.IsVisible = false;

        try
        {
            var volunteer = _volunteerService.Login(_usernameField.Text, _passwordField.Text);
            _lblError.IsVisible = false;
            _usernameField.Clear();
            _passwordField.Clear();
            var mainWindow = new MainWindow(volunteer, _charityCaseService, _donorService, _donationService);
            mainWindow.Show();
            this.Close();
            


        }
        catch (Exception ex)
        {
            _lblError.Text = "Username or password is wrong!";
            _lblError.IsVisible = true;
        }
    }
    
}