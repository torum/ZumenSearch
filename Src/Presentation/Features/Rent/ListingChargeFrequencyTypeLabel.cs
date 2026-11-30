using ZumenSearch.Domain.Entities.Rent;

namespace ZumenSearch.Presentation.Features.Rent;

public sealed class ListingChargeFrequencyTypeLabel(ListingChargeFrequencyType key)
{
    private static readonly Dictionary<ListingChargeFrequencyType, string> Labels = new()
    {
        [ListingChargeFrequencyType.OneTime] = "一回",
        [ListingChargeFrequencyType.Monthly] = "月額",
        [ListingChargeFrequencyType.Yearly] = "年額",
        [ListingChargeFrequencyType.ContractAndRenewal] = "契約時・更新時"
    };

    public string Label => Labels[Key];

    public ListingChargeFrequencyType Key => key;

    public static IReadOnlyList<ListingChargeFrequencyTypeLabel> GetAll() => Enum.GetValues<ListingChargeFrequencyType>()
        .Select(value => new ListingChargeFrequencyTypeLabel(value))
        .ToArray();
}
