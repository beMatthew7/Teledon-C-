using System;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Teledon.Service;

namespace Teledon.GUI;

public class MainWindow : Window
{
    // Services
    private readonly CharityCaseService _charityCaseService;
    private readonly DonorService _donorService;
    private readonly DonationService _donationService;
    private readonly Volunteer _volunteer;

    // Models
    private readonly ObservableCollection<CharityCase> _charityCasesModel = new();
    private readonly ObservableCollection<Donor> _donorsModel = new();

    // Left – charity cases table
    private DataGrid _dgCharityCases = null!;

    // Left – donation form
    private TextBox _txtDonorFirstName = null!;
    private TextBox _txtDonorLastName  = null!;
    private TextBox _txtDonorAddress   = null!;
    private TextBox _txtDonorPhone     = null!;
    private TextBox _txtDonationAmount = null!;
    private TextBlock _lblStatus = null!;

    // Right – donors table
    private DataGrid _dgDonors = null!;

    // Right – search
    private TextBox _txtSearch = null!;

    // Right – donor edit form
    private TextBox _txtEditFirstName = null!;
    private TextBox _txtEditLastName  = null!;
    private TextBox _txtEditAddress   = null!;
    private TextBox _txtEditPhone     = null!;

    // State
    private CharityCase? _selectedCase;
    private Donor?       _selectedDonor;

    public MainWindow(
        Volunteer volunteer,
        CharityCaseService charityCaseService,
        DonorService donorService,
        DonationService donationService)
    {
        _volunteer          = volunteer;
        _charityCaseService = charityCaseService;
        _donorService       = donorService;
        _donationService    = donationService;

        Title  = "Teledon – Charity Manager";
        Width  = 1200;
        Height = 720;
        MinWidth  = 900;
        MinHeight = 600;

        InitComponent();
        LoadCharityCases();
        LoadAllDonors();
    }
    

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
        contentGrid.Children.Add(WithColumn(CreateLeftPanel(),  0));
        contentGrid.Children.Add(WithColumn(new GridSplitter
        {
            Width = 2,
            Background        = Brushes.LightGray,
            VerticalAlignment = VerticalAlignment.Stretch
        }, 1));
        contentGrid.Children.Add(WithColumn(CreateRightPanel(), 2));

        var root = new DockPanel();
        root.Children.Add(_lblStatus);    
        root.Children.Add(contentGrid);   

