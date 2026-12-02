using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Entities.Rent.Parkings;

namespace ZumenSearch.Application.Services.Rent.Parkings;

public sealed class RentParkingPropertyService(IRentParkingPropertyRepository repository)
{
    public ResultWrapper Save(Property parkingProperty) => repository.Upsert(parkingProperty);
    public RentParkingPropertyResultWrapper GetById(string propertyId, bool duplicate = false) => repository.SelectById(propertyId, duplicate);
    public ResultWrapper Delete(string propertyId) => repository.Delete(propertyId);
}
