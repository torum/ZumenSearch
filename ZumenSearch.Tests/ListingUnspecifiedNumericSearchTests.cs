using Microsoft.Data.Sqlite;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;
using Commercial = ZumenSearch.Domain.Entities.Rent.Commercials;
using Residential = ZumenSearch.Domain.Entities.Rent.Residentials;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class ListingUnspecifiedNumericSearchTests
{
    [TestMethod]
    public void Residential_EmptyAreaAndCommissionsDoNotMatchNumericBounds()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Residential.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentResidential(property).IsError);
            foreach (var (id, value) in new[] { ("unknown", ""), ("zero", "0"), ("inside", "5"), ("outside", "10") })
            {
                var listing = new Residential.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                listing.SetName(id);
                listing.SetFloorExclusiveAreaSqm(value);
                listing.SetManagementFee(value);
                listing.SetLessorCommission(value);
                listing.SetLesseeCommission(value);
                listing.SetListingBrokerCommission(value);
                listing.SetTenantBrokerCommission(value);
                var save = db.UpsertRentResidentialListing(property.Id, listing);
                Assert.IsFalse(save.IsError, save.Error.FullDump);
                var reopened = db.SelectRentResidentialListingById(property.Id, id);
                Assert.IsFalse(reopened.IsError, reopened.Error.FullDump);
                Assert.IsNotNull(reopened.Listing);
                Assert.AreEqual(value, reopened.Listing.FloorExclusiveAreaSqm);
                Assert.AreEqual(value, reopened.Listing.ManagementFee);
                Assert.AreEqual(value, reopened.Listing.LessorCommission);
            }

            using (var connection = new SqliteConnection($"Data Source={path}"))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('rent_residential_listings') WHERE name = 'management_fee_unit'";
                Assert.AreEqual(0L, command.ExecuteScalar());
            }

            void AssertMatches(RentResidentialListingSearchCriteria criteria, params string[] expected)
            {
                var result = db.SelectRentResidentialListings(criteria);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
                CollectionAssert.AreEquivalent(expected, result.ListingSearchResult.Select(item => item.Id).ToArray());
            }

            AssertMatches(new(), "unknown", "zero", "inside", "outside");
            AssertMatches(new() { MinimumFloorArea = 0 }, "zero", "inside", "outside");
            AssertMatches(new() { MaximumFloorArea = 0 }, "zero");
            AssertMatches(new() { MinimumFloorArea = 5, MaximumFloorArea = 5 }, "inside");
            AssertMatches(new() { MinimumFloorArea = 6, MaximumFloorArea = 9 });
            AssertMatches(new() { MaximumManagementFee = 0 }, "zero");
            AssertMatches(new() { MaximumManagementFee = 5 }, "zero", "inside");
            AssertMatches(new() { MaximumManagementFee = 4.99 }, "zero");
            Action<RentResidentialListingSearchCriteria, double>[] amounts =
            [
                (c, value) => c.MaximumLessorCommission = value,
                (c, value) => c.MaximumLesseeCommission = value,
                (c, value) => c.MaximumListingBrokerCommission = value,
                (c, value) => c.MaximumTenantBrokerCommission = value
            ];
            foreach (var setAmount in amounts)
            {
                var criteria = new RentResidentialListingSearchCriteria
                {
                    LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent,
                    LesseeCommissionUnit = Residential.ListingCommissionUnitType.Percent,
                    ListingBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent,
                    TenantBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent
                };
                setAmount(criteria, 0);
                AssertMatches(criteria, "zero");
                setAmount(criteria, 5);
                AssertMatches(criteria, "zero", "inside");
                var unitless = new RentResidentialListingSearchCriteria();
                setAmount(unitless, 0);
                var invalid = db.SelectRentResidentialListings(unitless);
                Assert.IsTrue(invalid.IsError);
                Assert.AreEqual(ZumenSearch.Application.Results.ErrorInfo.ErrType.UserInput, invalid.Error.Type);
                Assert.AreEqual(0, invalid.ListingSearchResult.Count);
                setAmount(criteria, double.NaN);
                AssertMatches(criteria, "unknown", "zero", "inside", "outside");
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Commercial_EmptyAreaAndCommissionsDoNotMatchNumericBounds()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Commercial.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentCommercial(property).IsError);
            foreach (var (id, value) in new[] { ("unknown", ""), ("zero", "0"), ("inside", "5"), ("outside", "10") })
            {
                var listing = new Commercial.Listing.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                listing.SetName(id);
                if (id != "unknown") listing.SetFloorArea(value);
                listing.SetLessorCommission(value);
                listing.SetLesseeCommission(value);
                listing.SetListingBrokerCommission(value);
                listing.SetTenantBrokerCommission(value);
                var save = db.UpsertRentCommercialListing(property.Id, listing);
                Assert.IsFalse(save.IsError, save.Error.FullDump);
                var reopened = db.SelectRentCommercialListingById(property.Id, id);
                Assert.IsFalse(reopened.IsError, reopened.Error.FullDump);
                Assert.IsNotNull(reopened.Listing);
                Assert.AreEqual(value, reopened.Listing.FloorArea);
                Assert.AreEqual(value, reopened.Listing.LessorCommission);
            }

            using (var connection = new SqliteConnection($"Data Source={path}"))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT typeof(floor_area), floor_area FROM rent_commercial_units WHERE listing_id = 'unknown'";
                using (var reader = command.ExecuteReader())
                {
                    Assert.IsTrue(reader.Read());
                    Assert.AreEqual("text", reader.GetString(0));
                    Assert.AreEqual("", reader.GetString(1));
                }
                command.CommandText = "SELECT \"notnull\", dflt_value FROM pragma_table_info('rent_commercial_units') WHERE name = 'floor_area'";
                using var schema = command.ExecuteReader();
                Assert.IsTrue(schema.Read());
                Assert.AreEqual(1L, schema.GetInt64(0));
                Assert.AreEqual("''", schema.GetString(1));
            }

            void AssertMatches(RentCommercialListingSearchCriteria criteria, params string[] expected)
            {
                var result = db.SelectRentCommercialListings(criteria);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
                CollectionAssert.AreEquivalent(expected, result.ListingSearchResult.Select(item => item.Id).ToArray());
            }

            AssertMatches(new(), "unknown", "zero", "inside", "outside");
            AssertMatches(new() { MinimumFloorArea = 0 }, "zero", "inside", "outside");
            AssertMatches(new() { MaximumFloorArea = 0 }, "zero");
            AssertMatches(new() { MinimumFloorArea = 5, MaximumFloorArea = 5 }, "inside");
            AssertMatches(new() { MinimumFloorArea = 6, MaximumFloorArea = 9 });
            Action<RentCommercialListingSearchCriteria, double>[] amounts =
            [
                (c, value) => c.MaximumLessorCommission = value,
                (c, value) => c.MaximumLesseeCommission = value,
                (c, value) => c.MaximumListingBrokerCommission = value,
                (c, value) => c.MaximumTenantBrokerCommission = value
            ];
            foreach (var setAmount in amounts)
            {
                var criteria = new RentCommercialListingSearchCriteria
                {
                    LessorCommissionUnit = Commercial.Listing.ListingCommissionUnitType.Percent,
                    LesseeCommissionUnit = Commercial.Listing.ListingCommissionUnitType.Percent,
                    ListingBrokerCommissionUnit = Commercial.Listing.ListingCommissionUnitType.Percent,
                    TenantBrokerCommissionUnit = Commercial.Listing.ListingCommissionUnitType.Percent
                };
                setAmount(criteria, 0);
                AssertMatches(criteria, "zero");
                setAmount(criteria, 5);
                AssertMatches(criteria, "zero", "inside");
                var unitless = new RentCommercialListingSearchCriteria();
                setAmount(unitless, 0);
                var invalid = db.SelectRentCommercialListings(unitless);
                Assert.IsTrue(invalid.IsError);
                Assert.AreEqual(ZumenSearch.Application.Results.ErrorInfo.ErrType.UserInput, invalid.Error.Type);
                Assert.AreEqual(0, invalid.ListingSearchResult.Count);
                setAmount(criteria, double.NaN);
                AssertMatches(criteria, "unknown", "zero", "inside", "outside");
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }
}
