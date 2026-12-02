using ZumenSearch.Domain.Entities.Rent.Parkings;

namespace ZumenSearch.Application.Results;

public sealed class RentParkingListingResultWrapper : ResultWrapperBase
{
    public string PropertyName { get; set; } = string.Empty;
    public Listing? Listing { get; set; }
}
