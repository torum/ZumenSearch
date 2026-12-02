using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using ZumenSearch.Presentation.Features.Rent.Parkings.Models;
using ZumenSearch.Infrastructure.Configuration.Contracts;
using ZumenSearch.Infrastructure.DataAccess.Contracts;
using ZumenSearch.Presentation.Services.Contracts;
using ZumenSearch.Presentation.Shell.ViewModels;

namespace ZumenSearch.Presentation.Search.Views.Rent;

public sealed partial class ParkingSearchPage : Page
{
    public MainViewModel ViewModel
    {
        get;
    }

    public ListingSearchCriteria SearchCriteria { get; } = new();

    private readonly INavigationService _navigationService;

    public ParkingSearchPage()
    {
        ViewModel = App.GetService<MainViewModel>();
        _navigationService = App.GetService<INavigationService>();

        InitializeComponent();

        this.Loaded += Page_Loaded;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        this.KeywordTextBox.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
    }

    private void BasicFieldsGrid_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool useTwoColumns = e.NewSize.Width >= 640;
        BasicSecondColumn.Width = useTwoColumns ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        BasicFieldsGrid.ColumnSpacing = useTwoColumns ? 16 : 0;

        Grid.SetRow(AddressTextBox, useTwoColumns ? 0 : 1);
        Grid.SetColumn(AddressTextBox, useTwoColumns ? 1 : 0);
        Grid.SetRow(StationTextBox, useTwoColumns ? 1 : 2);
        Grid.SetRow(LineTextBox, useTwoColumns ? 1 : 3);
        Grid.SetColumn(LineTextBox, useTwoColumns ? 1 : 0);
        Grid.SetRow(LessorTextBox, useTwoColumns ? 2 : 4);
        Grid.SetRow(RealEstateIdTextBox, useTwoColumns ? 2 : 5);
        Grid.SetColumn(RealEstateIdTextBox, useTwoColumns ? 1 : 0);
    }
}
