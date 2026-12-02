using Microsoft.Data.Sqlite;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Entities.Person;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.Enums.Rent.Parkings;
using ZumenSearch.Domain.Entities.Rent.Parkings;
using ZumenSearch.Infrastructure.DataAccess;
using ParkingListing = ZumenSearch.Domain.Entities.Rent.Parkings.Listing;
using ParkingProperty = ZumenSearch.Domain.Entities.Rent.Parkings.Property;
using ResidentialListing = ZumenSearch.Domain.Entities.Rent.Residentials.Listing;
using ResidentialProperty = ZumenSearch.Domain.Entities.Rent.Residentials.Property;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class RentParkingWorkflowTests
{
    [TestMethod]
    public void PropertyCommonFieldsAttachmentsAndAssociations_RoundTrip()
    {
        using var db = new TestDatabase();
        var lessor = NewPerson("property-lessor", "Parking Lessor");
        var broker = NewPerson("property-broker", "Parking Broker");
        Assert.IsFalse(db.Access.UpsertRentLessor(lessor).IsError);
        Assert.IsFalse(db.Access.UpsertBroker(broker).IsError);

        var property = NewProperty("parking-property-a", "Sakura Parking");
        property.SetFudousanId("1234567890123");
        property.SetIsUnitLevelOwnership(true);
        property.SetRemarks("Building-level remarks");
        property.Pictures.Add(new PropertyPicture("property-picture-a", "exterior.jpg", EntityStatus.New)
        {
            PictureType = PropertyPictureType.Gaikan,
            Description = "Exterior view",
            IsMain = true
        });
        property.Pdfs.Add(new PropertyPdf("property-pdf-a", "parking-plan.pdf", "parking-plan.png", EntityStatus.New)
        {
            PdfType = PropertyPdfType.Architectural,
            Description = "Parking plan",
            IsMain = true
        });
        property.Lessors.Add(lessor);
        property.Brokers.Add(broker);
        Assert.IsFalse(db.Access.UpsertRentParking(property).IsError);

        var loaded = db.Access.SelectRentParkingById(property.Id);
        Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
        Assert.IsNotNull(loaded.Property);
        Assert.AreEqual("Sakura Parking", loaded.Property.Name);
        Assert.AreEqual("1234567890123", loaded.Property.FudousanId);
        Assert.AreEqual(PropertyContextType.RentParking, loaded.Property.PropertyContextType);
        Assert.IsTrue(loaded.Property.IsUnitLevelOwnership);
        Assert.AreEqual("Building-level remarks", loaded.Property.Remarks);
        Assert.AreEqual(1, loaded.Property.Pictures.Count);
        Assert.AreEqual("property-picture-a", loaded.Property.Pictures[0].Id);
        Assert.AreEqual("exterior.jpg", loaded.Property.Pictures[0].ImageFilename);
        Assert.AreEqual(PropertyPictureType.Gaikan, loaded.Property.Pictures[0].PictureType);
        Assert.AreEqual("Exterior view", loaded.Property.Pictures[0].Description);
        Assert.IsTrue(loaded.Property.Pictures[0].IsMain);
        Assert.AreEqual(1, loaded.Property.Pdfs.Count);
        Assert.AreEqual("property-pdf-a", loaded.Property.Pdfs[0].Id);
        Assert.AreEqual("parking-plan.pdf", loaded.Property.Pdfs[0].PdfFilename);
        Assert.AreEqual("parking-plan.png", loaded.Property.Pdfs[0].ThumbnailFilename);
        Assert.AreEqual(PropertyPdfType.Architectural, loaded.Property.Pdfs[0].PdfType);
        Assert.AreEqual("Parking plan", loaded.Property.Pdfs[0].Description);
        Assert.IsTrue(loaded.Property.Pdfs[0].IsMain);
        CollectionAssert.AreEquivalent(new[] { lessor.Id }, loaded.Property.Lessors.Select(person => person.Id).ToArray());
        CollectionAssert.AreEquivalent(new[] { broker.Id }, loaded.Property.Brokers.Select(person => person.Id).ToArray());
    }

    [TestMethod]
    public void ListingRentFeesAttachmentsAndAssociations_RoundTrip()
    {
        using var db = new TestDatabase();
        var property = NewProperty("parking-property", "Covered Garage");
        Assert.IsFalse(db.Access.UpsertRentParking(property).IsError);
        var lessor = NewPerson("listing-lessor", "Unit Lessor");
        var broker = NewPerson("listing-broker", "Unit Broker");
        Assert.IsFalse(db.Access.UpsertRentLessor(lessor).IsError);
        Assert.IsFalse(db.Access.UpsertBroker(broker).IsError);

        var listing = NewListing(property, "parking-listing", "Covered stall 12");
        listing.SetChinryou(32000m);
        listing.SetSecurityDeposit("1");
        listing.SetSecurityDepositUnitTypeLabel(FeeUnitType.Months);
        listing.SetKeyMoney("5000");
        listing.SetKeyMoneyUnitTypeLabel(FeeUnitType.Yen);
        listing.SetRemarks("Unit-level remarks");
        listing.Pictures.Add(new ListingPicture("listing-picture-a", "stall.jpg", EntityStatus.New)
        {
            PictureType = ListingPictureType.ParkingSpace,
            Description = "Covered stall",
            IsMain = true
        });
        listing.Pdfs.Add(new ListingPdf("listing-pdf-a", "stall-details.pdf", "stall-details.png", EntityStatus.New)
        {
            PdfType = ListingPdfType.Maisoku,
            Description = "Parking listing sheet",
            IsMain = true
        });
        listing.Lessors.Add(lessor);
        listing.Brokers.Add(broker);
        Assert.IsFalse(db.Access.UpsertRentParkingListing(property.Id, listing).IsError);

        var loaded = db.Access.SelectRentParkingListingById(property.Id, listing.Id);
        Assert.IsFalse(loaded.IsError, loaded.Error.FullDump);
        Assert.IsNotNull(loaded.Listing);
        Assert.AreEqual("Covered stall 12", loaded.Listing.Name);
        Assert.AreEqual(property.Id, loaded.Listing.PropertyId);
        Assert.AreEqual(32000m, loaded.Listing.Chinryou);
        Assert.AreEqual("1", loaded.Listing.SecurityDeposit);
        Assert.AreEqual(FeeUnitType.Months, loaded.Listing.SecurityDepositUnit);
        Assert.AreEqual("5000", loaded.Listing.KeyMoney);
        Assert.AreEqual(FeeUnitType.Yen, loaded.Listing.KeyMoneyUnit);
        Assert.AreEqual("Unit-level remarks", loaded.Listing.Remarks);
        Assert.AreEqual(1, loaded.Listing.Pictures.Count);
        Assert.AreEqual("listing-picture-a", loaded.Listing.Pictures[0].Id);
        Assert.AreEqual("stall.jpg", loaded.Listing.Pictures[0].ImageFilename);
        Assert.AreEqual(ListingPictureType.ParkingSpace, loaded.Listing.Pictures[0].PictureType);
        Assert.AreEqual("Covered stall", loaded.Listing.Pictures[0].Description);
        Assert.IsTrue(loaded.Listing.Pictures[0].IsMain);
        Assert.AreEqual(1, loaded.Listing.Pdfs.Count);
        Assert.AreEqual("listing-pdf-a", loaded.Listing.Pdfs[0].Id);
        Assert.AreEqual("stall-details.pdf", loaded.Listing.Pdfs[0].PdfFilename);
        Assert.AreEqual("stall-details.png", loaded.Listing.Pdfs[0].ThumbnailFilename);
        Assert.AreEqual(ListingPdfType.Maisoku, loaded.Listing.Pdfs[0].PdfType);
        Assert.AreEqual("Parking listing sheet", loaded.Listing.Pdfs[0].Description);
        Assert.IsTrue(loaded.Listing.Pdfs[0].IsMain);
        CollectionAssert.AreEquivalent(new[] { lessor.Id }, loaded.Listing.Lessors.Select(person => person.Id).ToArray());
        CollectionAssert.AreEquivalent(new[] { broker.Id }, loaded.Listing.Brokers.Select(person => person.Id).ToArray());
    }

    [TestMethod]
    public void Duplicate_PropertyAndListing_UsesNewIdentitiesAndPreservesOriginal()
    {
        using var db = new TestDatabase();
        var property = NewProperty("parking-property", "Duplicate Garage");
        property.SetFudousanId("1234567890123");
        property.SetRemarks("Keep property data");
        property.Pictures.Add(new PropertyPicture("original-property-picture", "building.jpg", EntityStatus.New));
        property.Pdfs.Add(new PropertyPdf("original-property-pdf", "building.pdf", "building.png", EntityStatus.New));
        Assert.IsFalse(db.Access.UpsertRentParking(property).IsError);

        var listing = NewListing(property, "parking-listing", "Space A");
        listing.SetChinryou(41000m);
        listing.SetSecurityDeposit("2");
        listing.SetKeyMoney("1");
        listing.Pictures.Add(new ListingPicture("original-listing-picture", "space.jpg", EntityStatus.New));
        listing.Pdfs.Add(new ListingPdf("original-listing-pdf", "space.pdf", "space.png", EntityStatus.New));
        Assert.IsFalse(db.Access.UpsertRentParkingListing(property.Id, listing).IsError);

        var propertyCopyResult = db.Access.SelectRentParkingById(property.Id, duplicate: true);
        Assert.IsFalse(propertyCopyResult.IsError, propertyCopyResult.Error.FullDump);
        Assert.IsNotNull(propertyCopyResult.Property);
        var propertyCopy = propertyCopyResult.Property;
        Assert.AreNotEqual(property.Id, propertyCopy.Id);
        Assert.AreEqual(EntityStatus.New, propertyCopy.Status);
        Assert.AreEqual("Duplicate Garage", propertyCopy.Name);
        Assert.AreEqual("1234567890123", propertyCopy.FudousanId);
        Assert.AreEqual("Keep property data", propertyCopy.Remarks);
        Assert.AreEqual(0, propertyCopy.ListingSummaries.Count);
        Assert.AreEqual(1, propertyCopy.Pictures.Count);
        Assert.AreNotEqual("original-property-picture", propertyCopy.Pictures[0].Id);
        Assert.AreEqual("building.jpg", propertyCopy.Pictures[0].ImageFilename);
        Assert.AreEqual(1, propertyCopy.Pdfs.Count);
        Assert.AreNotEqual("original-property-pdf", propertyCopy.Pdfs[0].Id);
        Assert.AreEqual("building.pdf", propertyCopy.Pdfs[0].PdfFilename);

        var listingCopyResult = db.Access.SelectRentParkingListingById(property.Id, listing.Id, duplicate: true);
        Assert.IsFalse(listingCopyResult.IsError, listingCopyResult.Error.FullDump);
        Assert.IsNotNull(listingCopyResult.Listing);
        var listingCopy = listingCopyResult.Listing;
        Assert.AreNotEqual(listing.Id, listingCopy.Id);
        Assert.AreEqual(EntityStatus.New, listingCopy.Status);
        Assert.AreEqual(property.Id, listingCopy.PropertyId);
        Assert.AreEqual("Space A", listingCopy.Name);
        Assert.AreEqual(41000m, listingCopy.Chinryou);
        Assert.AreEqual("2", listingCopy.SecurityDeposit);
        Assert.AreEqual("1", listingCopy.KeyMoney);
        Assert.AreEqual(1, listingCopy.Pictures.Count);
        Assert.AreNotEqual("original-listing-picture", listingCopy.Pictures[0].Id);
        Assert.AreEqual("space.jpg", listingCopy.Pictures[0].ImageFilename);
        Assert.AreEqual(1, listingCopy.Pdfs.Count);
        Assert.AreNotEqual("original-listing-pdf", listingCopy.Pdfs[0].Id);
        Assert.AreEqual("space.pdf", listingCopy.Pdfs[0].PdfFilename);

        var original = db.Access.SelectRentParkingListingById(property.Id, listing.Id);
        Assert.IsFalse(original.IsError);
        Assert.IsNotNull(original.Listing);
        Assert.AreEqual("Space A", original.Listing.Name);
        Assert.AreEqual("original-listing-picture", original.Listing.Pictures[0].Id);
        Assert.AreEqual("original-listing-pdf", original.Listing.Pdfs[0].Id);
    }

    [TestMethod]
    public void Search_CombinesKeywordRentAndDepositFilters()
    {
        using var db = new TestDatabase();
        var target = NewProperty("parking-target", "Permit Garage");
        Assert.IsFalse(db.Access.UpsertRentParking(target).IsError);
        var selected = NewListing(target, "selected", "Standard Space");
        selected.SetChinryou(30000m);
        selected.SetSecurityDeposit("0");
        selected.SetKeyMoney("0");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, selected).IsError);
        var expensive = NewListing(target, "expensive", "Oversized Space");
        expensive.SetChinryou(50000m);
        expensive.SetSecurityDeposit("0");
        expensive.SetKeyMoney("0");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, expensive).IsError);
        var depositRequired = NewListing(target, "deposit-required", "Deposit Space");
        depositRequired.SetChinryou(32000m);
        depositRequired.SetSecurityDeposit("1");
        depositRequired.SetKeyMoney("0");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, depositRequired).IsError);
        var keyMoneyRequired = NewListing(target, "key-money-required", "Key Money Space");
        keyMoneyRequired.SetChinryou(35000m);
        keyMoneyRequired.SetSecurityDeposit("0");
        keyMoneyRequired.SetKeyMoney("1");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, keyMoneyRequired).IsError);
        var other = NewProperty("parking-other", "Unrelated Garage");
        Assert.IsFalse(db.Access.UpsertRentParking(other).IsError);
        var keywordOnListing = NewListing(other, "keyword-on-listing", "Permit Reserve");
        keywordOnListing.SetChinryou(30000m);
        keywordOnListing.SetSecurityDeposit("0");
        keywordOnListing.SetKeyMoney("0");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(other.Id, keywordOnListing).IsError);

        var propertyKeyword = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria { Keyword = "Permit Garage" });
        Assert.IsFalse(propertyKeyword.IsError, propertyKeyword.Error.FullDump);
        CollectionAssert.AreEquivalent(
            new[] { selected.Id, expensive.Id, depositRequired.Id, keyMoneyRequired.Id },
            propertyKeyword.ListingSearchResult.Select(item => item.Id).ToArray());
        var listingKeyword = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria { Keyword = "Permit Reserve" });
        Assert.IsFalse(listingKeyword.IsError, listingKeyword.Error.FullDump);
        CollectionAssert.AreEquivalent(new[] { keywordOnListing.Id }, listingKeyword.ListingSearchResult.Select(item => item.Id).ToArray());

        var rentRange = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria
        {
            Keyword = "Permit Garage",
            MinimumRent = 25000m,
            MaximumRent = 40000m
        });
        Assert.IsFalse(rentRange.IsError, rentRange.Error.FullDump);
        CollectionAssert.AreEquivalent(
            new[] { selected.Id, depositRequired.Id, keyMoneyRequired.Id },
            rentRange.ListingSearchResult.Select(item => item.Id).ToArray());

        var noSecurityDeposit = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria
        {
            Keyword = "Permit Garage",
            MinimumRent = 25000m,
            MaximumRent = 40000m,
            NoSecurityDeposit = true
        });
        Assert.IsFalse(noSecurityDeposit.IsError, noSecurityDeposit.Error.FullDump);
        CollectionAssert.AreEquivalent(
            new[] { selected.Id, keyMoneyRequired.Id },
            noSecurityDeposit.ListingSearchResult.Select(item => item.Id).ToArray());

        var noSecurityOrKeyMoney = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria
        {
            Keyword = "Permit Garage",
            MinimumRent = 25000m,
            MaximumRent = 40000m,
            NoSecurityDeposit = true,
            NoKeyMoney = true
        });
        Assert.IsFalse(noSecurityOrKeyMoney.IsError, noSecurityOrKeyMoney.Error.FullDump);
        CollectionAssert.AreEquivalent(new[] { selected.Id }, noSecurityOrKeyMoney.ListingSearchResult.Select(item => item.Id).ToArray());
    }

    [TestMethod]
    public void DeleteListingAndProperty_CascadesParkingChildrenAndPreservesOtherProperty()
    {
        using var db = new TestDatabase();
        var lessor = NewPerson("cascade-lessor", "Cascade Lessor");
        var broker = NewPerson("cascade-broker", "Cascade Broker");
        Assert.IsFalse(db.Access.UpsertRentLessor(lessor).IsError);
        Assert.IsFalse(db.Access.UpsertBroker(broker).IsError);

        var target = NewProperty("parking-delete-target", "Delete Target");
        target.Pictures.Add(new PropertyPicture("cascade-property-picture", "target.jpg", EntityStatus.New));
        target.Pdfs.Add(new PropertyPdf("cascade-property-pdf", "target.pdf", "target.png", EntityStatus.New));
        target.Lessors.Add(lessor);
        target.Brokers.Add(broker);
        Assert.IsFalse(db.Access.UpsertRentParking(target).IsError);
        var targetListing = NewListing(target, "parking-delete-listing", "Target stall");
        targetListing.Pictures.Add(new ListingPicture("cascade-listing-picture", "stall.jpg", EntityStatus.New));
        targetListing.Pdfs.Add(new ListingPdf("cascade-listing-pdf", "stall.pdf", "stall.png", EntityStatus.New));
        targetListing.Lessors.Add(lessor);
        targetListing.Brokers.Add(broker);
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, targetListing).IsError);
        var siblingListing = NewListing(target, "parking-sibling-listing", "Sibling stall");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(target.Id, siblingListing).IsError);

        var other = NewProperty("parking-delete-other", "Unrelated property");
        Assert.IsFalse(db.Access.UpsertRentParking(other).IsError);
        var otherListing = NewListing(other, "parking-unrelated-listing", "Unrelated stall");
        Assert.IsFalse(db.Access.UpsertRentParkingListing(other.Id, otherListing).IsError);

        var listingDelete = db.Access.DeleteRentParkingListing(targetListing.Id);
        Assert.IsFalse(listingDelete.IsError, listingDelete.Error.FullDump);
        Assert.AreEqual(1, listingDelete.AffectedCount);
        Assert.IsNull(db.Access.SelectRentParkingListingById(target.Id, targetListing.Id).Listing);
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listing_pictures WHERE listing_id = @id", targetListing.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listing_pdfs WHERE listing_id = @id", targetListing.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_lessors_parking_listings WHERE listing_id = @id", targetListing.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM brokers_parking_listings WHERE listing_id = @id", targetListing.Id));
        Assert.AreEqual(1L, db.Count("SELECT COUNT(*) FROM rent_parking_pictures WHERE property_id = @id", target.Id));
        Assert.AreEqual(1L, db.Count("SELECT COUNT(*) FROM rent_parking_pdfs WHERE property_id = @id", target.Id));
        Assert.IsNotNull(db.Access.SelectRentParkingListingById(target.Id, siblingListing.Id).Listing);

        var propertyDelete = db.Access.DeleteRentParking(target.Id);
        Assert.IsFalse(propertyDelete.IsError, propertyDelete.Error.FullDump);
        Assert.AreEqual(1, propertyDelete.AffectedCount);
        Assert.IsNull(db.Access.SelectRentParkingById(target.Id).Property);
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM properties WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listings WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_pictures WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_pdfs WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listing_pictures WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listing_pdfs WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_lessors_properties WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM brokers_properties WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_lessors_parking_listings WHERE property_id = @id", target.Id));
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM brokers_parking_listings WHERE property_id = @id", target.Id));
        Assert.IsNotNull(db.Access.SelectRentParkingById(other.Id).Property);
        Assert.IsNotNull(db.Access.SelectRentParkingListingById(other.Id, otherListing.Id).Listing);
    }

    [TestMethod]
    public void ConflictingAttachmentId_RollsBackListingChanges()
    {
        using var db = new TestDatabase();
        var property = NewProperty("parking-property", "Rollback Garage");
        Assert.IsFalse(db.Access.UpsertRentParking(property).IsError);
        var original = NewListing(property, "parking-original", "Original stall");
        original.SetChinryou(27000m);
        original.Pictures.Add(new ListingPicture("shared-parking-picture", "original.jpg", EntityStatus.New));
        Assert.IsFalse(db.Access.UpsertRentParkingListing(property.Id, original).IsError);

        var conflicting = NewListing(property, "parking-conflicting", "Should not persist");
        conflicting.SetChinryou(99000m);
        conflicting.Pictures.Add(new ListingPicture("shared-parking-picture", "conflict.jpg", EntityStatus.New));
        var result = db.Access.UpsertRentParkingListing(property.Id, conflicting);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(EntityStatus.New, conflicting.Status);
        Assert.IsNull(db.Access.SelectRentParkingListingById(property.Id, conflicting.Id).Listing);
        Assert.AreEqual(0L, db.Count("SELECT COUNT(*) FROM rent_parking_listings WHERE listing_id = @id", conflicting.Id));
        var unchanged = db.Access.SelectRentParkingListingById(property.Id, original.Id);
        Assert.IsFalse(unchanged.IsError);
        Assert.IsNotNull(unchanged.Listing);
        Assert.AreEqual("Original stall", unchanged.Listing.Name);
        Assert.AreEqual(27000m, unchanged.Listing.Chinryou);
        Assert.AreEqual("original.jpg", unchanged.Listing.Pictures.Single().ImageFilename);
    }

    [TestMethod]
    public void ParkingPersistenceAndSearch_AreIsolatedFromResidential()
    {
        using var db = new TestDatabase();
        var residential = new ResidentialProperty("residential-property", EntityStatus.New);
        residential.SetName("Shared Search Token Residential");
        Assert.IsFalse(db.Access.UpsertRentResidential(residential).IsError);
        var residentialListing = new ResidentialListing(
            "residential-listing",
            EntityStatus.New,
            residential.Id,
            EntityStatus.Saved,
            false,
            residential.Name,
            string.Empty);
        residentialListing.SetName("Residential unit");
        residentialListing.SetChinryou(30000m);
        Assert.IsFalse(db.Access.UpsertRentResidentialListing(residential.Id, residentialListing).IsError);

        var parking = NewProperty("parking-property", "Shared Search Token Parking");
        Assert.IsFalse(db.Access.UpsertRentParking(parking).IsError);
        var parkingListing = NewListing(parking, "parking-listing", "Parking unit");
        parkingListing.SetChinryou(30000m);
        Assert.IsFalse(db.Access.UpsertRentParkingListing(parking.Id, parkingListing).IsError);

        var parkingResults = db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria { Keyword = "Shared Search Token" });
        Assert.IsFalse(parkingResults.IsError, parkingResults.Error.FullDump);
        CollectionAssert.AreEquivalent(new[] { parkingListing.Id }, parkingResults.ListingSearchResult.Select(item => item.Id).ToArray());
        var residentialResults = db.Access.SelectRentResidentialListings(new RentResidentialListingSearchCriteria { Keyword = "Shared Search Token" });
        Assert.IsFalse(residentialResults.IsError, residentialResults.Error.FullDump);
        CollectionAssert.AreEquivalent(new[] { residentialListing.Id }, residentialResults.ListingSearchResult.Select(item => item.Id).ToArray());

        var delete = db.Access.DeleteRentParking(parking.Id);
        Assert.IsFalse(delete.IsError, delete.Error.FullDump);
        Assert.IsNotNull(db.Access.SelectRentResidentialById(residential.Id).Property);
        Assert.IsNotNull(db.Access.SelectRentResidentialListingById(residential.Id, residentialListing.Id).Listing);
        Assert.AreEqual(0, db.Access.SelectRentParkingListings(new RentParkingListingSearchCriteria { Keyword = "Shared Search Token" }).ListingSearchResult.Count);
    }

    private static ParkingProperty NewProperty(string id, string name)
    {
        var property = new ParkingProperty(id, EntityStatus.New);
        property.SetName(name);
        return property;
    }

    private static ParkingListing NewListing(ParkingProperty property, string id, string name)
    {
        var listing = new ParkingListing(id, EntityStatus.New, property.Id, EntityStatus.Saved, property.IsUnitLevelOwnership, property.Name, property.FudousanId);
        listing.SetName(name);
        return listing;
    }

    private static PersonNatural NewPerson(string id, string name) => new(id, EntityStatus.New) { NameLast = name };

    private sealed class TestDatabase : IDisposable
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        public DataAccessService Access { get; } = new();

        public TestDatabase()
        {
            Assert.IsFalse(Access.InitializeDatabase(_path).IsError, "A new SQLite schema should initialize successfully.");
        }

        public long Count(string sql, string id)
        {
            using var connection = new SqliteConnection($"Data Source={_path}");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@id", id);
            return (long)command.ExecuteScalar()!;
        }

        public void Dispose()
        {
            Access.Dispose();
            SqliteConnection.ClearAllPools();
            File.Delete(_path);
        }
    }
}


