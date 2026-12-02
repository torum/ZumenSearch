using ZumenSearch.Domain.Entities.Rent.Parkings;

namespace ZumenSearch.Application.Results;

public sealed class RentParkingPropertyResultWrapper : ResultWrapperBase
{
    public Property? Property { get; set; }
}
