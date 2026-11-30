using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml.Controls;
using ZumenSearch;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Application.Services.Rent.Commercials;
using ZumenSearch.Application.Services.Rent.Residentials;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;
using ZumenSearch.Presentation.Services.Contracts;
using Commercial = ZumenSearch.Domain.Entities.Rent.Commercials;
using CommercialEditor = ZumenSearch.Presentation.Features.Rent.Commercials.ViewModels.ListingViewModel;
using Residential = ZumenSearch.Domain.Entities.Rent.Residentials;
using ResidentialEditor = ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels.ListingViewModel;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class ListingNumericNormalizationTests
{
    [TestMethod]
    [DataRow("en-US", " １，２３４．５ ", "1234.5")]
    [DataRow("de-DE", " １．２３４，５ ", "1234,5")]
    public async Task ResidentialEditor_NormalizesStorageAndSearchesAcrossReopen(string culture, string input, string displayed)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var propertyId = $"numeric-{Guid.NewGuid():N}";
        var propertyDirectory = Path.Combine(App.PropertyBlobDataFolder, propertyId);
        var listingDirectory = Path.Combine(propertyDirectory, "listing");
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Residential.Property(propertyId, EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentResidential(property).IsError);
            var listing = new Residential.Listing("listing", EntityStatus.New, propertyId, EntityStatus.Saved, false, property.Name, string.Empty);
            using var editor = new ResidentialEditor(listing, false, new NavigationStub(), null!, null!, new RentResidentialListingService(db), null!);
            editor.Name = "Unit";
            editor.Chinryou = culture == "de-DE" ? "１．０００，００" : "１，０００．００";
            editor.FloorExclusiveAreaSqm = input;
            editor.ManagementFee = "1235";
            editor.SecurityDeposit = input;
            editor.KeyMoney = input;
            editor.RenewalFee = input;
            editor.RecontractFee = input;
            editor.ContractPeriodYears = input;
            editor.LessorCommission = input;
            editor.LesseeCommission = input;
            editor.ListingBrokerCommission = input;
            editor.TenantBrokerCommission = input;
            await editor.Save();
            Assert.IsFalse(editor.IsDirty, editor.InfoBarErrorMessage);

            var result = db.SelectRentResidentialListingById(propertyId, listing.Id);
            Assert.IsFalse(result.IsError, result.Error.FullDump);
            Assert.IsNotNull(result.Listing);
            var saved = result.Listing;
            Assert.AreEqual(1000m, saved.Chinryou);
            Assert.AreEqual("1235", saved.ManagementFee);
            foreach (var value in new[] { saved.FloorExclusiveAreaSqm, saved.SecurityDeposit, saved.KeyMoney, saved.RenewalFee, saved.RecontractFee, saved.ContractPeriodYears, saved.LessorCommission, saved.LesseeCommission, saved.ListingBrokerCommission, saved.TenantBrokerCommission })
                Assert.AreEqual("1234.5", value);

            RentResidentialListingSearchCriteria[] matching =
            [
                new() { MinimumRent = 1000, MaximumRent = 1000 },
                new() { MinimumFloorArea = 1234.5m, MaximumFloorArea = 1234.5m },
                new() { MaximumManagementFee = 1235 },
                new() { MaximumLessorCommission = 1234.5m, LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent },
                new() { MaximumLesseeCommission = 1234.5m, LesseeCommissionUnit = Residential.ListingCommissionUnitType.Percent },
                new() { MaximumListingBrokerCommission = 1234.5m, ListingBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent },
                new() { MaximumTenantBrokerCommission = 1234.5m, TenantBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent }
            ];
            RentResidentialListingSearchCriteria[] nonmatching =
            [
                new() { MinimumFloorArea = 1235 }, new() { MaximumFloorArea = 1234 },
                new() { MaximumManagementFee = 1234 }, new() { NoSecurityDeposit = true }, new() { NoKeyMoney = true },
                new() { MaximumLessorCommission = 1234, LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent }, new() { MaximumLesseeCommission = 1234, LesseeCommissionUnit = Residential.ListingCommissionUnitType.Percent },
                new() { MaximumListingBrokerCommission = 1234, ListingBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent }, new() { MaximumTenantBrokerCommission = 1234, TenantBrokerCommissionUnit = Residential.ListingCommissionUnitType.Percent }
            ];
            foreach (var criteria in matching)
            {
                var search = db.SelectRentResidentialListings(criteria);
                Assert.IsFalse(search.IsError, search.Error.FullDump);
                Assert.AreEqual(listing.Id, search.ListingSearchResult.Single().Id);
            }
            foreach (var criteria in nonmatching)
            {
                var search = db.SelectRentResidentialListings(criteria);
                Assert.IsFalse(search.IsError, search.Error.FullDump);
                Assert.AreEqual(0, search.ListingSearchResult.Count);
            }

            using var reopened = new ResidentialEditor(saved, false, new NavigationStub(), null!, null!, new RentResidentialListingService(db), null!);
            Assert.IsFalse(reopened.IsInfoBarErrorOpen, reopened.InfoBarErrorMessage);
            Assert.AreEqual("1235", reopened.ManagementFee);
            foreach (var value in new[] { reopened.FloorExclusiveAreaSqm, reopened.SecurityDeposit, reopened.KeyMoney, reopened.RenewalFee, reopened.RecontractFee, reopened.ContractPeriodYears, reopened.LessorCommission, reopened.LesseeCommission, reopened.ListingBrokerCommission, reopened.TenantBrokerCommission })
                Assert.AreEqual(displayed, value);
            reopened.Name = "Updated";
            await reopened.Save();
            Assert.IsFalse(reopened.IsDirty, reopened.InfoBarErrorMessage);
            var resaved = db.SelectRentResidentialListingById(propertyId, listing.Id);
            Assert.IsFalse(resaved.IsError, resaved.Error.FullDump);
            Assert.IsNotNull(resaved.Listing);
            Assert.AreEqual("1234.5", resaved.Listing.FloorExclusiveAreaSqm);
            Assert.AreEqual("1234.5", resaved.Listing.LessorCommission);
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture == "en-US" ? "de-DE" : "en-US");
            using (var otherCulture = new ResidentialEditor(resaved.Listing, false, new NavigationStub(), null!, null!, new RentResidentialListingService(db), null!))
            {
                var expected = culture == "en-US" ? "1234,5" : "1234.5";
                Assert.AreEqual(expected, otherCulture.FloorExclusiveAreaSqm);
                Assert.AreEqual("1235", otherCulture.ManagementFee);
                Assert.AreEqual(expected, otherCulture.LessorCommission);
                otherCulture.Name = "Other culture";
                await otherCulture.Save();
                Assert.IsFalse(otherCulture.IsDirty, otherCulture.InfoBarErrorMessage);
                var cultureSaved = db.SelectRentResidentialListingById(propertyId, listing.Id);
                Assert.IsNotNull(cultureSaved.Listing);
                Assert.AreEqual("1234.5", cultureSaved.Listing.FloorExclusiveAreaSqm);
                Assert.AreEqual("1234.5", cultureSaved.Listing.LessorCommission);
            }
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            reopened.LessorCommission = "－１";
            await reopened.Save();
            Assert.IsTrue(reopened.IsDirty);
            Assert.IsTrue(reopened.IsInfoBarErrorOpen);
            Assert.AreEqual("1234.5", db.SelectRentResidentialListingById(propertyId, listing.Id).Listing!.LessorCommission);
            reopened.SecurityDeposit = "０";
            reopened.KeyMoney = "０";
            reopened.FloorExclusiveAreaSqm = " ";
            reopened.LessorCommission = " ";
            await reopened.Save();
            Assert.IsFalse(reopened.IsDirty, reopened.InfoBarErrorMessage);
            var zeros = db.SelectRentResidentialListings(new() { NoSecurityDeposit = true, NoKeyMoney = true });
            Assert.IsFalse(zeros.IsError, zeros.Error.FullDump);
            Assert.AreEqual(listing.Id, zeros.ListingSearchResult.Single().Id);
            var cleared = db.SelectRentResidentialListingById(propertyId, listing.Id);
            Assert.IsNotNull(cleared.Listing);
            Assert.AreEqual("", cleared.Listing.FloorExclusiveAreaSqm);
            Assert.AreEqual("", cleared.Listing.LessorCommission);
            using var clearedEditor = new ResidentialEditor(cleared.Listing, false, new NavigationStub(), null!, null!, new RentResidentialListingService(db), null!);
            Assert.AreEqual("", clearedEditor.FloorExclusiveAreaSqm);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            SqliteConnection.ClearAllPools();
            File.Delete(path);
            if (Directory.Exists(listingDirectory)) Directory.Delete(listingDirectory);
            if (Directory.Exists(propertyDirectory)) Directory.Delete(propertyDirectory);
        }
    }

    [TestMethod]
    [DataRow("en-US", " １，２３４．５ ", "1234.5")]
    [DataRow("de-DE", " １．２３４，５ ", "1234,5")]
    public async Task CommercialEditor_NormalizesCommissionsAndSearchesAcrossReopen(string culture, string input, string displayed)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var propertyId = $"numeric-{Guid.NewGuid():N}";
        var propertyDirectory = Path.Combine(App.PropertyBlobDataFolder, propertyId);
        var listingDirectory = Path.Combine(propertyDirectory, "listing");
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Commercial.Property(propertyId, EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentCommercial(property).IsError);
            var listing = new Commercial.Listing("listing", EntityStatus.New, propertyId, EntityStatus.Saved, false, property.Name, string.Empty);
            using var editor = new CommercialEditor(listing, false, new NavigationStub(), null!, null!, new RentCommercialListingService(db), null!);
            editor.Name = "Unit";
            editor.Chinryou = culture == "de-DE" ? "１．０００，００" : "１，０００．００";
            editor.FloorArea = input;
            editor.ManagementFee = "1235";
            editor.SecurityDeposit = input;
            editor.KeyMoney = input;
            editor.LessorCommission = input;
            editor.LesseeCommission = input;
            editor.ListingBrokerCommission = input;
            editor.TenantBrokerCommission = input;
            await editor.Save();
            Assert.IsFalse(editor.IsDirty, editor.InfoBarErrorMessage);
            var result = db.SelectRentCommercialListingById(propertyId, listing.Id);
            Assert.IsFalse(result.IsError, result.Error.FullDump);
            Assert.IsNotNull(result.Listing);
            var saved = result.Listing;
            Assert.AreEqual(1000m, saved.Chinryou);
            Assert.AreEqual("1234.5", saved.FloorArea);
            Assert.AreEqual(1235m, saved.ManagementFee);
            foreach (var value in new[] { saved.LessorCommission, saved.LesseeCommission, saved.ListingBrokerCommission, saved.TenantBrokerCommission })
                Assert.AreEqual("1234.5", value);

            RentCommercialListingSearchCriteria[] matching =
            [
                new() { MinimumRent = 1000, MaximumRent = 1000 },
                new() { MinimumFloorArea = 1234.5m, MaximumFloorArea = 1234.5m }, new() { MaximumManagementFee = 1235 },
                new() { MaximumLessorCommission = 1234.5m, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, new() { MaximumLesseeCommission = 1234.5m, LesseeCommissionUnit = Commercial.ListingCommissionUnitType.Percent },
                new() { MaximumListingBrokerCommission = 1234.5m, ListingBrokerCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, new() { MaximumTenantBrokerCommission = 1234.5m, TenantBrokerCommissionUnit = Commercial.ListingCommissionUnitType.Percent }
            ];
            RentCommercialListingSearchCriteria[] nonmatching =
            [
                new() { MaximumManagementFee = 1234 }, new() { NoSecurityDeposit = true }, new() { NoKeyMoney = true },
                new() { MaximumLessorCommission = 1234, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, new() { MaximumLesseeCommission = 1234, LesseeCommissionUnit = Commercial.ListingCommissionUnitType.Percent },
                new() { MaximumListingBrokerCommission = 1234, ListingBrokerCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, new() { MaximumTenantBrokerCommission = 1234, TenantBrokerCommissionUnit = Commercial.ListingCommissionUnitType.Percent }
            ];
            foreach (var criteria in matching)
            {
                var search = db.SelectRentCommercialListings(criteria);
                Assert.IsFalse(search.IsError, search.Error.FullDump);
                Assert.AreEqual(listing.Id, search.ListingSearchResult.Single().Id);
            }
            foreach (var criteria in nonmatching)
            {
                var search = db.SelectRentCommercialListings(criteria);
                Assert.IsFalse(search.IsError, search.Error.FullDump);
                Assert.AreEqual(0, search.ListingSearchResult.Count);
            }

            using var reopened = new CommercialEditor(saved, false, new NavigationStub(), null!, null!, new RentCommercialListingService(db), null!);
            Assert.IsFalse(reopened.IsInfoBarErrorOpen, reopened.InfoBarErrorMessage);
            Assert.AreEqual(displayed, reopened.FloorArea);
            foreach (var value in new[] { reopened.LessorCommission, reopened.LesseeCommission, reopened.ListingBrokerCommission, reopened.TenantBrokerCommission })
                Assert.AreEqual(displayed, value);
            reopened.Name = "Updated";
            await reopened.Save();
            Assert.IsFalse(reopened.IsDirty, reopened.InfoBarErrorMessage);
            var resaved = db.SelectRentCommercialListingById(propertyId, listing.Id);
            Assert.IsFalse(resaved.IsError, resaved.Error.FullDump);
            Assert.IsNotNull(resaved.Listing);
            Assert.AreEqual("1234.5", resaved.Listing.LessorCommission);
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture == "en-US" ? "de-DE" : "en-US");
            using (var otherCulture = new CommercialEditor(resaved.Listing, false, new NavigationStub(), null!, null!, new RentCommercialListingService(db), null!))
            {
                var expected = culture == "en-US" ? "1234,5" : "1234.5";
                Assert.AreEqual(expected, otherCulture.FloorArea);
                Assert.AreEqual(expected, otherCulture.LessorCommission);
                otherCulture.Name = "Other culture";
                await otherCulture.Save();
                Assert.IsFalse(otherCulture.IsDirty, otherCulture.InfoBarErrorMessage);
                var cultureSaved = db.SelectRentCommercialListingById(propertyId, listing.Id);
                Assert.IsNotNull(cultureSaved.Listing);
                Assert.AreEqual("1234.5", cultureSaved.Listing.FloorArea);
                Assert.AreEqual("1234.5", cultureSaved.Listing.LessorCommission);
            }
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            reopened.LessorCommission = "－１";
            await reopened.Save();
            Assert.IsTrue(reopened.IsDirty);
            Assert.IsTrue(reopened.IsInfoBarErrorOpen);
            Assert.AreEqual("1234.5", db.SelectRentCommercialListingById(propertyId, listing.Id).Listing!.LessorCommission);
            reopened.FloorArea = " ";
            reopened.LessorCommission = " ";
            await reopened.Save();
            Assert.IsFalse(reopened.IsDirty, reopened.InfoBarErrorMessage);
            var cleared = db.SelectRentCommercialListingById(propertyId, listing.Id);
            Assert.IsNotNull(cleared.Listing);
            Assert.AreEqual("", cleared.Listing.FloorArea);
            Assert.AreEqual("", cleared.Listing.LessorCommission);
            using var clearedEditor = new CommercialEditor(cleared.Listing, false, new NavigationStub(), null!, null!, new RentCommercialListingService(db), null!);
            Assert.AreEqual("", clearedEditor.FloorArea);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            SqliteConnection.ClearAllPools();
            File.Delete(path);
            if (Directory.Exists(listingDirectory)) Directory.Delete(listingDirectory);
            if (Directory.Exists(propertyDirectory)) Directory.Delete(propertyDirectory);
        }
    }

    private sealed class NavigationStub : INavigationGenericService
    {
        public void Initialize(Frame frame, List<(string Tag, string Label, Type? Page)> pages) { }
        public Frame? GetFrame() => null;
        public bool NavigateTo(object? selectedPage, object? param) => true;
        public bool IsCurrentPageSameAs(object? selectedPage) => true;
    }
}
