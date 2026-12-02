using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Entities.Person;
using ZumenSearch.Domain.Entities.Rent.Parkings;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class RentParkingLessorSearchTests
{
    [TestMethod]
    public void LessorNameAndKeywordSearch_UseTheAssociationForTheCurrentOwnershipMode()
    {
        foreach (var isUnitLevelOwnership in new[] { false, true })
        {
            using var database = new TestDatabase();
            var property = new Property($"parking-lessor-search-property-{isUnitLevelOwnership}", EntityStatus.New);
            property.SetName("Shared Garage");
            property.SetIsUnitLevelOwnership(isUnitLevelOwnership);
            Assert.IsFalse(database.Access.UpsertRentParking(property).IsError);

            var propertyLessor = NewLessor("property-lessor", "Property Lessor Match");
            var listingLessor = NewLessor("listing-lessor", "Listing Lessor Match");
            Assert.IsFalse(database.Access.UpsertRentLessor(propertyLessor).IsError);
            Assert.IsFalse(database.Access.UpsertRentLessor(listingLessor).IsError);

            property.Lessors.Add(propertyLessor);
            Assert.IsFalse(database.Access.UpsertRentParking(property).IsError);

            var listing = new Listing($"parking-lessor-search-listing-{isUnitLevelOwnership}", EntityStatus.New, property.Id, EntityStatus.Saved, property.IsUnitLevelOwnership, property.Name, property.FudousanId);
            listing.SetName("Space 1");
            listing.Lessors.Add(listingLessor);
            Assert.IsFalse(database.Access.UpsertRentParkingListing(property.Id, listing).IsError);

            var expectedLessor = isUnitLevelOwnership ? "Listing Lessor Match" : "Property Lessor Match";
            var ignoredLessor = isUnitLevelOwnership ? "Property Lessor Match" : "Listing Lessor Match";
            AssertSearchFinds(database, new RentParkingListingSearchCriteria { LessorName = expectedLessor }, listing.Id);
            AssertSearchDoesNotFind(database, new RentParkingListingSearchCriteria { LessorName = ignoredLessor });
            AssertSearchFinds(database, new RentParkingListingSearchCriteria { Keyword = expectedLessor }, listing.Id);
            AssertSearchDoesNotFind(database, new RentParkingListingSearchCriteria { Keyword = ignoredLessor });
        }
    }

    private static PersonNatural NewLessor(string id, string name) => new(id, EntityStatus.New) { NameLast = name };

    private static void AssertSearchFinds(TestDatabase database, RentParkingListingSearchCriteria criteria, string expectedListingId)
    {
        var result = database.Access.SelectRentParkingListings(criteria);
        Assert.IsFalse(result.IsError, result.Error.FullDump);
        CollectionAssert.AreEquivalent(new[] { expectedListingId }, result.ListingSearchResult.Select(item => item.Id).ToArray());
    }

    private static void AssertSearchDoesNotFind(TestDatabase database, RentParkingListingSearchCriteria criteria)
    {
        var result = database.Access.SelectRentParkingListings(criteria);
        Assert.IsFalse(result.IsError, result.Error.FullDump);
        Assert.AreEqual(0, result.ListingSearchResult.Count);
    }

    private sealed class TestDatabase : IDisposable
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        public DataAccessService Access { get; } = new();

        public TestDatabase()
        {
            Assert.IsFalse(Access.InitializeDatabase(_path).IsError, "A new SQLite schema should initialize successfully.");
        }

        public void Dispose()
        {
            Access.Dispose();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            File.Delete(_path);
        }
    }
}
