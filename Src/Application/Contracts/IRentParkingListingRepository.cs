using ZumenSearch.Application.Results;

namespace ZumenSearch.Application.Contracts;

public interface IRentParkingListingRepository
{
    ResultWrapper Upsert(string propertyId, ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing);
    ListingSearchResultWrapper Search(ZumenSearch.Application.SearchResults.RentParkingListingSearchCriteria criteria);
    RentParkingListingResultWrapper SelectById(string propertyId, string listingId, bool duplicate = false);
    ResultWrapper Delete(string listingId);
}
