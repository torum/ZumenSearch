using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Entities.Rent.Parkings;

namespace ZumenSearch.Application.Contracts;

public interface IRentParkingPropertyRepository
{
    ResultWrapper Upsert(Property parkingProperty);
    RentParkingPropertyResultWrapper SelectById(string propertyId, bool duplicate = false);
    ResultWrapper Delete(string propertyId);
}
