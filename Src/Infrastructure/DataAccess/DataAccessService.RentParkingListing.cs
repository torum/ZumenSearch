using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.ValueObjects;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService : IRentParkingListingRepository
{
    #region == Rent Parking Listing ==

    ResultWrapper IRentParkingListingRepository.Upsert(string propertyId, ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing) => UpsertRentParkingListing(propertyId, listing);

    ZumenSearch.Application.Results.ListingSearchResultWrapper IRentParkingListingRepository.Search(ZumenSearch.Application.SearchResults.RentParkingListingSearchCriteria criteria) => SelectRentParkingListings(criteria);

    ResultWrapper IRentParkingListingRepository.Delete(string listingId) => DeleteRentParkingListing(listingId);

    RentParkingListingResultWrapper IRentParkingListingRepository.SelectById(string propertyId, string listingId, bool duplicate) => SelectRentParkingListingById(propertyId, listingId, duplicate);

    private static int DoUpsertRentParkingListing(SqliteCommand cmd, string propertyId, ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing)
    {
        if (string.IsNullOrWhiteSpace(propertyId) || string.IsNullOrWhiteSpace(listing.Id) || !string.Equals(listing.PropertyId, propertyId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Parking listing property ID does not match the supplied property ID.");
        }

        cmd.CommandText = """
            INSERT INTO rent_parking_listings (
                listing_id, property_id, is_property_unit_ownership, name, fudousan_id_additional_code,
                remarks, chinryou, security_deposit, security_deposit_unit, key_money, key_money_unit)
            VALUES (
                @listing_id, @property_id, @is_property_unit_ownership, @name, @fudousan_id_additional_code,
                @remarks, @chinryou, @security_deposit, @security_deposit_unit, @key_money, @key_money_unit)
            ON CONFLICT(listing_id) DO UPDATE SET
                is_property_unit_ownership = @is_property_unit_ownership,
                name = @name,
                fudousan_id_additional_code = @fudousan_id_additional_code,
                remarks = @remarks,
                chinryou = @chinryou,
                security_deposit = @security_deposit,
                security_deposit_unit = @security_deposit_unit,
                key_money = @key_money,
                key_money_unit = @key_money_unit,
                updated_at = @updated_at
            WHERE property_id = excluded.property_id;
            """;

        // Clear parameters before setting new ones because this method can be called multiple times in a loop.
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@listing_id", listing.Id);
        cmd.Parameters.AddWithValue("@property_id", propertyId);
        cmd.Parameters.AddWithValue("@is_property_unit_ownership", listing.IsPropertyUnitLevelOwnership ? 1 : 0);
        cmd.Parameters.AddWithValue("@name", listing.Name);
        cmd.Parameters.AddWithValue("@fudousan_id_additional_code", listing.FudousanIdAdditionalCode ?? string.Empty);
        cmd.Parameters.AddWithValue("@remarks", listing.Remarks ?? string.Empty);
        cmd.Parameters.AddWithValue("@chinryou", ListingNumericValue.Scale(listing.Chinryou, ListingNumericValue.MaximumYen, 0, "賃料"));
        cmd.Parameters.AddWithValue("@security_deposit", listing.SecurityDeposit);
        cmd.Parameters.AddWithValue("@security_deposit_unit", listing.SecurityDepositUnit.ToString());
        cmd.Parameters.AddWithValue("@key_money", listing.KeyMoney);
        cmd.Parameters.AddWithValue("@key_money_unit", listing.KeyMoneyUnit.ToString());
        cmd.Parameters.AddWithValue("@updated_at", DateTimeOffset.UtcNow.ToString("s"));

        var result = cmd.ExecuteNonQuery();
        if (result != 1)
        {
            throw new InvalidOperationException("Parking listing ID is already associated with a different property.");
        }

        cmd.Parameters.Clear();

        // 部屋写真 rent_parking_listing_pictures table - Insert or Update
        if (listing.Pictures.Count > 0)
        {
            foreach (var pic in listing.Pictures)
            {
                // Upsert
                var sqlUpsertRoom = "INSERT INTO rent_parking_listing_pictures (picture_id, listing_id, property_id, filename, type, description, is_main) VALUES (@picture_id, @listing_id, @property_id, @filename, @type, @description, @is_main) ";
                sqlUpsertRoom += "ON CONFLICT(picture_id) ";
                sqlUpsertRoom += "DO UPDATE SET filename = @filename, type = @type, description = @description, is_main = @is_main WHERE listing_id = @listing_id AND property_id = @property_id";
                var exec = true;

                cmd.CommandText = sqlUpsertRoom;

                if (exec)
                {
                    // ループなので、前のパラメーターをクリアする。
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("@picture_id", pic.Id);
                    cmd.Parameters.AddWithValue("@listing_id", listing.Id);
                    cmd.Parameters.AddWithValue("@property_id", propertyId);
                    cmd.Parameters.AddWithValue("@filename", pic.ImageFilename);
                    cmd.Parameters.AddWithValue("@type", pic.PictureType.ToString());
                    cmd.Parameters.AddWithValue("@description", pic.Description);

                    cmd.Parameters.AddWithValue("@is_main", pic.IsMain ? 1 : 0); // bool to int

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Parking listing picture ID belongs to another listing.");
                }

            }
        }

        // 部屋写真の削除リストを処理
        if (listing.PicturesToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PicturesToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_parking_listing_pictures WHERE picture_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
        }

        // 部屋図面 rent_parking_listing_pdfs table - Insert or Update
        if (listing.Pdfs.Count > 0)
        {
            foreach (var pdf in listing.Pdfs)
            {
                // Upsert
                var sqlUpsertRoom = "INSERT INTO rent_parking_listing_pdfs (pdf_id, listing_id, property_id, filename, thumbnail_filename, type, description, is_main) VALUES (@pdf_id, @listing_id, @property_id, @filename, @thumbnail_filename, @type, @description, @is_main) ";
                sqlUpsertRoom += "ON CONFLICT(pdf_id) ";
                sqlUpsertRoom += "DO UPDATE SET filename = @filename, thumbnail_filename = @thumbnail_filename, type = @type, description = @description, is_main = @is_main WHERE listing_id = @listing_id AND property_id = @property_id";
                var exec = true;

                cmd.CommandText = sqlUpsertRoom;

                if (exec)
                {
                    // ループなので、前のパラメーターをクリアする。
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("@pdf_id", pdf.Id);
                    cmd.Parameters.AddWithValue("@listing_id", listing.Id);
                    cmd.Parameters.AddWithValue("@property_id", propertyId);
                    cmd.Parameters.AddWithValue("@filename", pdf.PdfFilename);
                    cmd.Parameters.AddWithValue("@thumbnail_filename", pdf.ThumbnailFilename);
                    cmd.Parameters.AddWithValue("@type", pdf.PdfType.ToString());
                    cmd.Parameters.AddWithValue("@description", pdf.Description);
                    var paramIsMain = new SqliteParameter("@is_main", System.Data.DbType.Int32);
                    if (pdf.IsMain)
                    {
                        paramIsMain.Value = 1;
                    }
                    else
                    {
                        paramIsMain.Value = 0;
                    }
                    cmd.Parameters.Add(paramIsMain);

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Parking listing PDF ID belongs to another listing.");
                }

            }
        }

        // 部屋図面の削除リストを処理
        if (listing.PdfsToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PdfsToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_parking_listing_pdfs WHERE pdf_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
        }

        // 部屋貸主 rent_lessors_parking_listings - Insert or Update
        if (listing.Lessors.Count > 0)
        {
            foreach (var psn in listing.Lessors)
            {
                var sqlUpsert = "INSERT INTO rent_lessors_parking_listings (lessor_id, property_id, property_context_type, listing_id) VALUES (@lessor_id, @property_id, @property_context_type, @listing_id) ";
                sqlUpsert += "ON CONFLICT(lessor_id, property_id, listing_id) DO NOTHING";
                cmd.CommandText = sqlUpsert;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@lessor_id", psn.Id);
                cmd.Parameters.AddWithValue("@property_id", propertyId);
                cmd.Parameters.AddWithValue("@property_context_type", PropertyContextType.RentParking.ToString());
                cmd.Parameters.AddWithValue("@listing_id", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 部屋貸主の削除リストを処理
        if (listing.LessorsToBeDeleted.Count > 0)
        {
            foreach (var psn in listing.LessorsToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_lessors_parking_listings WHERE lessor_id = @id AND property_id = @propertyId AND listing_id = @listingId";
                cmd.Parameters.AddWithValue("@id", psn.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 部屋宅建業者 brokers_parking_listings - Insert or Update
        if (listing.Brokers.Count > 0)
        {
            foreach (var broker in listing.Brokers)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = """
                    INSERT INTO brokers_parking_listings
                        (broker_id, property_id, property_context_type, listing_id)
                    VALUES
                        (@brokerId, @propertyId, @propertyContextType, @listingId)
                    ON CONFLICT (broker_id, property_id, listing_id) DO NOTHING;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@propertyContextType", PropertyContextType.RentParking.ToString());
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 部屋宅建業者の削除リストを処理
        if (listing.BrokersToBeDeleted.Count > 0)
        {
            foreach (var broker in listing.BrokersToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = """
                    DELETE FROM brokers_parking_listings
                    WHERE broker_id = @brokerId AND property_id = @propertyId AND listing_id = @listingId;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        cmd.Parameters.Clear();

        return result;
    }

    private static void MarkRentParkingListingSaved(ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing)
    {
        listing.SetIsModified(false);
        listing.SetStatus(EntityStatus.Saved);
        listing.SetPropertyStatus(EntityStatus.Saved);
        foreach (var picture in listing.Pictures)
        {
            picture.SetStatus(EntityStatus.Saved);
            picture.SetIsModified(false);
        }
        foreach (var pdf in listing.Pdfs)
        {
            pdf.SetStatus(EntityStatus.Saved);
            pdf.SetIsModified(false);
        }
    }

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentParkingListing(string propertyId, ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrWhiteSpace(propertyId) || string.IsNullOrWhiteSpace(listing.Id) || !string.Equals(listing.PropertyId, propertyId, StringComparison.Ordinal))
        {
            res.IsError = true;
            return res;
        }

        _readerWriterLock.EnterWriteLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.Transaction = connection.BeginTransaction();
            try
            {
                cmd.CommandType = CommandType.Text;

                // Update updated_at in the properties table.
                cmd.CommandText = "UPDATE properties SET updated_at = @updatedAt WHERE property_id = @propertyId;";
                cmd.Parameters.Add("@updatedAt", SqliteType.Text).Value = DateTimeOffset.UtcNow.ToString("s", CultureInfo.InvariantCulture);
                cmd.Parameters.Add("@propertyId", SqliteType.Text).Value = propertyId;

                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();
                res.AffectedCount = DoUpsertRentParkingListing(cmd, propertyId, listing);

                // Commit
                cmd.Transaction.Commit();

                // Mark the listing and its related entities as saved after a successful commit.
                MarkRentParkingListingSaved(listing);

                // Clear deletion queues only after the commit succeeds.
                listing.LessorsToBeDeleted.Clear();
                listing.BrokersToBeDeleted.Clear();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentParkingListing));

                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open", "Failed to Connect to a SQLite database file", nameof(UpsertRentParkingListing));
            return res;
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        //Debug.WriteLine(string.Format("{0} Entries Inserted to DB", res.AffectedCount.ToString()));

        return res;
    }

    public ZumenSearch.Application.Results.ListingSearchResultWrapper SelectRentParkingListings(RentParkingListingSearchCriteria criteria)
    {
        var res = new ListingSearchResultWrapper();

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            var conditions = new List<string>();

            // Text search
            AddTextFilter(criteria.PropertyName, "p.name LIKE @propertyName ESCAPE '\\'", "propertyName");
            AddTextFilter(criteria.Address, "p.location_full LIKE @address ESCAPE '\\'", "address");
            AddTextFilter(
                criteria.LessorName,
                "((r.is_unit_ownership = 0 AND EXISTS (SELECT 1 FROM rent_lessors_properties AS relation INNER JOIN rent_lessors AS lessor ON lessor.lessor_id = relation.lessor_id WHERE relation.property_id = p.property_id AND lessor.name LIKE @lessorName ESCAPE '\\')) " +
                "OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_parking_listings AS relation INNER JOIN rent_lessors AS lessor ON lessor.lessor_id = relation.lessor_id WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND lessor.name LIKE @lessorName ESCAPE '\\')))",
                "lessorName");
            AddTextFilter(criteria.FudousanId, "p.fudousan_id LIKE @fudousanId ESCAPE '\\'", "fudousanId");

            if (!string.IsNullOrWhiteSpace(criteria.Keyword) && criteria.Keyword.Trim() != "*")
            {
                cmd.Parameters.AddWithValue("@keywordContextType", PropertyContextType.RentParking.ToString());
                AddTextFilter(criteria.Keyword, "(p.name LIKE @keyword ESCAPE '\\' OR l.name LIKE @keyword ESCAPE '\\' OR p.location_full LIKE @keyword ESCAPE '\\' OR p.fudousan_id LIKE @keyword ESCAPE '\\' OR " +
                    "p.train1_station_name LIKE @keyword ESCAPE '\\' OR p.train2_station_name LIKE @keyword ESCAPE '\\' OR p.train3_station_name LIKE @keyword ESCAPE '\\' OR p.train4_station_name LIKE @keyword ESCAPE '\\' OR " +
                    "EXISTS (SELECT 1 FROM rent_lessors AS lessor WHERE lessor.name LIKE @keyword ESCAPE '\\' AND ((r.is_unit_ownership = 0 AND EXISTS (SELECT 1 FROM rent_lessors_properties AS relation WHERE relation.property_id = p.property_id AND relation.property_context_type = @keywordContextType AND relation.lessor_id = lessor.lessor_id)) OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_parking_listings AS relation WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND relation.property_context_type = @keywordContextType AND relation.lessor_id = lessor.lessor_id)))))", "keyword");
            }

            // Rent and other numeric limits
            AddExactNumberFilter(criteria.MinimumRent, "l.chinryou", "minimumRent", ">=", ListingNumericValue.MaximumYen, 0, "賃料下限");
            AddExactNumberFilter(criteria.MaximumRent, "l.chinryou", "maximumRent", "<=", ListingNumericValue.MaximumYen, 0, "賃料上限");

            if (criteria.NoSecurityDeposit)
            {
                conditions.Add("CAST(REPLACE(l.security_deposit, ',', '') AS REAL) = 0");
            }

            if (criteria.NoKeyMoney)
            {
                conditions.Add("CAST(REPLACE(l.key_money, ',', '') AS REAL) = 0");
            }

            // Station, line, and walking distance must match the same route.
            var hasStationFilter = !string.IsNullOrWhiteSpace(criteria.Station);
            var hasLineFilter = !string.IsNullOrWhiteSpace(criteria.Line);
            var hasWalkFilter = double.IsFinite(criteria.MaximumStationWalkMinutes);

            if (hasStationFilter || hasLineFilter || hasWalkFilter)
            {
                if (hasStationFilter)
                {
                    cmd.Parameters.AddWithValue("@station", "%" + EscapeLikeValue(criteria.Station) + "%");
                }

                if (hasLineFilter)
                {
                    cmd.Parameters.AddWithValue("@line", "%" + EscapeLikeValue(criteria.Line) + "%");
                }

                if (hasWalkFilter)
                {
                    cmd.Parameters.AddWithValue("@maximumWalk", criteria.MaximumStationWalkMinutes);
                }

                var matchingRoutes = new List<string>();

                for (var routeNumber = 1; routeNumber <= 4; routeNumber++)
                {
                    var routeConditions = new List<string>();

                    if (hasStationFilter)
                    {
                        routeConditions.Add($"p.train{routeNumber}_station_name LIKE @station ESCAPE '\\'");
                    }

                    if (hasLineFilter)
                    {
                        routeConditions.Add($"p.train{routeNumber}_line_name LIKE @line ESCAPE '\\'");
                    }

                    if (hasWalkFilter)
                    {
                        routeConditions.Add($"p.train{routeNumber}_ekitoho > 0 AND p.train{routeNumber}_ekitoho <= @maximumWalk");
                    }

                    matchingRoutes.Add("(" + string.Join(" AND ", routeConditions) + ")");
                }

                conditions.Add("(" + string.Join(" OR ", matchingRoutes) + ")");
            }

            // Build and execute the search query
            var whereClause = conditions.Count == 0
                ? string.Empty
                : " WHERE " + string.Join(" AND ", conditions);

            cmd.CommandText =
                "SELECT p.name AS propertyName, l.name AS listingName, " +
                "l.listing_id AS listingId, l.property_id AS propertyId, p.fudousan_id " +
                "FROM rent_parking_listings AS l " +
                "LEFT JOIN properties AS p USING (property_id) " +
                "LEFT JOIN rent_parkings AS r USING (property_id)" +
                whereClause +
                " ORDER BY p.name, l.name";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var propertyId = Convert.ToString(reader["propertyId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(propertyId))
                {
                    Debug.WriteLine("DataAccess::SelectRentParkingListings: propertyId is null or empty for a rent parking.");
                    continue;
                }

                var listingId = Convert.ToString(reader["listingId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(listingId))
                {
                    Debug.WriteLine("DataAccess::SelectRentParkingListings: listingId is null or empty for a rent parking listing.");
                    continue;
                }

                var resultItem = new ZumenSearch.Application.SearchResults.ListingSearchResultItem(
                    listingId,
                    propertyId,
                    PropertyContextType.RentParking,
                    Convert.ToString(reader["fudousan_id"], CultureInfo.InvariantCulture) ?? string.Empty);

                resultItem.SetName(Convert.ToString(reader["listingName"], CultureInfo.InvariantCulture) ?? string.Empty);

                var propertyName = Convert.ToString(reader["propertyName"], CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(propertyName))
                {
                    resultItem.PropertyName = propertyName;
                }

                resultItem.SetIsModified(false);
                res.ListingSearchResult.Add(resultItem);
            }

            // Local filter builders keep parameter handling consistent without splitting the method.
            void AddTextFilter(string value, string condition, string parameterName)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                conditions.Add(condition);
                cmd.Parameters.AddWithValue("@" + parameterName, "%" + EscapeLikeValue(value) + "%");
            }

            void AddExactNumberFilter(decimal? value, string expression, string parameterName, string comparison, decimal maximum, int decimals, string label)
            {
                if (value is { } number)
                {
                    conditions.Add($"{expression} {comparison} @{parameterName}");
                    cmd.Parameters.AddWithValue("@" + parameterName, ListingNumericValue.Scale(number, maximum, decimals, label));
                }
            }
        }
        catch (ArgumentException ex)
        {
            SetSearchInputError(res, ex, nameof(SelectRentParkingListings));
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentParkingListings));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public RentParkingListingResultWrapper SelectRentParkingListingById(string propertyId, string listingId, bool duplicate = false)
    {
        var res = new RentParkingListingResultWrapper();

        if (string.IsNullOrEmpty(listingId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentParkingListingById: listingId is null or empty.");
            // TODO:
            return res;
        }

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentParkingListingById: propertyId is null or empty.");
            // TODO:
            return res;
        }

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            var propertyName = string.Empty;
            var isFound = false;
            var isUnitOwnership = false;
            var fudousanId = string.Empty;

            cmd.CommandText = "SELECT p.name, p.fudousan_id, r.is_unit_ownership FROM properties AS p INNER JOIN rent_parkings AS r ON r.property_id = p.property_id WHERE p.property_id = @propertyId";
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    propertyName = reader.GetString(reader.GetOrdinal("name"));
                    isUnitOwnership = Convert.ToInt32(reader["is_unit_ownership"], CultureInfo.InvariantCulture) != 0;
                    fudousanId = reader.GetString(reader.GetOrdinal("fudousan_id"));
                    isFound = true;
                }
            }

            if (isFound)
            {
                cmd.CommandText = "SELECT * FROM rent_parking_listings WHERE listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        res.PropertyName = propertyName;
                        res.Listing = GetRentParkingListing(reader, propertyId, propertyName, isUnitOwnership, fudousanId, duplicate);
                    }
                }

                if (res.Listing is not null)
                {
                    SetRentParkingListingChildValues(cmd, res.Listing, listingId, duplicate);
                }
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentParkingListingById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    private static ZumenSearch.Domain.Entities.Rent.Parkings.Listing? GetRentParkingListing(SqliteDataReader reader, string propertyId, string propertyName, bool isUnitOwnership, string fudousanId, bool duplicate)
    {
        var listingId = reader.GetString(reader.GetOrdinal("listing_id")) ?? string.Empty;
        if (string.IsNullOrEmpty(listingId))
        {
            Debug.WriteLine("DataAccess::GetRentParkingListing: listing_id is null or empty.");
            return null;
        }

        var pId = reader.GetString(reader.GetOrdinal("property_id")) ?? string.Empty;
        if (!propertyId.Equals(pId, StringComparison.Ordinal))
        {
            Debug.WriteLine("DataAccess::GetRentParkingListing: property_id is not Equals to given param.");
            return null;
        }

        // If duplicate is true, generate a new listing ID; otherwise, use the existing one.
        string id = duplicate ? Guid.CreateVersion7().ToString("N") : listingId;
        // Set the status based on whether it's a duplicate or not.
        EntityStatus status = duplicate ? EntityStatus.New : EntityStatus.Saved;

        // Create listing.
        var listing = new ZumenSearch.Domain.Entities.Rent.Parkings.Listing(id, status, propertyId, EntityStatus.Saved, isUnitOwnership, propertyName, fudousanId);

        // try?
        listing.SetName(reader.GetString(reader.GetOrdinal("name")) ?? string.Empty);
        listing.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousan_id_additional_code"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetRemarks(Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetChinryouFromString(Convert.ToString(reader["chinryou"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetSecurityDeposit(Convert.ToString(reader["security_deposit"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetSecurityDepositUnitTypeLabelFromString(Convert.ToString(reader["security_deposit_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetKeyMoney(Convert.ToString(reader["key_money"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetKeyMoneyUnitTypeLabelFromString(Convert.ToString(reader["key_money_unit"], CultureInfo.InvariantCulture) ?? string.Empty);

        // If duplicate is true, mark the listing as modified to indicate that it has unsaved changes.
        listing.SetIsModified(duplicate);

        return listing;
    }

    private static void SetRentParkingListingChildValues(SqliteCommand cmd, ZumenSearch.Domain.Entities.Rent.Parkings.Listing listing, string listingId, bool duplicate)
    {
        // Use listingId, not listing.Id, because listing.Id may be a new ID if duplicate is true.

        // 部屋写真
        cmd.CommandText = "SELECT * FROM rent_parking_listing_pictures WHERE listing_id = @listingId";
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@listingId", listingId);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var picid = Convert.ToString(reader["picture_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                
                // If duplicate is true, generate a new picture ID; otherwise, use the existing one.
                picid = duplicate ? Guid.CreateVersion7().ToString("N") : picid;

                var picpath = Convert.ToString(reader["filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!string.IsNullOrEmpty(picid) && !string.IsNullOrEmpty(picpath))
                {
                    var rlpic = new ZumenSearch.Domain.Entities.Rent.Parkings.ListingPicture(picid, picpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Parkings.ListingPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                    {
                        Debug.WriteLine($"Invalid parking listing picture type: {strType}. Defaulting to Unspecified.");
                        pictureType = ZumenSearch.Domain.Enums.Rent.Parkings.ListingPictureType.Unspecified;
                    }
                    rlpic.PictureType = pictureType;
                    rlpic.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpic.SetIsModified(false);

                    listing.Pictures.Add(rlpic);
                }
                else
                {
                    Debug.WriteLine("Parking listing picture has an empty ID or filename.");
                }
            }
        }

        // 部屋PDF
        cmd.CommandText = "SELECT * FROM rent_parking_listing_pdfs WHERE listing_id = @listingId";
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@listingId", listingId);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var pdfid = Convert.ToString(reader["pdf_id"], CultureInfo.InvariantCulture) ?? string.Empty;

                // If duplicate is true, generate a new picture ID; otherwise, use the existing one.
                pdfid = duplicate ? Guid.CreateVersion7().ToString("N") : pdfid;

                var pdfpath = Convert.ToString(reader["filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                var thumbpath = Convert.ToString(reader["thumbnail_filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(pdfid) && !string.IsNullOrWhiteSpace(pdfpath) && !string.IsNullOrWhiteSpace(thumbpath))
                {
                    var rlpdf = new ZumenSearch.Domain.Entities.Rent.Parkings.ListingPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Parkings.ListingPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                    {
                        Debug.WriteLine($"Invalid parking listing PDF type: {strType}. Defaulting to Unspecified.");
                        pdfType = ZumenSearch.Domain.Enums.Rent.Parkings.ListingPdfType.Unspecified;
                    }
                    rlpdf.PdfType = pdfType;
                    rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpdf.SetIsModified(false);

                    listing.Pdfs.Add(rlpdf);
                }
                else
                {
                    //throw new InvalidDataException("Parking listing PDF has an empty ID, filename or thumbnail filename.");
                    Debug.WriteLine("Parking listing PDF has an empty ID, filename or thumbnail filename.");
                }
            }
        }

        // 部屋貸主
        var lessorIds = new List<string>();
        cmd.CommandText = "SELECT * FROM rent_lessors_parking_listings WHERE property_id = @propertyId AND listing_id = @listingId";
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@propertyId", listing.PropertyId);
        cmd.Parameters.AddWithValue("@listingId", listingId);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var lessorId = Convert.ToString(reader["lessor_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!string.IsNullOrEmpty(lessorId))
                {
                    lessorIds.Add(lessorId);
                }
                else
                {
                    Debug.WriteLine("lessor_id is null/empty.");
                }
            }
        }
        if (lessorIds.Count > 0)
        {
            foreach (var lessId in lessorIds)
            {
                cmd.CommandText = "SELECT lessor_id, name, person_kind, name_last, name_first, name_company, name_company_type, name_company_type_position, phone_number, mobile_phone_number, contact_name, location_postal_code, location_full, location_machiaza_id, location_prefecture, location_county, location_city, location_ward, location_oaza, location_choume, location_edaban, remarks FROM rent_lessors WHERE lessor_id = @lessorId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@lessorId", lessId);
#pragma warning disable IDE0063 // Use simple 'using' statement
                using (var reader2 = cmd.ExecuteReader())
                {
                    while (reader2.Read())
                    {
                        var lessor = GetPerson(reader2, lessId);
                        if (lessor is not null) listing.Lessors.Add(lessor);
                    }
                }
#pragma warning restore IDE0063 // Use simple 'using' statement
            }
        }

        // 宅建業者（部屋）
        cmd.CommandText = """
            SELECT b.broker_id, b.name, b.person_kind, b.name_last, b.name_first, b.name_company, b.name_company_type, b.name_company_type_position, b.phone_number, b.mobile_phone_number, b.contact_name, b.location_postal_code, b.location_full, b.location_machiaza_id, b.location_prefecture, b.location_county, b.location_city, b.location_ward, b.location_oaza, b.location_choume, b.location_edaban, b.remarks
            FROM brokers_parking_listings AS association
            INNER JOIN brokers AS b ON b.broker_id = association.broker_id
            WHERE association.property_id = @propertyId AND association.listing_id = @listingId;
            """;
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@propertyId", listing.PropertyId);
        cmd.Parameters.AddWithValue("@listingId", listingId);

        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var brokerId = Convert.ToString(reader["broker_id"], CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(brokerId))
                {
                    continue;
                }

                var broker = GetPerson(reader, brokerId);
                if (broker is not null)
                {
                    listing.Brokers.Add(broker);
                }
            }
        }

        cmd.Parameters.Clear();
    }

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentParkingListing(string listingId)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrEmpty(listingId))
        {
            res.IsError = true;
            // TODO:
            return res;
        }

        _readerWriterLock.EnterWriteLock();
        try
        {
            // System.Data.SQLite
            //using var connection = new SQLiteConnection(_connectionStringBuilder.ConnectionString);
            // Microsoft.Data.Sqlite
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.Transaction = connection.BeginTransaction();
            try
            {
                cmd.CommandText = "DELETE FROM rent_parking_listings WHERE listing_id = @listingId;";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database record. Transaction.Rollback()", nameof(DeleteRentParkingListing));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to a SQLite database file", nameof(DeleteRentParkingListing));
            return res;
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        //Debug.WriteLine(string.Format("{0} feed Deleted from DB", res.AffectedCount));

        return res;
    }

    #endregion

}
