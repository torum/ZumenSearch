using System.Globalization;
using ZumenSearch.Domain.Entities.Rent.Commercials;
using ZumenSearch.Domain.ValueObjects;

namespace ZumenSearch.Presentation.Features.Rent.Commercials.Models;

public sealed class ListingSearchCriteria
{
    public string Keyword { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Station { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string LessorName { get; set; } = string.Empty;
    public string FudousanId { get; set; } = string.Empty;
    public ListingUseTypeLabel? Use { get; set; }
    public ListingAvailabilityStatusTypeLabel? CurrentStatus { get; set; }

    public HashSet<PropertyKindType> PropertyKinds { get; private set; } = [];
    public HashSet<StructureType> PropertyStructures { get; private set; } = [];
    public double MaximumBuildingAgeYears { get; set; } = double.NaN;

    public string MinimumRent { get; set; } = string.Empty;
    public string MaximumRent { get; set; } = string.Empty;
    public string MaximumManagementFee { get; set; } = string.Empty;
    public string MinimumFloorArea { get; set; } = string.Empty;
    public string MaximumFloorArea { get; set; } = string.Empty;
    public double MaximumStationWalkMinutes { get; set; } = double.NaN;

    public ListingHandlingTypeLabel? HandlingType { get; set; }
    public ListingTransactionTypeLabel? TransactionType { get; set; }
    public string MaximumLessorCommission { get; set; } = string.Empty;
    public ListingCommissionUnitTypeLabel? LessorCommissionUnit { get; set; }
    public string MaximumLesseeCommission { get; set; } = string.Empty;
    public ListingCommissionUnitTypeLabel? LesseeCommissionUnit { get; set; }
    public string MaximumListingBrokerCommission { get; set; } = string.Empty;
    public ListingCommissionUnitTypeLabel? ListingBrokerCommissionUnit { get; set; }
    public string MaximumTenantBrokerCommission { get; set; } = string.Empty;
    public ListingCommissionUnitTypeLabel? TenantBrokerCommissionUnit { get; set; }

    public bool NoSecurityDeposit { get; set; }
    public bool NoGuaranteeDeposit { get; set; }
    public bool NoKeyMoney { get; set; }
    public bool IsAvailableForRent { get; set; }
    public bool ImmediateOccupancy { get; set; }
    public bool HasParking { get; set; }
    public bool HasAutolock { get; set; }
    public bool HasElevator { get; set; }
    public bool HasAirConditioner { get; set; }
    public bool PermitsHeavyFoodService { get; set; }
    public bool PermitsLightFoodService { get; set; }
    public bool PermitsRetail { get; set; }
    public bool PermitsServices { get; set; }
    public bool PermitsOffice { get; set; }
    public bool PermitsOther { get; set; }
    public bool PermitsIzakaya { get; set; }
    public bool PermitsJapaneseRestaurant { get; set; }
    public bool PermitsYakitori { get; set; }
    public bool PermitsYakiniku { get; set; }
    public bool PermitsChineseRestaurant { get; set; }
    public bool PermitsRamen { get; set; }
    public bool PermitsCafe { get; set; }
    public bool PermitsBar { get; set; }
    public bool PermitsTakeout { get; set; }
    public bool PermitsBeautySalon { get; set; }
    public bool PermitsClinic { get; set; }
    public bool PermitsSchool { get; set; }
    public bool IsStreetFront { get; set; }
    public bool IsCornerSpace { get; set; }
    public bool HasFixtureTransfer { get; set; }
    public bool Has24HourAccess { get; set; }
    public bool HasSeparateRestrooms { get; set; }
    public bool HasWashlet { get; set; }
    public bool IsSingleTenantFloor { get; set; }
    public bool HasUnitParking { get; set; }

    public ListingSearchCriteria Clone()
    {
        var clone = (ListingSearchCriteria)MemberwiseClone();
        clone.PropertyKinds = [.. PropertyKinds];
        clone.PropertyStructures = [.. PropertyStructures];
        return clone;
    }

    public ZumenSearch.Application.SearchResults.RentCommercialListingSearchCriteria ToApplicationQuery() => new()
    {
        Keyword = string.IsNullOrWhiteSpace(Keyword) ? "*" : Keyword.Trim(),
        PropertyName = PropertyName,
        Address = Address,
        Station = Station,
        Line = Line,
        LessorName = LessorName,
        FudousanId = FudousanId,
        PropertyKinds = [.. PropertyKinds],
        PropertyStructures = [.. PropertyStructures],
        MaximumBuildingAgeYears = MaximumBuildingAgeYears,
        Use = Use?.Key is { } use && use != ListingUseType.Unspecified ? use : null,
        CurrentStatus = CurrentStatus?.Key is { } currentStatus && currentStatus != ListingAvailabilityStatusType.Unspecified ? currentStatus : null,
        MinimumRent = ListingNumericValue.ParseOptional(MinimumRent, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "賃料下限"),
        MaximumRent = ListingNumericValue.ParseOptional(MaximumRent, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "賃料上限"),
        MaximumManagementFee = ListingNumericValue.ParseOptional(MaximumManagementFee, ListingNumericValue.MaximumYen, 0, CultureInfo.CurrentCulture, "管理費上限"),
        MinimumFloorArea = ListingNumericValue.ParseOptional(MinimumFloorArea, ListingNumericValue.MaximumArea, 2, CultureInfo.CurrentCulture, "専有面積下限"),
        MaximumFloorArea = ListingNumericValue.ParseOptional(MaximumFloorArea, ListingNumericValue.MaximumArea, 2, CultureInfo.CurrentCulture, "専有面積上限"),
        MaximumStationWalkMinutes = MaximumStationWalkMinutes,
        HandlingType = HandlingType?.Key is { } handlingType && handlingType != ListingHandlingType.Unspecified ? handlingType : null,
        TransactionType = TransactionType?.Key is { } transactionType && transactionType != ListingTransactionType.Unspecified ? transactionType : null,
        MaximumLessorCommission = ParseCommission(MaximumLessorCommission, LessorCommissionUnit, "貸主手数料上限"),
        LessorCommissionUnit = LessorCommissionUnit?.Key,
        MaximumLesseeCommission = ParseCommission(MaximumLesseeCommission, LesseeCommissionUnit, "借主手数料上限"),
        LesseeCommissionUnit = LesseeCommissionUnit?.Key,
        MaximumListingBrokerCommission = ParseCommission(MaximumListingBrokerCommission, ListingBrokerCommissionUnit, "元付手数料上限"),
        ListingBrokerCommissionUnit = ListingBrokerCommissionUnit?.Key,
        MaximumTenantBrokerCommission = ParseCommission(MaximumTenantBrokerCommission, TenantBrokerCommissionUnit, "客付け手数料上限"),
        TenantBrokerCommissionUnit = TenantBrokerCommissionUnit?.Key,
        NoSecurityDeposit = NoSecurityDeposit,
        NoGuaranteeDeposit = NoGuaranteeDeposit,
        NoKeyMoney = NoKeyMoney,
        IsAvailableForRent = IsAvailableForRent,
        ImmediateOccupancy = ImmediateOccupancy,
        HasParking = HasParking,
        HasAutolock = HasAutolock,
        HasElevator = HasElevator,
        HasAirConditioner = HasAirConditioner,
        PermitsHeavyFoodService = PermitsHeavyFoodService,
        PermitsLightFoodService = PermitsLightFoodService,
        PermitsRetail = PermitsRetail,
        PermitsServices = PermitsServices,
        PermitsOffice = PermitsOffice,
        PermitsOther = PermitsOther,
        PermitsIzakaya = PermitsIzakaya,
        PermitsJapaneseRestaurant = PermitsJapaneseRestaurant,
        PermitsYakitori = PermitsYakitori,
        PermitsYakiniku = PermitsYakiniku,
        PermitsChineseRestaurant = PermitsChineseRestaurant,
        PermitsRamen = PermitsRamen,
        PermitsCafe = PermitsCafe,
        PermitsBar = PermitsBar,
        PermitsTakeout = PermitsTakeout,
        PermitsBeautySalon = PermitsBeautySalon,
        PermitsClinic = PermitsClinic,
        PermitsSchool = PermitsSchool,
        IsStreetFront = IsStreetFront,
        IsCornerSpace = IsCornerSpace,
        HasFixtureTransfer = HasFixtureTransfer,
        Has24HourAccess = Has24HourAccess,
        HasSeparateRestrooms = HasSeparateRestrooms,
        HasWashlet = HasWashlet,
        IsSingleTenantFloor = IsSingleTenantFloor,
        HasUnitParking = HasUnitParking
    };

    private static decimal? ParseCommission(string text, ListingCommissionUnitTypeLabel? unit, string label)
    {
        var isYen = unit?.Key == ListingCommissionUnitType.Yen;
        var maximum = isYen || unit is null ? ListingNumericValue.MaximumYen : ListingNumericValue.MaximumPercent;
        var decimals = isYen ? 0 : 2;
        return ListingNumericValue.ParseOptional(text, maximum, decimals, CultureInfo.CurrentCulture, label);
    }
}
