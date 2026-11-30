using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml.Controls;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.ValueObjects;
using ZumenSearch.Infrastructure.DataAccess;
using ZumenSearch.Presentation.Services.Contracts;
using Commercial = ZumenSearch.Domain.Entities.Rent.Commercials;
using Residential = ZumenSearch.Domain.Entities.Rent.Residentials;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class ListingExactNumericSearchTests
{
    [TestMethod]
    public void Residential_ExactBoundariesAndInvalidValues()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Residential.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentResidential(property).IsError);
            foreach (var (id, area, yen) in new[] { ("below", "10.00", 999_999_999_998m), ("equal", "10.01", 999_999_999_999m), ("above", "10.02", 1_000_000_000_000m), ("maximum", "1000000", 1_000_000_000_000m) })
            {
                var listing = new Residential.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                listing.SetName(id);
                listing.SetChinryou(yen);
                listing.SetManagementFee(yen.ToString(CultureInfo.InvariantCulture));
                listing.SetFloorExclusiveAreaSqm(area);
                listing.SetLessorCommission(area);
                var result = db.UpsertRentResidentialListing(property.Id, listing);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
            }

            void Matches(RentResidentialListingSearchCriteria criteria, params string[] expected)
            {
                var result = db.SelectRentResidentialListings(criteria);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
                CollectionAssert.AreEquivalent(expected, result.ListingSearchResult.Select(item => item.Id).ToArray());
            }

            Matches(new() { MinimumRent = 999_999_999_999m, MaximumRent = 999_999_999_999m }, "equal");
            Matches(new() { MaximumManagementFee = 999_999_999_999m }, "below", "equal");
            Matches(new() { MinimumFloorArea = 10.01m, MaximumFloorArea = 10.01m }, "equal");
            Matches(new() { MinimumFloorArea = 1_000_000m, MaximumFloorArea = 1_000_000m }, "maximum");
            Matches(new() { MaximumLessorCommission = 10.01m, LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent }, "below", "equal");
            Matches(new() { MaximumLessorCommission = 1_000_000m, LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent }, "below", "equal", "above", "maximum");
            var loaded = db.SelectRentResidentialListingById(property.Id, "equal");
            Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
            Assert.AreEqual("10.01", loaded.Listing!.FloorExclusiveAreaSqm);
            Assert.AreEqual("10.01", loaded.Listing.LessorCommission);
            Assert.AreEqual(999_999_999_999m, loaded.Listing.Chinryou);
            foreach (var criteria in new[] { new RentResidentialListingSearchCriteria { MinimumRent = 1_000_000_000_001m }, new() { MaximumManagementFee = 0.01m }, new() { MaximumFloorArea = 10.001m }, new() { MaximumLessorCommission = 1.001m, LessorCommissionUnit = Residential.ListingCommissionUnitType.Percent }, new() { MaximumLessorCommission = 0.01m, LessorCommissionUnit = Residential.ListingCommissionUnitType.Yen } })
            {
                var result = db.SelectRentResidentialListings(criteria);
                Assert.IsTrue(result.IsError);
                Assert.AreEqual(ErrorInfo.ErrType.UserInput, result.Error.Type);
            }
            var invalid = new Residential.Listing("invalid", EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
            invalid.SetName("invalid");
            invalid.SetFloorExclusiveAreaSqm("1.001");
            Assert.IsTrue(db.UpsertRentResidentialListing(property.Id, invalid).IsError);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Commercial_ExactBoundariesAndInvalidValues()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        try
        {
            using var db = new DataAccessService();
            Assert.IsFalse(db.InitializeDatabase(path).IsError);
            var property = new Commercial.Property("property", EntityStatus.New);
            property.SetName("Building");
            Assert.IsFalse(db.UpsertRentCommercial(property).IsError);
            foreach (var (id, area, yen) in new[] { ("below", "10.00", 999_999_999_998m), ("equal", "10.01", 999_999_999_999m), ("above", "10.02", 1_000_000_000_000m), ("maximum", "1000000", 1_000_000_000_000m) })
            {
                var listing = new Commercial.Listing(id, EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
                listing.SetName(id);
                listing.SetChinryou(yen);
                listing.SetManagementFee(yen);
                listing.SetFloorArea(area);
                listing.SetLessorCommission(area);
                var result = db.UpsertRentCommercialListing(property.Id, listing);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
            }

            void Matches(RentCommercialListingSearchCriteria criteria, params string[] expected)
            {
                var result = db.SelectRentCommercialListings(criteria);
                Assert.IsFalse(result.IsError, result.Error.FullDump);
                CollectionAssert.AreEquivalent(expected, result.ListingSearchResult.Select(item => item.Id).ToArray());
            }

            Matches(new() { MinimumRent = 999_999_999_999m, MaximumRent = 999_999_999_999m }, "equal");
            Matches(new() { MaximumManagementFee = 999_999_999_999m }, "below", "equal");
            Matches(new() { MinimumFloorArea = 10.01m, MaximumFloorArea = 10.01m }, "equal");
            Matches(new() { MinimumFloorArea = 1_000_000m, MaximumFloorArea = 1_000_000m }, "maximum");
            Matches(new() { MaximumLessorCommission = 10.01m, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, "below", "equal");
            Matches(new() { MaximumLessorCommission = 1_000_000m, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, "below", "equal", "above", "maximum");
            var loaded = db.SelectRentCommercialListingById(property.Id, "equal");
            Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
            Assert.AreEqual("10.01", loaded.Listing!.FloorArea);
            Assert.AreEqual("10.01", loaded.Listing.LessorCommission);
            Assert.AreEqual(999_999_999_999m, loaded.Listing.Chinryou);
            foreach (var criteria in new[] { new RentCommercialListingSearchCriteria { MinimumRent = 1_000_000_000_001m }, new() { MaximumManagementFee = 0.01m }, new() { MaximumFloorArea = 10.001m }, new() { MaximumLessorCommission = 1.001m, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Percent }, new() { MaximumLessorCommission = 0.01m, LessorCommissionUnit = Commercial.ListingCommissionUnitType.Yen } })
            {
                var result = db.SelectRentCommercialListings(criteria);
                Assert.IsTrue(result.IsError);
                Assert.AreEqual(ErrorInfo.ErrType.UserInput, result.Error.Type);
            }
            var invalid = new Commercial.Listing("invalid", EntityStatus.New, property.Id, EntityStatus.Saved, false, property.Name, string.Empty);
            invalid.SetName("invalid");
            invalid.SetManagementFee(0.01m);
            Assert.IsTrue(db.UpsertRentCommercialListing(property.Id, invalid).IsError);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }

    [TestMethod]
    [DataRow("area", "1.001", "専有面積")]
    [DataRow("rent", "1000000000001", "賃料")]
    [DataRow("fee", "0.01", "共益費・管理費")]
    [DataRow("percent", "1.001", "貸主手数料")]
    [DataRow("yen", "1.01", "貸主手数料")]
    public async Task Editors_RejectInvalidNumericInputBeforeApplyingValues(string field, string input, string label)
    {
        var original = CultureInfo.CurrentCulture;
        var propertyId = $"numeric-validation-{Guid.NewGuid():N}";
        var propertyDirectory = Path.Combine(ZumenSearch.App.PropertyBlobDataFolder, propertyId);
        var listingDirectory = Path.Combine(propertyDirectory, "listing");
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var residential = new Residential.Listing("listing", EntityStatus.New, propertyId, EntityStatus.Saved, false, "Building", string.Empty);
            using (var editor = new ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels.ListingViewModel(residential, false, new NavigationStub(), null!, null!, null!, null!))
            {
                editor.Name = "Unit";
                switch (field)
                {
                    case "area":
                        editor.FloorExclusiveAreaSqm = input;
                        break;
                    case "rent":
                        editor.Chinryou = input;
                        break;
                    case "fee":
                        editor.ManagementFee = input;
                        break;
                    case "percent":
                        editor.LessorCommission = input;
                        break;
                    case "yen":
                        editor.SelectedLessorCommissionUnit = editor.CommissionUnitTypes.First(x => x.Key == Residential.ListingCommissionUnitType.Yen);
                        editor.LessorCommission = input;
                        break;
                }
                await editor.Save();
                Assert.IsTrue(editor.IsInfoBarErrorOpen);
                StringAssert.Contains(editor.InfoBarErrorMessage, label);
                Assert.AreEqual(EntityStatus.New, residential.Status);
                Assert.AreEqual(string.Empty, residential.Name);
            }

            var commercial = new Commercial.Listing("listing", EntityStatus.New, propertyId, EntityStatus.Saved, false, "Building", string.Empty);
            using var commercialEditor = new ZumenSearch.Presentation.Features.Rent.Commercials.ViewModels.ListingViewModel(commercial, false, new NavigationStub(), null!, null!, null!, null!);
            commercialEditor.Name = "Unit";
            switch (field)
            {
                case "area":
                    commercialEditor.FloorArea = input;
                    break;
                case "rent":
                    commercialEditor.Chinryou = input;
                    break;
                case "fee":
                    commercialEditor.ManagementFee = input;
                    break;
                case "percent":
                    commercialEditor.LessorCommission = input;
                    break;
                case "yen":
                    commercialEditor.SelectedLessorCommissionUnit = commercialEditor.CommissionUnitTypes.First(x => x.Key == Commercial.ListingCommissionUnitType.Yen);
                    commercialEditor.LessorCommission = input;
                    break;
            }
            await commercialEditor.Save();
            Assert.IsTrue(commercialEditor.IsInfoBarErrorOpen);
            StringAssert.Contains(commercialEditor.InfoBarErrorMessage, label);
            Assert.AreEqual(EntityStatus.New, commercial.Status);
            Assert.AreEqual(string.Empty, commercial.Name);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
            if (Directory.Exists(listingDirectory)) Directory.Delete(listingDirectory);
            if (Directory.Exists(propertyDirectory)) Directory.Delete(propertyDirectory);
        }
    }

    [TestMethod]
    public void NumericInput_UsesCultureAndRejectsExcessPrecisionWithoutRounding()
    {
        var german = CultureInfo.GetCultureInfo("de-DE");
        Assert.AreEqual(1234.5m, ListingNumericValue.ParseOptional("１．２３４，５００", ListingNumericValue.MaximumArea, 2, german, "面積"));
        Assert.AreEqual(1m, ListingNumericValue.ParseOptional("1,000", ListingNumericValue.MaximumYen, 0, german, "料金"));
        Assert.IsNull(ListingNumericValue.ParseOptional(" ", ListingNumericValue.MaximumArea, 2, german, "面積"));
        Assert.ThrowsExactly<ArgumentException>(() => ListingNumericValue.ParseOptional("0,00000000000000000000000000001", ListingNumericValue.MaximumArea, 2, german, "面積"));
        Assert.ThrowsExactly<ArgumentException>(() => ListingNumericValue.ParseOptional("1,001", ListingNumericValue.MaximumArea, 2, german, "面積"));
        Assert.ThrowsExactly<ArgumentException>(() => ListingNumericValue.ParseOptional("0,01", ListingNumericValue.MaximumYen, 0, german, "料金"));
        Assert.ThrowsExactly<ArgumentException>(() => ListingNumericValue.ParseOptional("1000001", ListingNumericValue.MaximumArea, 2, german, "面積"));
        Assert.AreEqual(100_000_000L, ListingNumericValue.Scale(ListingNumericValue.MaximumArea, ListingNumericValue.MaximumArea, 2, "面積"));
        Assert.AreEqual(100_000_000L, ListingNumericValue.Scale(ListingNumericValue.MaximumPercent, ListingNumericValue.MaximumPercent, 2, "手数料"));
        Assert.AreEqual(1_000_000_000_000L, ListingNumericValue.Scale(ListingNumericValue.MaximumYen, ListingNumericValue.MaximumYen, 0, "料金"));
    }

    [TestMethod]
    public void SearchInputs_ParseExactBoundsAndRejectFractionalYen()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            var residential = new ZumenSearch.Presentation.Features.Rent.Residentials.Models.ListingSearchCriteria { MinimumRent = "１．０００，００", MaximumFloorArea = "１０，０１", MaximumLessorCommission = "２，５０", LessorCommissionUnit = new(Residential.ListingCommissionUnitType.Percent) };
            var commercial = new ZumenSearch.Presentation.Features.Rent.Commercials.Models.ListingSearchCriteria { MinimumRent = "１．０００，００", MaximumFloorArea = "１０，０１", MaximumLessorCommission = "２，５０", LessorCommissionUnit = new(Commercial.ListingCommissionUnitType.Percent) };
            var residentialQuery = residential.ToApplicationQuery();
            var commercialQuery = commercial.ToApplicationQuery();
            Assert.AreEqual(1000m, residentialQuery.MinimumRent);
            Assert.AreEqual(10.01m, residentialQuery.MaximumFloorArea);
            Assert.AreEqual(2.5m, residentialQuery.MaximumLessorCommission);
            Assert.AreEqual(1000m, commercialQuery.MinimumRent);
            Assert.AreEqual(10.01m, commercialQuery.MaximumFloorArea);
            Assert.AreEqual(2.5m, commercialQuery.MaximumLessorCommission);
            residential.LessorCommissionUnit = new(Residential.ListingCommissionUnitType.Yen);
            commercial.LessorCommissionUnit = new(Commercial.ListingCommissionUnitType.Yen);
            Assert.ThrowsExactly<ArgumentException>(() => residential.ToApplicationQuery());
            Assert.ThrowsExactly<ArgumentException>(() => commercial.ToApplicationQuery());
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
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
