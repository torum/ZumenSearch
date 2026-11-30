using ZumenSearch.Domain.Entities.Rent.Commercials;

namespace ZumenSearch.Presentation.Features.Rent.Commercials.Models;

public sealed class GasSupplyTypeLabel(GasSupplyType key)
{
    public GasSupplyType Key => key;
    public string Label => Key switch { GasSupplyType.Unconfirmed => "未確認", GasSupplyType.CityGas => "都市ガス", GasSupplyType.Propane => "プロパン", GasSupplyType.Other => "その他", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
}

public sealed class WaterSupplyTypeLabel(WaterSupplyType key)
{
    public WaterSupplyType Key => key;
    public string Label => Key switch { WaterSupplyType.Unconfirmed => "未確認", WaterSupplyType.Public => "公営", WaterSupplyType.Private => "私営", WaterSupplyType.Well => "井戸", WaterSupplyType.Other => "その他", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
}

public sealed class SewerageTypeLabel(SewerageType key)
{
    public SewerageType Key => key;
    public string Label => Key switch { SewerageType.Unconfirmed => "未確認", SewerageType.PublicSewer => "公共下水", SewerageType.SepticTank => "浄化槽", SewerageType.Other => "その他", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
}

public sealed class ParkingVacancyTypeLabel(ParkingVacancyType key)
{
    public ParkingVacancyType Key => key;
    public string Label => Key switch { ParkingVacancyType.Unconfirmed => "未確認", ParkingVacancyType.Available => "空きあり", ParkingVacancyType.Unavailable => "空きなし", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
}

public sealed class ParkingTaxTypeLabel(ParkingTaxType key)
{
    public ParkingTaxType Key => key;
    public string Label => Key switch { ParkingTaxType.Unconfirmed => "未確認", ParkingTaxType.Included => "税込", ParkingTaxType.Excluded => "税別", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
}

public sealed class SeismicStandardTypeLabel(SeismicStandardType key)
{
    public SeismicStandardType Key => key;
    public string Label => Key switch { SeismicStandardType.Unspecified => "未確認", SeismicStandardType.Pre1981 => "旧耐震基準", SeismicStandardType.Post1981 => "新耐震基準", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
    public static IReadOnlyList<SeismicStandardTypeLabel> GetAll() => Enum.GetValues<SeismicStandardType>().Select(value => new SeismicStandardTypeLabel(value)).ToArray();
}

public sealed class ListingAirConditioningTypeLabel(ListingAirConditioningType key)
{
    public ListingAirConditioningType Key => key;
    public string Label => Key switch { ListingAirConditioningType.Unspecified => "未確認", ListingAirConditioningType.Individual => "個別空調", ListingAirConditioningType.Central => "セントラル空調", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
    public static IReadOnlyList<ListingAirConditioningTypeLabel> GetAll() => Enum.GetValues<ListingAirConditioningType>().Select(value => new ListingAirConditioningTypeLabel(value)).ToArray();
}

public sealed class ListingParkingArrangementTypeLabel(ListingParkingArrangementType key)
{
    public ListingParkingArrangementType Key => key;
    public string Label => Key switch { ListingParkingArrangementType.Unspecified => "未確認", ListingParkingArrangementType.Onsite => "敷地内", ListingParkingArrangementType.Nearby => "近隣", ListingParkingArrangementType.Unavailable => "なし", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
    public static IReadOnlyList<ListingParkingArrangementTypeLabel> GetAll() => Enum.GetValues<ListingParkingArrangementType>().Select(value => new ListingParkingArrangementTypeLabel(value)).ToArray();
}

public sealed class ListingUnitConditionTypeLabel(ListingUnitConditionType key)
{
    public ListingUnitConditionType Key => key;
    public string Label => Key switch { ListingUnitConditionType.Unspecified => "未指定", ListingUnitConditionType.FittedOut => "居抜き", ListingUnitConditionType.Shell => "スケルトン", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
    public static IReadOnlyList<ListingUnitConditionTypeLabel> GetAll() => Enum.GetValues<ListingUnitConditionType>().Select(value => new ListingUnitConditionTypeLabel(value)).ToArray();
}

public sealed class ListingFixtureTransferTypeLabel(ListingFixtureTransferType key)
{
    public ListingFixtureTransferType Key => key;
    public string Label => Key switch { ListingFixtureTransferType.Unconfirmed => "未確認", ListingFixtureTransferType.Negotiable => "相談可", ListingFixtureTransferType.Unavailable => "不可", _ => throw new ArgumentOutOfRangeException(nameof(Key)) };
    public static IReadOnlyList<ListingFixtureTransferTypeLabel> GetAll() => Enum.GetValues<ListingFixtureTransferType>().Select(value => new ListingFixtureTransferTypeLabel(value)).ToArray();
}
