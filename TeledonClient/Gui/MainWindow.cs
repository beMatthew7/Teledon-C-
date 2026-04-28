using System;
using System.Linq;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using TeledonClient.Gui;
using TeledonModel.Domain;
using TeledonServices;
using TeledonServices.Services;

namespace TeledonClient.GUI;

public class MainWindow : Window, ITeledonObserver
{
    // Controller
    private readonly MainController _controller;
 
    // State
    private Volunteer?   _volunteer;
    private CharityCase? _selectedCase;
    private Donor?       _selectedDonor;
 
    // Models
    private readonly ObservableCollection<CharityCase> _charityCasesModel = new();
    private readonly ObservableCollection<Donor>       _donorsModel       = new();
 
    // Left – charity cases table
    private DataGrid _dgCharityCases = null!;
 
    // Left – donation form
    private TextBox   _txtDonorFirstName = null!;
    private TextBox   _txtDonorLastName  = null!;
    private TextBox   _txtDonorAddress   = null!;
    private TextBox   _txtDonorPhone     = null!;
    private TextBox   _txtDonationAmount = null!;
    private TextBlock _lblStatus         = null!;
 
    // Right – donors table
    private DataGrid _dgDonors = null!;
 
    // Right – search
    private TextBox _txtSearch = null!;
 
    // Right – donor edit form
    private TextBox _txtEditFirstName = null!;
    private TextBox _txtEditLastName  = null!;
    private TextBox _txtEditAddress   = null!;
    private TextBox _txtEditPhone     = null!;
 
    public MainWindow(ITeledonServices server, MainController controller)
    {
        _controller = controller;
 
        Title     = "Teledon – Charity Manager";
        Width     = 1200;
        Height    = 720;
        MinWidth  = 900;
        MinHeight = 600;
        
        this.Closing += OnWindowClosing;
        InitComponent();
    }
 
    public void SetVolunteer(Volunteer volunteer)
    {
        _volunteer = volunteer;
        LoadCharityCases();
        LoadAllDonors();
    }
 
    //  UI CONSTRUCTION
    private void InitComponent()
    {
        _lblStatus = new TextBlock
        {
            Text                = "",
            IsVisible           = false,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin              = new Thickness(12, 6)
        };
        DockPanel.SetDock(_lblStatus, Dock.Bottom);
 
        var contentGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto,*"),
            Margin            = new Thickness(12)
        };
        contentGrid.Children.Add(WithColumn(CreateLeftPanel(), 0));
        contentGrid.Children.Add(WithColumn(new GridSplitter
        {
            Width             = 2,
            Background        = Brushes.LightGray,
            VerticalAlignment = VerticalAlignment.Stretch
        }, 1));
        contentGrid.Children.Add(WithColumn(CreateRightPanel(), 2));
 
        var root = new DockPanel();
        root.Children.Add(_lblStatus);
        root.Children.Add(contentGrid);
 
