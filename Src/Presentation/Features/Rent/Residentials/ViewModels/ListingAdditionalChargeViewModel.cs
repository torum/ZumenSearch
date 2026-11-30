using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using ZumenSearch.Domain.Entities.Rent;
using ZumenSearch.Domain.ValueObjects;
using ZumenSearch.Presentation.Features.Rent;

namespace ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels;

public sealed partial class ListingAdditionalChargeViewModel : ObservableObject
{
    private readonly ListingAdditionalCharge _model;
    private string _name;
    private string _amountYen;
    private ListingChargeFrequencyTypeLabel _selectedFrequency;

    public ListingAdditionalChargeViewModel(ListingAdditionalCharge model, ListingViewModel parentViewModel)
    {
        _model = model;
        ParentViewModel = parentViewModel;
        _name = model.Name;
        _amountYen = model.AmountYen?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        _selectedFrequency = Frequencies.First(item => item.Key == model.Frequency);
    }

    public ListingViewModel ParentViewModel { get; }

    public IReadOnlyList<ListingChargeFrequencyTypeLabel> Frequencies { get; } = ListingChargeFrequencyTypeLabel.GetAll();

    public ListingAdditionalCharge Model => _model;

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                ParentViewModel.MarkAdditionalChargesDirty();
            }
        }
    }

    public string AmountYen
    {
        get => _amountYen;
        set
        {
            if (SetProperty(ref _amountYen, value))
            {
                ParentViewModel.MarkAdditionalChargesDirty();
            }
        }
    }

    public ListingChargeFrequencyTypeLabel SelectedFrequency
    {
        get => _selectedFrequency;
        set
        {
            if (SetProperty(ref _selectedFrequency, value))
            {
                ParentViewModel.MarkAdditionalChargesDirty();
            }
        }
    }

    public void ApplyChanges()
    {
        var amount = ListingNumericValue.ParseOptional(AmountYen, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "項目別費用");
        _model.SetName(Name.Trim());
        _model.SetAmountYen(amount is null ? null : decimal.ToInt64(amount.Value));
        _model.SetFrequency(SelectedFrequency.Key);
    }
}
