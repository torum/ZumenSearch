using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.Configuration.Contracts;
using ZumenSearch.Infrastructure.DataAccess.Contracts;
using ZumenSearch.Presentation.Services.Contracts;
using ZumenSearch.Presentation.Shell.ViewModels;

namespace ZumenSearch.Presentation.Search.Views.Rent;

public sealed partial class LessorSearchPage : Page
{
    public MainViewModel ViewModel
    {
        get;
    }

    public RentLessorSearchCriteria SearchCriteria { get; } = new();

    public int PersonKindIndex
    {
        get => SearchCriteria.PersonKind switch { PersonKindType.Natural => 1, PersonKindType.Legal => 2, _ => 0 };
        set => SearchCriteria.PersonKind = value switch { 1 => PersonKindType.Natural, 2 => PersonKindType.Legal, _ => null };
    }

    private readonly INavigationService _navigationService;

    public LessorSearchPage()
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

        Grid.SetRow(PostalCodeTextBox, useTwoColumns ? 0 : 1);
        Grid.SetColumn(PostalCodeTextBox, useTwoColumns ? 1 : 0);
        Grid.SetRow(AddressTextBox, useTwoColumns ? 1 : 2);
        Grid.SetRow(RemarksTextBox, useTwoColumns ? 1 : 3);
        Grid.SetColumn(RemarksTextBox, useTwoColumns ? 1 : 0);
    }
}
