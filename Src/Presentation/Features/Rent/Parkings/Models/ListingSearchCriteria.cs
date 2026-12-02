using System.Globalization;
using ZumenSearch.Domain.ValueObjects;

namespace ZumenSearch.Presentation.Features.Rent.Parkings.Models;

public sealed class ListingSearchCriteria
{
    public string Keyword { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Station { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string LessorName { get; set; } = string.Empty;
    public string FudousanId { get; set; } = string.Empty;

    public string MinimumRent { get; set; } = string.Empty;
    public string MaximumRent { get; set; } = string.Empty;
    public bool NoSecurityDeposit { get; set; }
    public bool NoKeyMoney { get; set; }
    public double MaximumStationWalkMinutes { get; set; } = double.NaN;

    public ListingSearchCriteria Clone()
    {
        return (ListingSearchCriteria)MemberwiseClone();
    }

    public ZumenSearch.Application.SearchResults.RentParkingListingSearchCriteria ToApplicationQuery() => new()
    {
        Keyword = string.IsNullOrWhiteSpace(Keyword) ? "*" : Keyword.Trim(),
        PropertyName = PropertyName,
        Address = Address,
        Station = Station,
        Line = Line,
        LessorName = LessorName,
        FudousanId = FudousanId,
        MinimumRent = ListingNumericValue.ParseOptional(MinimumRent, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "賃料下限"),
        MaximumRent = ListingNumericValue.ParseOptional(MaximumRent, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "賃料上限"),
        NoSecurityDeposit = NoSecurityDeposit,
        NoKeyMoney = NoKeyMoney,
        MaximumStationWalkMinutes = MaximumStationWalkMinutes
    };
}
