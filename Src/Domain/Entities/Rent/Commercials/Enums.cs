namespace ZumenSearch.Domain.Entities.Rent.Commercials;

#region == Property ==

public enum PropertyKindType
{
    Unspecified,
    Office,
    Retail,
    Warehouse,
    Factory,
    Clinic,
    Restaurant,
    Hotel,
    Land,
    Other
}

public enum StructureType
{
    Unspecified,
    Wood,
    Block,
    LightSteel,
    Steel,
    RC,
    SRC,
    ALC,
    PC,
    HPC,
    RB,
    CFT,
    Other
}

#endregion

public enum GasSupplyType { Unconfirmed, CityGas, Propane, Other }
public enum WaterSupplyType { Unconfirmed, Public, Private, Well, Other }
public enum SewerageType { Unconfirmed, PublicSewer, SepticTank, Other }
public enum ParkingVacancyType { Unconfirmed, Available, Unavailable }
public enum ParkingTaxType { Unconfirmed, Included, Excluded }

public enum ListingHandlingType { Unspecified, OtherCompanyListing, OwnCompanyBrokerage, OwnCompanyManagement, OwnCompanyOwnership }
public enum ListingTransactionType { Unspecified, GeneralBrokerage, ExclusiveBrokerage, ExclusiveAgencyBrokerage, Agency, Lessor }
public enum ListingCommissionUnitType { Percent, Yen }

public enum ListingUnitConditionType { Unspecified, FittedOut, Shell }
public enum ListingFixtureTransferType { Unconfirmed, Negotiable, Unavailable }

public enum ListingFeeUnitType { Months, Yen }
public enum ListingContractTaxType { Unconfirmed, Included, Excluded }
public enum ListingContractType { Unspecified, Ordinary, FixedTerm }

public enum ListingFloorGroundType { AboveGround, BelowGround }
public enum ListingUseType { Unspecified, Office, Retail, Restaurant, Warehouse, Factory, Other }
public enum ListingAvailabilityStatusType { Unspecified, ScheduledVacating, Vacant, ApplicationSubmitted, ContractedAndOccupied, OtherOrUnknown }
public enum ListingAvailabilityMonthType { Unspecified, January, February, March, April, May, June, July, August, September, October, November, December }
public enum ListingAvailabilityPeriodType { Unspecified, Early, Middle, Late }
public enum ListingAirConditioningType { Unspecified, Individual, Central }
public enum ListingParkingArrangementType { Unspecified, Onsite, Nearby, Unavailable }
public enum SeismicStandardType { Unspecified, Pre1981, Post1981 }
