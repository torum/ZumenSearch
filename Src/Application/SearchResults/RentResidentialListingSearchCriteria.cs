using ZumenSearch.Domain.Entities.Rent.Residentials;

namespace ZumenSearch.Application.SearchResults;

public sealed class RentResidentialListingSearchCriteria
{
    public string Keyword { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Station { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string LessorName { get; set; } = string.Empty;
    public string FudousanId { get; set; } = string.Empty;

    public decimal? MinimumRent { get; set; }
    public decimal? MaximumRent { get; set; }
    public decimal? MaximumManagementFee { get; set; }
    public bool NoSecurityDeposit { get; set; }
    public bool NoKeyMoney { get; set; }
    public double MaximumStationWalkMinutes { get; set; } = double.NaN;

    public HashSet<PropertyKindType> PropertyKinds { get; set; } = [];
    public HashSet<StructureType> PropertyStructures { get; set; } = [];
    public double MaximumBuildingAgeYears { get; set; } = double.NaN;
    public HashSet<FloorPlanType> FloorPlans { get; set; } = [];
    public decimal? MinimumFloorArea { get; set; }
    public decimal? MaximumFloorArea { get; set; }

    public bool PetFriendly { get; set; }
    public bool TwoPersonOccupancy { get; set; }
    public bool NoGuarantorNeeded { get; set; }
    public bool OfficeUseAllowed { get; set; }

    public ListingHandlingType? HandlingType { get; set; }
    public ListingTransactionType? TransactionType { get; set; }
    public decimal? MaximumLessorCommission { get; set; }
    public ListingCommissionUnitType? LessorCommissionUnit { get; set; }
    public decimal? MaximumLesseeCommission { get; set; }
    public ListingCommissionUnitType? LesseeCommissionUnit { get; set; }
    public decimal? MaximumListingBrokerCommission { get; set; }
    public ListingCommissionUnitType? ListingBrokerCommissionUnit { get; set; }
    public decimal? MaximumTenantBrokerCommission { get; set; }
    public ListingCommissionUnitType? TenantBrokerCommissionUnit { get; set; }

    public bool IsRecruiting { get; set; }
    public bool ImmediateOccupancy { get; set; }
    public bool CornerRoom { get; set; }
    public bool HasAutolock { get; set; }
    public bool HasElevator { get; set; }
    public bool HasParcelLocker { get; set; }
    public bool HasFreeInternet { get; set; }
    public bool HasAirConditioner { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasStorage { get; set; }
    public bool HasSeparateBathAndToilet { get; set; }
    public bool HasParking { get; set; }
}
