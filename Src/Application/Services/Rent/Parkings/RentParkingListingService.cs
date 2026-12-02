using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Entities.Rent.Parkings;

namespace ZumenSearch.Application.Services.Rent.Parkings;

public sealed class RentParkingListingService(IRentParkingListingRepository repository)
{
    public ResultWrapper Save(string propertyId, Listing listing) => repository.Upsert(propertyId, listing);
    public ListingSearchResultWrapper Search(RentParkingListingSearchCriteria criteria) => repository.Search(criteria);
    public RentParkingListingResultWrapper GetById(string propertyId, string listingId, bool duplicate = false) => repository.SelectById(propertyId, listingId, duplicate);
    public ResultWrapper Delete(string listingId) => repository.Delete(listingId);
}
