using ZumenSearch.Domain.Entities.Rent.Residentials;

namespace ZumenSearch.Presentation.Features.Rent.Residentials.Models;

public sealed class ListingSearchCriteria
{
    public string Keyword { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Station { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string LessorName { get; set; } = string.Empty;
    public string FudousanId { get; set; } = string.Empty;

    public double MinimumRent { get; set; } = double.NaN;
    public double MaximumRent { get; set; } = double.NaN;
    public double MaximumManagementFee { get; set; } = double.NaN;
    public bool NoSecurityDeposit { get; set; }
    public bool NoKeyMoney { get; set; }
    public double MaximumStationWalkMinutes { get; set; } = double.NaN;

    public HashSet<PropertyKindType> PropertyKinds { get; private set; } = [];
    public HashSet<StructureType> PropertyStructures { get; private set; } = [];
    public double MaximumBuildingAgeYears { get; set; } = double.NaN;
    public HashSet<FloorPlanType> FloorPlans { get; private set; } = [];
    public double MinimumFloorArea { get; set; } = double.NaN;
    public double MaximumFloorArea { get; set; } = double.NaN;

    public bool PetFriendly { get; set; }
    public bool TwoPersonOccupancy { get; set; }
    public bool NoGuarantorNeeded { get; set; }
    public bool OfficeUseAllowed { get; set; }

    public ListingHandlingTypeLabel? HandlingType { get; set; }
    public ListingTransactionTypeLabel? TransactionType { get; set; }
    public double MaximumLessorCommission { get; set; } = double.NaN;
    public ListingCommissionUnitTypeLabel? LessorCommissionUnit { get; set; }
    public double MaximumLesseeCommission { get; set; } = double.NaN;
    public ListingCommissionUnitTypeLabel? LesseeCommissionUnit { get; set; }
    public double MaximumListingBrokerCommission { get; set; } = double.NaN;
    public ListingCommissionUnitTypeLabel? ListingBrokerCommissionUnit { get; set; }
    public double MaximumTenantBrokerCommission { get; set; } = double.NaN;
    public ListingCommissionUnitTypeLabel? TenantBrokerCommissionUnit { get; set; }

    public bool IsRecruiting { get; set; }
    public bool ImmediateOccupancy { get; set; }
    public bool CornerRoom { get; set; }
    public bool HasAutolock { get; set; }
    public bool HasElevator { get; set; }
    public bool HasParcelLocker { get; set; }
    public bool HasFreeInternet { get; set; }
    public bool HasAirConditioner { get; set; }
    public bool HasSeparateBathAndToilet { get; set; }
    public bool HasParking { get; set; }

    public ListingSearchCriteria Clone()
    {
        var clone = (ListingSearchCriteria)MemberwiseClone();
        clone.PropertyKinds = [.. PropertyKinds];
        clone.PropertyStructures = [.. PropertyStructures];
        clone.FloorPlans = [.. FloorPlans];
        return clone;
    }

    public ZumenSearch.Application.SearchResults.RentResidentialListingSearchCriteria ToApplicationQuery() => new()
    {
        Keyword = string.IsNullOrWhiteSpace(Keyword) ? "*" : Keyword.Trim(),
        PropertyName = PropertyName,
        Address = Address,
        Station = Station,
        Line = Line,
        LessorName = LessorName,
        FudousanId = FudousanId,
        MinimumRent = MinimumRent,
        MaximumRent = MaximumRent,
        MaximumManagementFee = MaximumManagementFee,
        NoSecurityDeposit = NoSecurityDeposit,
        NoKeyMoney = NoKeyMoney,
        MaximumStationWalkMinutes = MaximumStationWalkMinutes,
        PropertyKinds = [.. PropertyKinds],
        PropertyStructures = [.. PropertyStructures],
        MaximumBuildingAgeYears = MaximumBuildingAgeYears,
        FloorPlans = [.. FloorPlans],
        MinimumFloorArea = MinimumFloorArea,
        MaximumFloorArea = MaximumFloorArea,
        PetFriendly = PetFriendly,
        TwoPersonOccupancy = TwoPersonOccupancy,
        NoGuarantorNeeded = NoGuarantorNeeded,
        OfficeUseAllowed = OfficeUseAllowed,
        HandlingType = HandlingType?.Key is { } handlingType && handlingType != ListingHandlingType.Unspecified ? handlingType : null,
        TransactionType = TransactionType?.Key is { } transactionType && transactionType != ListingTransactionType.Unspecified ? transactionType : null,
        MaximumLessorCommission = MaximumLessorCommission,
        LessorCommissionUnit = LessorCommissionUnit?.Key,
        MaximumLesseeCommission = MaximumLesseeCommission,
        LesseeCommissionUnit = LesseeCommissionUnit?.Key,
        MaximumListingBrokerCommission = MaximumListingBrokerCommission,
        ListingBrokerCommissionUnit = ListingBrokerCommissionUnit?.Key,
        MaximumTenantBrokerCommission = MaximumTenantBrokerCommission,
        TenantBrokerCommissionUnit = TenantBrokerCommissionUnit?.Key,
        IsRecruiting = IsRecruiting,
        ImmediateOccupancy = ImmediateOccupancy,
        CornerRoom = CornerRoom,
        HasAutolock = HasAutolock,
        HasElevator = HasElevator,
        HasParcelLocker = HasParcelLocker,
        HasFreeInternet = HasFreeInternet,
        HasAirConditioner = HasAirConditioner,
        HasSeparateBathAndToilet = HasSeparateBathAndToilet,
        HasParking = HasParking
    };
}