        Content = root;
    }

    // LEFT PANEL

    private Control CreateLeftPanel()
    {
        _dgCharityCases = new DataGrid
        {
            ItemsSource          = _charityCasesModel,
            AutoGenerateColumns  = false,
            IsReadOnly           = true,
            GridLinesVisibility  = DataGridGridLinesVisibility.All,
            HorizontalAlignment  = HorizontalAlignment.Stretch,
            VerticalAlignment    = VerticalAlignment.Stretch,
            Columns =
            {
                new DataGridTextColumn { Header = "ID",           Binding = new Binding("Id"),          Width = new DataGridLength(60) },
                new DataGridTextColumn { Header = "Name",         Binding = new Binding("Name"),         Width = new DataGridLength(1, DataGridLengthUnitType.Star) },
                new DataGridTextColumn { Header = "Total Amount", Binding = new Binding("TotalAmount"),  Width = new DataGridLength(110) }
            }
        };

        _dgCharityCases.SelectionChanged += (_, _) =>
        {
            _selectedCase = _dgCharityCases.SelectedItem as CharityCase;
            ClearDonationForm();
        };

        // Donation form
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
            RowDefinitions    = new RowDefinitions("Auto,Auto,Auto,Auto,Auto"),
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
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
            Spacing = 8,
            Children = { btnSave, btnClear }
        };

        var donationPanel = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                new TextBlock { Text = "New Donation", FontWeight = FontWeight.SemiBold },
                donationForm,
                donationButtons
            }
        };

        var leftStack = new Grid
        {
            RowDefinitions = new RowDefinitions("*,Auto"),
        };

        var casesHeader = new TextBlock
        {
            Text = "Charity Cases",
            FontWeight = FontWeight.SemiBold,
        };

        var casesBox = new DockPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        DockPanel.SetDock(casesHeader, Dock.Top);
        casesBox.Children.Add(casesHeader);
        casesBox.Children.Add(_dgCharityCases);

        Grid.SetRow(casesBox,     0);
        Grid.SetRow(donationPanel, 1);
        leftStack.Children.Add(casesBox);
        leftStack.Children.Add(donationPanel);

        return leftStack;
    }

    // RIGHT PANEL

    private Control CreateRightPanel()
    {
        // Donors table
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

        // Search bar
        _txtSearch = MakeTextBox("Search donor by name...");
        var btnSearch = new Button { Content = "Search" };
        btnSearch.Click        += (_, _) => HandleSearch();
        _txtSearch.KeyDown     += (_, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Enter) HandleSearch();
        };

        var searchBar = new Grid
        {
            ColumnDefinitions   = new ColumnDefinitions("*,Auto"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        Grid.SetColumn(_txtSearch, 0);
        Grid.SetColumn(btnSearch,  1);
        searchBar.Children.Add(_txtSearch);
        searchBar.Children.Add(btnSearch);

        // Donor edit form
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
            RowDefinitions    = new RowDefinitions("Auto,Auto,Auto,Auto"),
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        AddFormRow(donorForm, 0, "First Name:", _txtEditFirstName);
        AddFormRow(donorForm, 1, "Last Name:",  _txtEditLastName);
        AddFormRow(donorForm, 2, "Address:",    _txtEditAddress);
        AddFormRow(donorForm, 3, "Phone:",      _txtEditPhone);

        var donorButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children = { btnUpdate, btnClearDonor }
        };

        var donorEditPanel = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                new TextBlock { Text = "Donor Details", FontWeight = FontWeight.SemiBold },
                donorForm,
                donorButtons
            }
        };

        var rightStack = new Grid
        {
            RowDefinitions = new RowDefinitions("*,Auto,Auto"),
        };

        var donorsHeader = new TextBlock
        {
            Text = "Donors",
            FontWeight = FontWeight.SemiBold,
        };

        var donorsBox = new DockPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        DockPanel.SetDock(donorsHeader, Dock.Top);
        donorsBox.Children.Add(donorsHeader);
        donorsBox.Children.Add(_dgDonors);

        Grid.SetRow(donorsBox,     0);
        Grid.SetRow(searchBar,     1);
        Grid.SetRow(donorEditPanel, 2);
        rightStack.Children.Add(donorsBox);
        rightStack.Children.Add(searchBar);
        rightStack.Children.Add(donorEditPanel);

        return rightStack;
    }

    private void LoadCharityCases()
    {
        _charityCasesModel.Clear();
        foreach (var c in _charityCaseService.GetAllCharityCases())
            _charityCasesModel.Add(c);
    }

    private void LoadAllDonors()
    {
        _donorsModel.Clear();
        foreach (var d in _donorService.GetAllDonors())
            _donorsModel.Add(d);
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
            var firstName = _txtDonorFirstName.Text!.Trim();
            var lastName  = _txtDonorLastName.Text!.Trim();
            var address   = _txtDonorAddress.Text!.Trim();
            var phone     = _txtDonorPhone.Text!.Trim();
            var amount    = double.Parse(_txtDonationAmount.Text!.Trim());

            Donor donor;
            if (_selectedDonor != null
                && _selectedDonor.FirstName == firstName
                && _selectedDonor.LastName  == lastName)
            {
                donor = _selectedDonor;
            }
            else
            {
                donor = _donorService.SaveDonor(new Donor(firstName, lastName, address, phone));
                LoadAllDonors();
            }

            var donation = new Donation(_selectedCase, donor, amount)
            {
                Date = DateTime.Now
            };
            _donationService.SaveDonation(donation);

            _selectedCase.TotalAmount += amount;
            _charityCaseService.UpdateCharityCase(_selectedCase);

            ClearDonationForm();
            LoadCharityCases();
            ShowStatus( "Donation saved successfully.");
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

        var results = string.IsNullOrWhiteSpace(query)
            ? _donorService.GetAllDonors()
            : _donorService.FindDonorsByName(query);

        foreach (var d in results)
            _donorsModel.Add(d);

        ClearDonorForm();
    }

    private void HandleUpdateDonor()
    {
        if (_selectedDonor == null)
        {
            ShowStatus( "Please select a donor to update.", true);
            return;
        }
        if (!ValidateDonorForm()) return;

        _selectedDonor.FirstName   = _txtEditFirstName.Text!.Trim();
        _selectedDonor.LastName    = _txtEditLastName.Text!.Trim();
        _selectedDonor.Address     = _txtEditAddress.Text!.Trim();
        _selectedDonor.PhoneNumber = _txtEditPhone.Text!.Trim();

        try
        {
            _donorService.UpdateDonor(_selectedDonor);
            ClearDonorForm();
            HandleSearch();
            ShowStatus("Donor updated successfully.");
        }
        catch (Exception ex)
        {
            ShowStatus( $"Failed to update donor: {ex.Message}", true);
        }
    }

    //  HELPERS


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
        _selectedDonor = null;
        _dgDonors.SelectedItem = null;
    }

    private void ClearDonorForm()
    {
        _txtEditFirstName.Text = string.Empty;
        _txtEditLastName.Text  = string.Empty;
        _txtEditAddress.Text   = string.Empty;
        _txtEditPhone.Text     = string.Empty;
        _dgDonors.SelectedItem = null;
        _selectedDonor = null;
    }

    //LAYOUT UTILITIES

    private static TextBox MakeTextBox(string placeholder) =>
        new TextBox { Watermark = placeholder};

    private static void AddFormRow(Grid grid, int row, string labelText, Control input)
    {
        var label = new TextBlock
        {
            Text                = labelText,
            VerticalAlignment   = VerticalAlignment.Center, 
        };
        Grid.SetRow(label, row); Grid.SetColumn(label, 0);
        Grid.SetRow(input, row); Grid.SetColumn(input, 1);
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
        _lblStatus.Foreground = isError
            ? Brushes.Red   
            : Brushes.Green;  
        _lblStatus.IsVisible  = true;
    }
}