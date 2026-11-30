using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;
using Commercial = ZumenSearch.Domain.Entities.Rent.Commercials;
using Residential = ZumenSearch.Domain.Entities.Rent.Residentials;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class ListingCommissionUnitSearchTests
{
    [TestMethod]
    public void Residential_CommissionMaximumRequiresUnitAndNeverComparesAcrossUnits()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Residential.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentResidential(property).IsError);
            var allIds = new List<string>();
            foreach (var unit in Enum.GetValues<Residential.ListingCommissionUnitType>())
            {
                foreach (var (name, value) in new[] { ("unknown", ""), ("zero", "0"), ("boundary", "5"), ("above", unit == Residential.ListingCommissionUnitType.Yen ? "6" : "5.01") })
                {
                    var id = $"{unit}-{name}";
                    allIds.Add(id);
                    var listing = new Residential.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                    listing.SetName(id);
                    listing.SetLessorCommission(value);
                    listing.SetLesseeCommission(value);
                    listing.SetListingBrokerCommission(value);
                    listing.SetTenantBrokerCommission(value);
                    listing.SetLessorCommissionUnitTypeLabel(unit);
                    listing.SetLesseeCommissionUnitTypeLabel(unit);
                    listing.SetListingBrokerCommissionUnitTypeLabel(unit);
                    listing.SetTenantBrokerCommissionUnitTypeLabel(unit);
                    var saved = db.UpsertRentResidentialListing(property.Id, listing);
                    Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                }
            }

            (Action<RentResidentialListingSearchCriteria, decimal?> SetMaximum, Action<RentResidentialListingSearchCriteria, Residential.ListingCommissionUnitType?> SetUnit, string Label)[] fields =
            [
                ((c, v) => c.MaximumLessorCommission = v, (c, v) => c.LessorCommissionUnit = v, "貸主手数料"),
                ((c, v) => c.MaximumLesseeCommission = v, (c, v) => c.LesseeCommissionUnit = v, "借主手数料"),
                ((c, v) => c.MaximumListingBrokerCommission = v, (c, v) => c.ListingBrokerCommissionUnit = v, "元付手数料"),
                ((c, v) => c.MaximumTenantBrokerCommission = v, (c, v) => c.TenantBrokerCommissionUnit = v, "客付け手数料")
            ];
            foreach (var (setMaximum, setUnit, label) in fields)
            {
                var criteria = new RentResidentialListingSearchCriteria();
                foreach (var unit in Enum.GetValues<Residential.ListingCommissionUnitType>())
                {
                    setUnit(criteria, unit);
                    setMaximum(criteria, null);
                    var unbounded = db.SelectRentResidentialListings(criteria);
                    Assert.IsFalse(unbounded.IsError, unbounded.Error.FullDump);
                    CollectionAssert.AreEquivalent(allIds, unbounded.ListingSearchResult.Select(item => item.Id).ToList());
                    setMaximum(criteria, 0);
                    var zero = db.SelectRentResidentialListings(criteria);
                    Assert.IsFalse(zero.IsError, zero.Error.FullDump);
                    CollectionAssert.AreEquivalent(new[] { $"{unit}-zero" }, zero.ListingSearchResult.Select(item => item.Id).ToArray());
                    setMaximum(criteria, 5);
                    var boundary = db.SelectRentResidentialListings(criteria);
                    Assert.IsFalse(boundary.IsError, boundary.Error.FullDump);
                    CollectionAssert.AreEquivalent(new[] { $"{unit}-zero", $"{unit}-boundary" }, boundary.ListingSearchResult.Select(item => item.Id).ToArray());
                }
                foreach (var invalidUnit in new Residential.ListingCommissionUnitType?[] { null, (Residential.ListingCommissionUnitType)999 })
                {
                    setUnit(criteria, invalidUnit);
                    foreach (var maximum in new[] { 0m, 5m })
                    {
                        setMaximum(criteria, maximum);
                        var invalid = db.SelectRentResidentialListings(criteria);
                        Assert.IsTrue(invalid.IsError, label);
                        Assert.AreEqual(ErrorInfo.ErrType.UserInput, invalid.Error.Type);
                        Assert.AreEqual($"{label}の上限を指定する場合は、単位（％・円）を選択してください。", invalid.Error.Message);
                        Assert.AreEqual(0, invalid.ListingSearchResult.Count);
                    }
                }
            }
            var recovered = db.SelectRentResidentialListings(new());
            Assert.IsFalse(recovered.IsError, recovered.Error.FullDump);
            CollectionAssert.AreEquivalent(allIds, recovered.ListingSearchResult.Select(item => item.Id).ToList());
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Commercial_CommissionMaximumRequiresUnitAndNeverComparesAcrossUnits()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Commercial.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentCommercial(property).IsError);
            var allIds = new List<string>();
            foreach (var unit in Enum.GetValues<Commercial.ListingCommissionUnitType>())
            {
                foreach (var (name, value) in new[] { ("unknown", ""), ("zero", "0"), ("boundary", "5"), ("above", unit == Commercial.ListingCommissionUnitType.Yen ? "6" : "5.01") })
                {
                    var id = $"{unit}-{name}";
                    allIds.Add(id);
                    var listing = new Commercial.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                    listing.SetName(id);
                    listing.SetLessorCommission(value);
                    listing.SetLesseeCommission(value);
                    listing.SetListingBrokerCommission(value);
                    listing.SetTenantBrokerCommission(value);
                    listing.SetLessorCommissionUnitTypeLabel(unit);
                    listing.SetLesseeCommissionUnitTypeLabel(unit);
                    listing.SetListingBrokerCommissionUnitTypeLabel(unit);
                    listing.SetTenantBrokerCommissionUnitTypeLabel(unit);
                    var saved = db.UpsertRentCommercialListing(property.Id, listing);
                    Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                }
            }

            (Action<RentCommercialListingSearchCriteria, decimal?> SetMaximum, Action<RentCommercialListingSearchCriteria, Commercial.ListingCommissionUnitType?> SetUnit, string Label)[] fields =
            [
                ((c, v) => c.MaximumLessorCommission = v, (c, v) => c.LessorCommissionUnit = v, "貸主手数料"),
                ((c, v) => c.MaximumLesseeCommission = v, (c, v) => c.LesseeCommissionUnit = v, "借主手数料"),
                ((c, v) => c.MaximumListingBrokerCommission = v, (c, v) => c.ListingBrokerCommissionUnit = v, "元付手数料"),
                ((c, v) => c.MaximumTenantBrokerCommission = v, (c, v) => c.TenantBrokerCommissionUnit = v, "客付け手数料")
            ];
            foreach (var (setMaximum, setUnit, label) in fields)
            {
                var criteria = new RentCommercialListingSearchCriteria();
                foreach (var unit in Enum.GetValues<Commercial.ListingCommissionUnitType>())
                {
                    setUnit(criteria, unit);
                    setMaximum(criteria, null);
                    var unbounded = db.SelectRentCommercialListings(criteria);
                    Assert.IsFalse(unbounded.IsError, unbounded.Error.FullDump);
                    CollectionAssert.AreEquivalent(allIds, unbounded.ListingSearchResult.Select(item => item.Id).ToList());
                    setMaximum(criteria, 0);
                    var zero = db.SelectRentCommercialListings(criteria);
                    Assert.IsFalse(zero.IsError, zero.Error.FullDump);
                    CollectionAssert.AreEquivalent(new[] { $"{unit}-zero" }, zero.ListingSearchResult.Select(item => item.Id).ToArray());
                    setMaximum(criteria, 5);
                    var boundary = db.SelectRentCommercialListings(criteria);
                    Assert.IsFalse(boundary.IsError, boundary.Error.FullDump);
                    CollectionAssert.AreEquivalent(new[] { $"{unit}-zero", $"{unit}-boundary" }, boundary.ListingSearchResult.Select(item => item.Id).ToArray());
                }
                foreach (var invalidUnit in new Commercial.ListingCommissionUnitType?[] { null, (Commercial.ListingCommissionUnitType)999 })
                {
                    setUnit(criteria, invalidUnit);
                    foreach (var maximum in new[] { 0m, 5m })
                    {
                        setMaximum(criteria, maximum);
                        var invalid = db.SelectRentCommercialListings(criteria);
                        Assert.IsTrue(invalid.IsError, label);
                        Assert.AreEqual(ErrorInfo.ErrType.UserInput, invalid.Error.Type);
                        Assert.AreEqual($"{label}の上限を指定する場合は、単位（％・円）を選択してください。", invalid.Error.Message);
                        Assert.AreEqual(0, invalid.ListingSearchResult.Count);
                    }
                }
            }
            var recovered = db.SelectRentCommercialListings(new());
            Assert.IsFalse(recovered.IsError, recovered.Error.FullDump);
            CollectionAssert.AreEquivalent(allIds, recovered.ListingSearchResult.Select(item => item.Id).ToList());
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }
}
