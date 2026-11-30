using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml.Controls;
using ZumenSearch;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Application.Services.Rent.Commercials;
using ZumenSearch.Application.Services.Rent.Residentials;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;
using ZumenSearch.Presentation.Services.Contracts;
using Commercial = ZumenSearch.Domain.Entities.Rent.Commercials;
using Residential = ZumenSearch.Domain.Entities.Rent.Residentials;
using CommercialEditor = ZumenSearch.Presentation.Features.Rent.Commercials.ViewModels.PropertyViewModel;
using ResidentialEditor = ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels.PropertyViewModel;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class BuildingAgeSearchTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void AgeSearch_UsesCalendarMonthsAndDistinguishesUnknownFrom1900(bool residential)
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        var prefix = $"age-{Guid.NewGuid():N}-";
        var current = DateTime.Now;
        var month = new DateTimeOffset(current.Year, current.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var dates = new (string Name, DateTimeOffset? Date)[]
        {
            ("unknown", null),
            ("old1900", new DateTimeOffset(1900, 1, 1, 0, 0, 0, TimeSpan.Zero)),
            ("other1900", new DateTimeOffset(1900, 12, 1, 0, 0, 0, TimeSpan.Zero)),
            ("older", month.AddMonths(-121)),
            ("equal", month.AddMonths(-120)),
            ("newer", month.AddMonths(-119)),
            ("oneMonth", month.AddMonths(-1)),
            ("current", month),
            ("future", month.AddMonths(1))
        };
        try
        {
            using var db = new DataAccessService();
            var initialized = db.InitializeDatabase(path);
            Assert.IsFalse(initialized.IsError, initialized.Error.FullDump);
            foreach (var (name, date) in dates)
            {
                var id = prefix + name;
                if (residential)
                {
                    var property = new Residential.Property(id, EntityStatus.New);
                    property.SetName(name);
                    property.SetBuiltYearAndMonth(date);
                    var saved = db.UpsertRentResidential(property);
                    Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                    var listing = new Residential.Listing(name, EntityStatus.New, id, EntityStatus.Saved, false, name, string.Empty);
                    listing.SetName(name);
                    var savedListing = db.UpsertRentResidentialListing(id, listing);
                    Assert.IsFalse(savedListing.IsError, savedListing.Error.FullDump);
                    var loaded = db.SelectRentResidentialById(id);
                    Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                    Assert.IsNotNull(loaded.Property);
                    Assert.AreEqual(date?.DateTime, loaded.Property.BuiltYearAndMonth?.DateTime);
                    if (name == "old1900" || name == "unknown")
                    {
                        using var editor = new ResidentialEditor(loaded.Property, false, new NavigationStub(), null!, null!, null!, null!, null!, null!, null!);
                        Assert.AreEqual(date?.DateTime, editor.BuiltYearAndMonth?.DateTime);
                    }
                }
                else
                {
                    var property = new Commercial.Property(id, EntityStatus.New);
                    property.SetName(name);
                    property.SetBuiltYearAndMonth(date);
                    var saved = db.UpsertRentCommercial(property);
                    Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                    var listing = new Commercial.Listing(name, EntityStatus.New, id, EntityStatus.Saved, false, name, string.Empty);
                    listing.SetName(name);
                    var savedListing = db.UpsertRentCommercialListing(id, listing);
                    Assert.IsFalse(savedListing.IsError, savedListing.Error.FullDump);
                    var loaded = db.SelectRentCommercialById(id);
                    Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                    Assert.IsNotNull(loaded.Property);
                    Assert.AreEqual(date?.DateTime, loaded.Property.BuiltYearAndMonth?.DateTime);
                    if (name == "old1900" || name == "unknown")
                    {
                        using var editor = new CommercialEditor(loaded.Property, false, new NavigationStub(), null!, null!, null!, null!, null!, null!, null!);
                        Assert.AreEqual(date?.DateTime, editor.BuiltYearAndMonth?.DateTime);
                    }
                }
            }

            void Matches(double maximum, params string[] expected)
            {
                var result = residential
                    ? db.SelectRentResidentialListings(new RentResidentialListingSearchCriteria { MaximumBuildingAgeYears = maximum })
                    : db.SelectRentCommercialListings(new RentCommercialListingSearchCriteria { MaximumBuildingAgeYears = maximum });
                Assert.IsFalse(result.IsError, result.Error.FullDump);
                CollectionAssert.AreEquivalent(expected, result.ListingSearchResult.Select(item => item.Id).ToArray());
            }

            Matches(double.NaN, dates.Select(item => item.Name).ToArray());
            Matches(10, "equal", "newer", "oneMonth", "current", "future");
            Matches(9.99, "newer", "oneMonth", "current", "future");
            Matches(1.0 / 12, "oneMonth", "current", "future");
            Matches(Math.BitDecrement(1.0 / 12), "current", "future");
            Matches(0, "current", "future");
            var age1900 = ((month.Year - 1900) * 12 + month.Month - 1) / 12.0;
            Matches(age1900, "old1900", "other1900", "older", "equal", "newer", "oneMonth", "current", "future");
            Matches(Math.BitDecrement(age1900), "other1900", "older", "equal", "newer", "oneMonth", "current", "future");
            Matches(double.MaxValue, "old1900", "other1900", "older", "equal", "newer", "oneMonth", "current", "future");
            foreach (var invalid in new[] { -1d, double.PositiveInfinity, double.NegativeInfinity })
            {
                var result = residential
                    ? db.SelectRentResidentialListings(new RentResidentialListingSearchCriteria { MaximumBuildingAgeYears = invalid })
                    : db.SelectRentCommercialListings(new RentCommercialListingSearchCriteria { MaximumBuildingAgeYears = invalid });
                Assert.IsTrue(result.IsError);
                Assert.AreEqual(ErrorInfo.ErrType.UserInput, result.Error.Type);
            }
            if (residential)
            {
                var loaded = db.SelectRentResidentialById(prefix + "old1900");
                Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                Assert.IsNotNull(loaded.Property);
                loaded.Property.SetBuiltYearAndMonth(null);
                var saved = db.UpsertRentResidential(loaded.Property);
                Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                var cleared = db.SelectRentResidentialById(prefix + "old1900");
                Assert.IsFalse(cleared.IsError, cleared.Error.FullDump);
                Assert.IsNotNull(cleared.Property);
                Assert.IsNull(cleared.Property.BuiltYearAndMonth);
            }
            else
            {
                var loaded = db.SelectRentCommercialById(prefix + "old1900");
                Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                Assert.IsNotNull(loaded.Property);
                loaded.Property.SetBuiltYearAndMonth(null);
                var saved = db.UpsertRentCommercial(loaded.Property);
                Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                var cleared = db.SelectRentCommercialById(prefix + "old1900");
                Assert.IsFalse(cleared.IsError, cleared.Error.FullDump);
                Assert.IsNotNull(cleared.Property);
                Assert.IsNull(cleared.Property.BuiltYearAndMonth);
            }
            Matches(double.MaxValue, "other1900", "older", "equal", "newer", "oneMonth", "current", "future");
            Assert.AreEqual(month.Year, DateTime.Now.Year, "Test crossed a calendar month.");
            Assert.AreEqual(month.Month, DateTime.Now.Month, "Test crossed a calendar month.");
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
            foreach (var (name, _) in dates)
            {
                var directory = Path.Combine(App.PropertyBlobDataFolder, prefix + name);
                if (Directory.Exists(directory)) Directory.Delete(directory);
            }
        }
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task PropertyEditor_Cleared1900DateRemainsUnsetAfterSave(bool residential)
    {
        var path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        var id = $"age-clear-{Guid.NewGuid():N}";
        var directory = Path.Combine(App.PropertyBlobDataFolder, id);
        try
        {
            using var db = new DataAccessService();
            var initialized = db.InitializeDatabase(path);
            Assert.IsFalse(initialized.IsError, initialized.Error.FullDump);
            var date = new DateTimeOffset(1900, 1, 1, 0, 0, 0, TimeSpan.Zero);
            if (residential)
            {
                var property = new Residential.Property(id, EntityStatus.New);
                property.SetName("Building");
                property.SetBuiltYearAndMonth(date);
                var saved = db.UpsertRentResidential(property);
                Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                var loaded = db.SelectRentResidentialById(id);
                Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                Assert.IsNotNull(loaded.Property);
                using var editor = new ResidentialEditor(loaded.Property, false, new NavigationStub(), null!, null!, null!, new RentResidentialPropertyService(db), null!, null!, null!);
                Assert.AreEqual(1900, editor.BuiltYearAndMonth!.Value.Year);
                editor.BuiltYearAndMonth = null;
                Assert.AreEqual(string.Empty, editor.BuiltYearAndMonthPreview);
                await editor.Save();
                Assert.IsFalse(editor.IsDirty);
                var reopened = db.SelectRentResidentialById(id);
                Assert.IsFalse(reopened.IsError, reopened.Error.FullDump);
                Assert.IsNotNull(reopened.Property);
                Assert.IsNull(reopened.Property.BuiltYearAndMonth);
            }
            else
            {
                var property = new Commercial.Property(id, EntityStatus.New);
                property.SetName("Building");
                property.SetBuiltYearAndMonth(date);
                var saved = db.UpsertRentCommercial(property);
                Assert.IsFalse(saved.IsError, saved.Error.FullDump);
                var loaded = db.SelectRentCommercialById(id);
                Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
                Assert.IsNotNull(loaded.Property);
                using var editor = new CommercialEditor(loaded.Property, false, new NavigationStub(), null!, null!, null!, new RentCommercialPropertyService(db), null!, null!, null!);
                Assert.AreEqual(1900, editor.BuiltYearAndMonth!.Value.Year);
                editor.BuiltYearAndMonth = null;
                Assert.AreEqual(string.Empty, editor.BuiltYearAndMonthPreview);
                await editor.Save();
                Assert.IsFalse(editor.IsDirty);
                var reopened = db.SelectRentCommercialById(id);
                Assert.IsFalse(reopened.IsError, reopened.Error.FullDump);
                Assert.IsNotNull(reopened.Property);
                Assert.IsNull(reopened.Property.BuiltYearAndMonth);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
            if (Directory.Exists(directory)) Directory.Delete(directory);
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