        Content = root;
    }
 
    private Control CreateLeftPanel()
    {
        _dgCharityCases = new DataGrid
        {
            ItemsSource         = _charityCasesModel,
            AutoGenerateColumns = false,
            IsReadOnly          = true,
            GridLinesVisibility = DataGridGridLinesVisibility.All,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment   = VerticalAlignment.Stretch,
            Columns =
            {
                new DataGridTextColumn { Header = "ID",           Binding = new Binding("Id"),         Width = new DataGridLength(60) },
                new DataGridTextColumn { Header = "Name",         Binding = new Binding("Name"),        Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
                new DataGridTextColumn { Header = "Total Amount", Binding = new Binding("TotalAmount"), Width = new DataGridLength(110) }
            }
        };
 
        _dgCharityCases.SelectionChanged += (_, _) =>
        {
            _selectedCase = _dgCharityCases.SelectedItem as CharityCase;
            ClearDonationForm();
        };
 
        _txtDonorFirstName = MakeTextBox("First name");
        _txtDonorLastName  = MakeTextBox("Last name");
        _txtDonorAddress   = MakeTextBox("Address");
        _txtDonorPhone     = MakeTextBox("Phone number");
        _txtDonationAmount = MakeTextBox("Amount");
 
        var btnSave  = new Button { Content = "Save Donation" };
        var btnClear = new Button { Content = "Clear" };
        btnSave.Click  += (_, _) => HandleSaveDonation();
        btnClear.Click += (_, _) => ClearDonationForm();
 
        var donationForm = new Grid
        {
            RowDefinitions      = new RowDefinitions("Auto,Auto,Auto,Auto,Auto"),
            ColumnDefinitions   = new ColumnDefinitions("Auto,*"),
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        AddFormRow(donationForm, 0, "First Name:", _txtDonorFirstName);
        AddFormRow(donationForm, 1, "Last Name:",  _txtDonorLastName);
        AddFormRow(donationForm, 2, "Address:",    _txtDonorAddress);
        AddFormRow(donationForm, 3, "Phone:",      _txtDonorPhone);
        AddFormRow(donationForm, 4, "Amount:",     _txtDonationAmount);
 
        var donationButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing     = 8,
            Children    = { btnSave, btnClear }
        };
 
        var donationPanel = new StackPanel
        {
            Spacing  = 6,
            Children =
            {
                new TextBlock { Text = "New Donation", FontWeight = FontWeight.SemiBold },
                donationForm,
                donationButtons
            }
        };
 
        var leftStack = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
 
        var casesHeader = new TextBlock { Text = "Charity Cases", FontWeight = FontWeight.SemiBold };
        var casesBox    = new DockPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        DockPanel.SetDock(casesHeader, Dock.Top);
        casesBox.Children.Add(casesHeader);
        casesBox.Children.Add(_dgCharityCases);
 
        Grid.SetRow(casesBox,      0);
        Grid.SetRow(donationPanel, 1);
        leftStack.Children.Add(casesBox);
        leftStack.Children.Add(donationPanel);
 
        return leftStack;
    }
 
    private Control CreateRightPanel()
    {
        _dgDonors = new DataGrid
        {
            ItemsSource         = _donorsModel,
            AutoGenerateColumns = false,
            IsReadOnly          = true,
            GridLinesVisibility = DataGridGridLinesVisibility.All,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment   = VerticalAlignment.Stretch,
            Columns =
            {
                new DataGridTextColumn { Header = "ID",         Binding = new Binding("Id"),          Width = new DataGridLength(60) },
                new DataGridTextColumn { Header = "First Name", Binding = new Binding("FirstName"),   Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
                new DataGridTextColumn { Header = "Last Name",  Binding = new Binding("LastName"),    Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
                new DataGridTextColumn { Header = "Address",    Binding = new Binding("Address"),     Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
                new DataGridTextColumn { Header = "Phone",      Binding = new Binding("PhoneNumber"), Width = new DataGridLength(110) }
            }
        };
 
        _dgDonors.SelectionChanged += (_, _) =>
        {
            _selectedDonor = _dgDonors.SelectedItem as Donor;
            if (_selectedDonor != null)
            {
                PopulateDonorEditFields(_selectedDonor);
                _txtDonorFirstName.Text = _selectedDonor.FirstName;
                _txtDonorLastName.Text  = _selectedDonor.LastName;
                _txtDonorAddress.Text   = _selectedDonor.Address;
                _txtDonorPhone.Text     = _selectedDonor.PhoneNumber;
            }
        };
 
        _txtSearch = MakeTextBox("Search donor by name...");
        var btnSearch = new Button { Content = "Search" };
        btnSearch.Click    += (_, _) => HandleSearch();
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Enter) HandleSearch();
        };
 
        var searchBar = new Grid
        {
            ColumnDefinitions   = new ColumnDefinitions("*,Auto"),
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        Grid.SetColumn(_txtSearch, 0);
        Grid.SetColumn(btnSearch,  1);
        searchBar.Children.Add(_txtSearch);
        searchBar.Children.Add(btnSearch);
 
        _txtEditFirstName = MakeTextBox("First name");
        _txtEditLastName  = MakeTextBox("Last name");
        _txtEditAddress   = MakeTextBox("Address");
        _txtEditPhone     = MakeTextBox("Phone number");
 
        var btnUpdate     = new Button { Content = "Update Donor" };
        var btnClearDonor = new Button { Content = "Clear" };
        btnUpdate.Click     += (_, _) => HandleUpdateDonor();
        btnClearDonor.Click += (_, _) => ClearDonorForm();
 
        var donorForm = new Grid
        {
            RowDefinitions      = new RowDefinitions("Auto,Auto,Auto,Auto"),
            ColumnDefinitions   = new ColumnDefinitions("Auto,*"),
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        AddFormRow(donorForm, 0, "First Name:", _txtEditFirstName);
        AddFormRow(donorForm, 1, "Last Name:",  _txtEditLastName);
        AddFormRow(donorForm, 2, "Address:",    _txtEditAddress);
        AddFormRow(donorForm, 3, "Phone:",      _txtEditPhone);
 
        var donorButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing     = 8,
            Children    = { btnUpdate, btnClearDonor }
        };
 
        var donorEditPanel = new StackPanel
        {
            Spacing  = 6,
            Children =
            {
                new TextBlock { Text = "Donor Details", FontWeight = FontWeight.SemiBold },
                donorForm,
                donorButtons
            }
        };
 
        var rightStack = new Grid { RowDefinitions = new RowDefinitions("*,Auto,Auto") };
 
        var donorsHeader = new TextBlock { Text = "Donors", FontWeight = FontWeight.SemiBold };
        var donorsBox    = new DockPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        DockPanel.SetDock(donorsHeader, Dock.Top);
        donorsBox.Children.Add(donorsHeader);
        donorsBox.Children.Add(_dgDonors);
 
        Grid.SetRow(donorsBox,      0);
        Grid.SetRow(searchBar,      1);
        Grid.SetRow(donorEditPanel, 2);
        rightStack.Children.Add(donorsBox);
        rightStack.Children.Add(searchBar);
        rightStack.Children.Add(donorEditPanel);
 
        return rightStack;
    }
 
    
    //  OBSERVER
    public void CharityCaseUpdated(CharityCase updatedCharityCase)
    {
        Dispatcher.UIThread.Post(() =>
        {
            var existing = _charityCasesModel.FirstOrDefault(c => c.Id == updatedCharityCase.Id);
            if (existing != null)
                _charityCasesModel[_charityCasesModel.IndexOf(existing)] = updatedCharityCase;
        });
    }
 
    public void DonorUpdated(Donor updatedDonor)
    {
        Dispatcher.UIThread.Post(() =>
        {
            var existing = _donorsModel.FirstOrDefault(d => d.Id == updatedDonor.Id);
            if (existing != null)
                _donorsModel[_donorsModel.IndexOf(existing)] = updatedDonor;
            else
                _donorsModel.Add(updatedDonor);
        });
    }
 
    //  LOAD DATA
    private void LoadCharityCases()
    {
        _charityCasesModel.Clear();
        try
        {
            foreach (var c in _controller.GetAllCharityCases())
                _charityCasesModel.Add(c);
        }
        catch (Exception ex)
        {
            ShowStatus("Error loading cases: " + ex.Message, true);
        }
    }
 
    private void LoadAllDonors()
    {
        _donorsModel.Clear();
        try
        {
            foreach (var d in _controller.GetAllDonors())
                _donorsModel.Add(d);
        }
        catch (Exception ex)
        {
            ShowStatus("Error loading donors: " + ex.Message, true);
        }
    }
    
    private void HandleSaveDonation()
    {
        if (_selectedCase == null)
        {
            ShowStatus("Please select a charity case first.", true);
            return;
        }
        if (!ValidateDonationForm()) return;
 
        try
        {
            _controller.SaveDonation(
                _selectedCase,
                _txtDonorFirstName.Text!.Trim(),
                _txtDonorLastName.Text!.Trim(),
                _txtDonorAddress.Text!.Trim(),
                _txtDonorPhone.Text!.Trim(),
                double.Parse(_txtDonationAmount.Text!.Trim()),
                _selectedDonor);
 
            ClearDonationForm();
            ShowStatus("Donation saved successfully.");
        }
        catch (FormatException)
        {
            ShowStatus("Amount must be a valid number.", true);
        }
        catch (Exception ex)
        {
            ShowStatus($"Failed to save donation: {ex.Message}", true);
        }
    }
 
    private void HandleSearch()
    {
        var query = _txtSearch.Text?.Trim() ?? string.Empty;
        _donorsModel.Clear();
 
        try
        {
            foreach (var d in _controller.SearchDonors(query))
                _donorsModel.Add(d);
 
            ClearDonorForm();
        }
        catch (Exception ex)
        {
            ShowStatus("Search error: " + ex.Message, true);
        }
    }
 
    private void HandleUpdateDonor()
    {
        if (_selectedDonor == null)
        {
            ShowStatus("Please select a donor to update.", true);
            return;
        }
        if (!ValidateDonorForm()) return;
 
        try
        {
            _controller.UpdateDonor(
                _selectedDonor,
                _txtEditFirstName.Text!.Trim(),
                _txtEditLastName.Text!.Trim(),
                _txtEditAddress.Text!.Trim(),
                _txtEditPhone.Text!.Trim());
 
            ClearDonorForm();
            ShowStatus("Donor updated successfully.");
        }
        catch (Exception ex)
        {
            ShowStatus($"Failed to update donor: {ex.Message}", true);
        }
    }
 
    protected override void OnClosed(EventArgs e)
    {
        if (_volunteer != null)
        {
            try { _controller.Logout(_volunteer, this); }
            catch {  }
        }
        base.OnClosed(e);
    }
 
    //  UI HELPERS
    private void PopulateDonorEditFields(Donor donor)
    {
        _txtEditFirstName.Text = donor.FirstName;
        _txtEditLastName.Text  = donor.LastName;
        _txtEditAddress.Text   = donor.Address;
        _txtEditPhone.Text     = donor.PhoneNumber;
    }
 
    private bool ValidateDonationForm()
    {
        if (string.IsNullOrWhiteSpace(_txtDonorFirstName.Text)
            || string.IsNullOrWhiteSpace(_txtDonorLastName.Text)
            || string.IsNullOrWhiteSpace(_txtDonorAddress.Text)
            || string.IsNullOrWhiteSpace(_txtDonorPhone.Text)
            || string.IsNullOrWhiteSpace(_txtDonationAmount.Text))
        {
            ShowStatus("All donation fields are required.", true);
            return false;
        }
        return true;
    }
 
    private bool ValidateDonorForm()
    {
        if (string.IsNullOrWhiteSpace(_txtEditFirstName.Text)
            || string.IsNullOrWhiteSpace(_txtEditLastName.Text)
            || string.IsNullOrWhiteSpace(_txtEditAddress.Text)
            || string.IsNullOrWhiteSpace(_txtEditPhone.Text))
        {
            ShowStatus("All donor fields are required.", true);
            return false;
        }
        return true;
    }
 
    private void ClearDonationForm()
    {
        _txtDonorFirstName.Text = string.Empty;
        _txtDonorLastName.Text  = string.Empty;
        _txtDonorAddress.Text   = string.Empty;
        _txtDonorPhone.Text     = string.Empty;
        _txtDonationAmount.Text = string.Empty;
        _selectedDonor          = null;
        _dgDonors.SelectedItem  = null;
    }
 
    private void ClearDonorForm()
    {
        _txtEditFirstName.Text  = string.Empty;
        _txtEditLastName.Text   = string.Empty;
        _txtEditAddress.Text    = string.Empty;
        _txtEditPhone.Text      = string.Empty;
        _dgDonors.SelectedItem  = null;
        _selectedDonor          = null;
    }
 
    private static TextBox MakeTextBox(string placeholder) =>
        new TextBox { Watermark = placeholder };
 
    private static void AddFormRow(Grid grid, int row, string labelText, Control input)
    {
        var label = new TextBlock
        {
            Text              = labelText,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetRow(label, row);  Grid.SetColumn(label, 0);
        Grid.SetRow(input, row);  Grid.SetColumn(input, 1);
        grid.Children.Add(label);
        grid.Children.Add(input);
    }
 
    private static Control WithColumn(Control control, int col)
    {
        Grid.SetColumn(control, col);
        return control;
    }
 
    private void ShowStatus(string message, bool isError = false)
    {
        _lblStatus.Text       = message;
        _lblStatus.Foreground = isError ? Brushes.Red : Brushes.Green;
        _lblStatus.IsVisible  = true;
    }
    private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        try 
        {
            _controller.Logout(_volunteer, this); 
            Console.WriteLine("Logout efectuat cu succes la închiderea ferestrei.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la logout automat: " + ex.Message);
        }
    }
}