using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService : IRentParkingPropertyRepository
{
    #region == Rent Parking ==

    ResultWrapper IRentParkingPropertyRepository.Upsert(ZumenSearch.Domain.Entities.Rent.Parkings.Property parkingProperty) => UpsertRentParking(parkingProperty);

    RentParkingPropertyResultWrapper IRentParkingPropertyRepository.SelectById(string propertyId, bool duplicate) => SelectRentParkingById(propertyId, duplicate);

    ResultWrapper IRentParkingPropertyRepository.Delete(string propertyId) => DeleteRentParking(propertyId);

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentParking(ZumenSearch.Domain.Entities.Rent.Parkings.Property property)
    {
        var res = new ResultWrapper();
        var savedPictures = new List<ZumenSearch.Domain.Entities.Rent.Parkings.PropertyPicture>();
        var savedPdfs = new List<ZumenSearch.Domain.Entities.Rent.Parkings.PropertyPdf>();

        if (string.IsNullOrEmpty(property.Id))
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
                cmd.CommandText = "SELECT 1 FROM properties WHERE property_id = @propertyId";
                cmd.Parameters.AddWithValue("@propertyId", property.Id);
                var propertyExists = cmd.ExecuteScalar() is not null;
                if ((property.Status == EntityStatus.New) == propertyExists)
                    throw new InvalidOperationException("The parking property was already created or no longer exists. Reload before saving.");
                cmd.Parameters.Clear();

                // Main property table
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Clear();

                var sqlUpsert = "INSERT INTO properties (property_id, name, property_context_type, thumbnail_filename, fudousan_id, fudousan_id_additional_code, location_prefecture_code, location_prefecture, location_machiaza_id, location_county, location_city, location_ward, location_oaza_cho, location_choume, location_edaban, location_postal_code, location_full, location_latitude, location_longitude, " +
                    "train1_line_code, train1_line_name, train1_station_code, train1_station_name, train1_ekitoho, buss1_stop_name, buss1_Jyousya, buss1_Toho, " +
                    "train2_line_code, train2_line_name, train2_station_code, train2_station_name, train2_ekitoho, buss2_stop_name, buss2_Jyousya, buss2_Toho, " +
                    "train3_line_code, train3_line_name, train3_station_code, train3_station_name, train3_ekitoho, buss3_stop_name, buss3_Jyousya, buss3_Toho, " +
                    "train4_line_code, train4_line_name, train4_station_code, train4_station_name, train4_ekitoho, buss4_stop_name, buss4_Jyousya, buss4_Toho, updated_at) ";

                sqlUpsert += "VALUES (@propertyId, @name, @propertyContextType, @thumbnailPath, @fudousanId, @fudousanIdAdditionalCode, @locPrefId, @locPrefecture, @locMachiazaId, @locCounty, @locCity, @locWard, @locOazaCho, @locChoume, @locEdaban, @locPostalCode, @locLocationFull, @locationLatitude, @locationLongitude, " +
                    "@train1_line_code, @train1_line_name, @train1_station_code, @train1_station_name, @train1_ekitoho, @buss1_stop_name, @buss1_Jyousya, @buss1_Toho, " +
                    "@train2_line_code, @train2_line_name, @train2_station_code, @train2_station_name, @train2_ekitoho, @buss2_stop_name, @buss2_Jyousya, @buss2_Toho, " +
                    "@train3_line_code, @train3_line_name, @train3_station_code, @train3_station_name, @train3_ekitoho, @buss3_stop_name, @buss3_Jyousya, @buss3_Toho, " +
                    "@train4_line_code, @train4_line_name, @train4_station_code, @train4_station_name, @train4_ekitoho, @buss4_stop_name, @buss4_Jyousya, @buss4_Toho, @updated_at) ";

                sqlUpsert += "ON CONFLICT (property_id) DO UPDATE SET " +
                    "name = @name, property_context_type = @propertyContextType, thumbnail_filename = @thumbnailPath, " +
                    "fudousan_id = @fudousanId, fudousan_id_additional_code = @fudousanIdAdditionalCode, " +
                    "location_prefecture_code = @locPrefId, location_prefecture = @locPrefecture, location_machiaza_id = @locMachiazaId, " +
                    "location_county = @locCounty, location_city = @locCity, location_ward = @locWard, location_oaza_cho = @locOazaCho, " +
                    "location_choume = @locChoume, location_edaban = @locEdaban, location_postal_code = @locPostalCode, location_full = @locLocationFull, " +
                    "location_latitude = @locationLatitude, location_longitude = @locationLongitude, " +
                    "train1_line_code = @train1_line_code, train1_line_name = @train1_line_name, train1_station_code = @train1_station_code, train1_station_name = @train1_station_name, train1_ekitoho = @train1_ekitoho, buss1_stop_name = @buss1_stop_name, buss1_Jyousya = @buss1_Jyousya, buss1_Toho = @buss1_Toho, " +
                    "train2_line_code = @train2_line_code, train2_line_name = @train2_line_name, train2_station_code = @train2_station_code, train2_station_name = @train2_station_name, train2_ekitoho = @train2_ekitoho, buss2_stop_name = @buss2_stop_name, buss2_Jyousya = @buss2_Jyousya, buss2_Toho = @buss2_Toho, " +
                    "train3_line_code = @train3_line_code, train3_line_name = @train3_line_name, train3_station_code = @train3_station_code, train3_station_name = @train3_station_name, train3_ekitoho = @train3_ekitoho, buss3_stop_name = @buss3_stop_name, buss3_Jyousya = @buss3_Jyousya, buss3_Toho = @buss3_Toho, " +
                    "train4_line_code = @train4_line_code, train4_line_name = @train4_line_name, train4_station_code = @train4_station_code, train4_station_name = @train4_station_name, train4_ekitoho = @train4_ekitoho, buss4_stop_name = @buss4_stop_name, buss4_Jyousya = @buss4_Jyousya, buss4_Toho = @buss4_Toho, " +
                    "updated_at = @updated_at";

                cmd.CommandText = sqlUpsert;

                cmd.Parameters.AddWithValue("@propertyId", property.Id);
                cmd.Parameters.AddWithValue("@name", property.Name);
                cmd.Parameters.AddWithValue("@propertyContextType", property.PropertyContextType.ToString());
                cmd.Parameters.AddWithValue("@thumbnailPath", property.ThumbnailFilename);

                cmd.Parameters.AddWithValue("@fudousanId", property.FudousanId);
                cmd.Parameters.AddWithValue("@fudousanIdAdditionalCode", property.FudousanIdAdditionalCode);

                // Address/Location
                cmd.Parameters.AddWithValue("@locPrefId", property.Address.Prefecture?.MunicipalityCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@locPrefecture", property.Address.Prefecture?.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@locMachiazaId", property.Address.MachiazaId ?? string.Empty);
                cmd.Parameters.AddWithValue("@locCounty", property.Address.CountyAndCity?.County ?? string.Empty);
                cmd.Parameters.AddWithValue("@locCity", property.Address.CountyAndCity?.City ?? string.Empty);
                cmd.Parameters.AddWithValue("@locWard", property.Address.WardAndOaza?.Ward ?? string.Empty);
                cmd.Parameters.AddWithValue("@locOazaCho", property.Address.WardAndOaza?.Oaza ?? string.Empty);
                cmd.Parameters.AddWithValue("@locChoume", property.Address.Choume?.Chou ?? string.Empty);
                cmd.Parameters.AddWithValue("@locEdaban", property.Address.Edaban ?? string.Empty);
                cmd.Parameters.AddWithValue("@locPostalCode", property.Address.PostalCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@locLocationFull", property.Address.AddressFull ?? string.Empty);
                cmd.Parameters.AddWithValue("@locationLatitude", property.Address.LocationLatitude);
                cmd.Parameters.AddWithValue("@locationLongitude", property.Address.LocationLongitude);
                // Train1
                cmd.Parameters.AddWithValue("@train1_line_code", property.Train1.RailLine.LineCode);
                cmd.Parameters.AddWithValue("@train1_line_name", property.Train1.RailLine.LineName);
                cmd.Parameters.AddWithValue("@train1_station_code", property.Train1.RailStation.StationCode);
                cmd.Parameters.AddWithValue("@train1_station_name", property.Train1.RailStation.StationName);
                cmd.Parameters.AddWithValue("@train1_ekitoho", property.Train1.EkiToho); //int
                // Buss1
                cmd.Parameters.AddWithValue("@buss1_stop_name", property.BusStop1);
                cmd.Parameters.AddWithValue("@buss1_Jyousya", property.BusJyousya1);
                cmd.Parameters.AddWithValue("@buss1_Toho", property.BusStopToho1);

                // Train2
                cmd.Parameters.AddWithValue("@train2_line_code", property.Train2.RailLine.LineCode);
                cmd.Parameters.AddWithValue("@train2_line_name", property.Train2.RailLine.LineName);
                cmd.Parameters.AddWithValue("@train2_station_code", property.Train2.RailStation.StationCode);
                cmd.Parameters.AddWithValue("@train2_station_name", property.Train2.RailStation.StationName);
                cmd.Parameters.AddWithValue("@train2_ekitoho", property.Train2.EkiToho); //int
                // Buss2
                cmd.Parameters.AddWithValue("@buss2_stop_name", property.BusStop2);
                cmd.Parameters.AddWithValue("@buss2_Jyousya", property.BusJyousya2);
                cmd.Parameters.AddWithValue("@buss2_Toho", property.BusStopToho2);

                // Train3
                cmd.Parameters.AddWithValue("@train3_line_code", property.Train3.RailLine.LineCode);
                cmd.Parameters.AddWithValue("@train3_line_name", property.Train3.RailLine.LineName);
                cmd.Parameters.AddWithValue("@train3_station_code", property.Train3.RailStation.StationCode);
                cmd.Parameters.AddWithValue("@train3_station_name", property.Train3.RailStation.StationName);
                cmd.Parameters.AddWithValue("@train3_ekitoho", property.Train3.EkiToho); //int
                // Buss3
                cmd.Parameters.AddWithValue("@buss3_stop_name", property.BusStop3);
                cmd.Parameters.AddWithValue("@buss3_Jyousya", property.BusJyousya3);
                cmd.Parameters.AddWithValue("@buss3_Toho", property.BusStopToho3);

                // Train4
                cmd.Parameters.AddWithValue("@train4_line_code", property.Train4.RailLine.LineCode);
                cmd.Parameters.AddWithValue("@train4_line_name", property.Train4.RailLine.LineName);
                cmd.Parameters.AddWithValue("@train4_station_code", property.Train4.RailStation.StationCode);
                cmd.Parameters.AddWithValue("@train4_station_name", property.Train4.RailStation.StationName);
                cmd.Parameters.AddWithValue("@train4_ekitoho", property.Train4.EkiToho); //int
                // Buss4
                cmd.Parameters.AddWithValue("@buss4_stop_name", property.BusStop4);
                cmd.Parameters.AddWithValue("@buss4_Jyousya", property.BusJyousya4);
                cmd.Parameters.AddWithValue("@buss4_Toho", property.BusStopToho4);

                cmd.Parameters.AddWithValue("@updated_at", DateTimeOffset.UtcNow.ToString("s"));
                res.AffectedCount = cmd.ExecuteNonQuery();

                // rent_parkings
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO rent_parkings (property_id, is_unit_ownership, remarks) VALUES (@propertyId, @isUnitOwnership, @remarks) " +
                    "ON CONFLICT(property_id) DO UPDATE SET is_unit_ownership = excluded.is_unit_ownership, remarks = excluded.remarks";
                cmd.Parameters.AddWithValue("@propertyId", property.Id);
                cmd.Parameters.AddWithValue("@isUnitOwnership", property.IsUnitLevelOwnership ? 1 : 0);
                cmd.Parameters.AddWithValue("@remarks", property.Remarks ?? string.Empty);
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                // 写真（建物）rent_parking_pictures
                if (property.Pictures.Count > 0)
                {
                    foreach (var pic in property.Pictures)
                    {
                        var sqlUpsertPicture = "INSERT INTO rent_parking_pictures (picture_id, property_id, filename, type, description, is_main) ";
                        sqlUpsertPicture += "VALUES (@pictureId, @propertyId, @filePath, @type, @description, @isMain) ";
                        sqlUpsertPicture += "ON CONFLICT (picture_id) ";
                        sqlUpsertPicture += "DO UPDATE SET filename = @filePath, type = @type, description = @description, is_main = @isMain";

                        cmd.CommandText = sqlUpsertPicture;

                        // ループなので、前のパラメーターをクリアする。
                        cmd.Parameters.Clear();

                        cmd.Parameters.AddWithValue("@pictureId", pic.Id);
                        cmd.Parameters.AddWithValue("@propertyId", property.Id);
                        cmd.Parameters.AddWithValue("@filePath", pic.ImageFilename);
                        cmd.Parameters.AddWithValue("@type", pic.PictureType.ToString());
                        cmd.Parameters.AddWithValue("@description", pic.Description);

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentParking");

                        var paramIsMain = new SqliteParameter("@isMain", System.Data.DbType.Int32)
                        {
                            Value = pic.IsMain ? 1 : 0
                        };
                        cmd.Parameters.Add(paramIsMain);

                        var r = cmd.ExecuteNonQuery();

                        if (r > 0)
                        {
                            // Defer resetting states the pictures until after the database transaction is committed.
                            savedPictures.Add(pic);
                        }
                    }
                }

                cmd.Parameters.Clear();

                // 物件写真の削除リストを処理
                if (property.PicturesToBeDeleted.Count > 0)
                {
                    foreach (var delp in property.PicturesToBeDeleted)
                    {
                        // 削除
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM rent_parking_pictures WHERE picture_id = @pictureId";
                        cmd.Parameters.AddWithValue("@pictureId", delp.Id);
                        var DelRentLivingPicResult = cmd.ExecuteNonQuery();
                        if (DelRentLivingPicResult > 0)
                        {
                            // TODO:
                            Debug.WriteLine("Picture deleted");
                        }
                    }

                    // let's not. Needs this to clean up the file.
                    //building.BuildingPicturesToBeDeleted.Clear();
                }

                cmd.Parameters.Clear();

                // PDF（建物）rent_parking_pdfs
                if (property.Pdfs.Count > 0)
                {
                    foreach (var pic in property.Pdfs)
                    {
                        var sqlUpsertPdf = "INSERT INTO rent_parking_pdfs (pdf_id, property_id, filename, thumbnail_filename, type, description, is_main) ";
                        sqlUpsertPdf += "VALUES (@pdfId, @propertyId, @filePath, @thumbnailPath, @type, @description, @isMain) ";
                        sqlUpsertPdf += "ON CONFLICT (pdf_id) ";
                        sqlUpsertPdf += "DO UPDATE SET filename = @filePath, thumbnail_filename = @thumbnailPath, type = @type, description = @description, is_main = @isMain";

                        cmd.CommandText = sqlUpsertPdf;

                        // ループなので、前のパラメーターをクリアする。
                        cmd.Parameters.Clear();

                        cmd.Parameters.AddWithValue("@pdfId", pic.Id);
                        cmd.Parameters.AddWithValue("@propertyId", property.Id);
                        cmd.Parameters.AddWithValue("@filePath", pic.PdfFilename);
                        cmd.Parameters.AddWithValue("@thumbnailPath", pic.ThumbnailFilename);
                        cmd.Parameters.AddWithValue("@type", pic.PdfType.ToString());
                        cmd.Parameters.AddWithValue("@description", pic.Description);

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentParking");

                        var paramIsMain = new SqliteParameter("@isMain", System.Data.DbType.Int32)
                        {
                            Value = pic.IsMain ? 1 : 0
                        };
                        cmd.Parameters.Add(paramIsMain);

                        var r = cmd.ExecuteNonQuery();

                        if (r > 0)
                        {
                            // Defer resetting states the pictures until after the database transaction is committed.
                            savedPdfs.Add(pic);
                        }
                    }
                }

                cmd.Parameters.Clear();

                // PDF（建物）の削除リストを処理
                if (property.PdfsToBeDeleted.Count > 0)
                {
                    foreach (var delp in property.PdfsToBeDeleted)
                    {
                        // 削除
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM rent_parking_pdfs WHERE pdf_id = @pdfId";
                        cmd.Parameters.AddWithValue("@pdfId", delp.Id);
                        var DelRentLivingPdfResult = cmd.ExecuteNonQuery();
                        if (DelRentLivingPdfResult > 0)
                        {
                            // TODO:
                            Debug.WriteLine("Pdf deleted");
                        }
                    }

                    // let's not. Needs this to clean up the file.
                    //building.BuildingPdfsToBeDeleted.Clear();
                }

                cmd.Parameters.Clear();

                // 貸主（建物）rent_lessors_properties
                if (property.Lessors.Count > 0)
                {
                    foreach (var psn in property.Lessors)
                    {
                        var sqlUpsertLessor = "INSERT INTO rent_lessors_properties (lessor_id, property_id, property_context_type) ";
                        sqlUpsertLessor += "VALUES (@lessor_id, @property_id, @property_context_type) ";
                        sqlUpsertLessor += "ON CONFLICT (lessor_id, property_id) ";
                        sqlUpsertLessor += "DO NOTHING";

                        cmd.CommandText = sqlUpsertLessor;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@lessor_id", psn.Id);
                        cmd.Parameters.AddWithValue("@property_id", property.Id);
                        cmd.Parameters.AddWithValue("@property_context_type", property.PropertyContextType.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }

                cmd.Parameters.Clear();

                // 貸主（建物）の削除リストを処理
                if (property.LessorsToBeDeleted.Count > 0)
                {
                    foreach (var psn in property.LessorsToBeDeleted)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM rent_lessors_properties WHERE lessor_id = @lessorId AND property_id = @propertyId";
                        cmd.Parameters.AddWithValue("@lessorId", psn.Id);
                        cmd.Parameters.AddWithValue("@propertyId", property.Id);
                        var sqlResult = cmd.ExecuteNonQuery();
                        if (sqlResult > 0)
                        {
                            Debug.WriteLine("Lessor deleted");
                        }
                    }
                }

                cmd.Parameters.Clear();

                // 宅建業者（建物）brokers_properties
                if (property.Brokers.Count > 0)
                {
                    foreach (var psn in property.Brokers)
                    {
                        var sqlUpsertBroker = "INSERT INTO brokers_properties (broker_id, property_id, property_context_type) ";
                        sqlUpsertBroker += "VALUES (@broker_id, @property_id, @property_context_type) ";
                        sqlUpsertBroker += "ON CONFLICT (broker_id, property_id) ";
                        sqlUpsertBroker += "DO NOTHING";

                        cmd.CommandText = sqlUpsertBroker;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@broker_id", psn.Id);
                        cmd.Parameters.AddWithValue("@property_id", property.Id);
                        cmd.Parameters.AddWithValue("@property_context_type", property.PropertyContextType.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }

                cmd.Parameters.Clear();

                // 宅建業者（建物）の削除リストを処理
                if (property.BrokersToBeDeleted.Count > 0)
                {
                    foreach (var psn in property.BrokersToBeDeleted)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM brokers_properties WHERE broker_id = @brokerId AND property_id = @propertyId";
                        cmd.Parameters.AddWithValue("@brokerId", psn.Id);
                        cmd.Parameters.AddWithValue("@propertyId", property.Id);
                        var sqlResult = cmd.ExecuteNonQuery();
                        if (sqlResult > 0)
                        {
                            Debug.WriteLine("Broker deleted");
                        }
                    }
                }

                cmd.Parameters.Clear();

                // 部屋 rent_parking_listings
                if (property.ListingsToBeSaved.Count > 0)
                {
                    foreach (var unit in property.ListingsToBeSaved)
                    {
                        // Reuse the code for upsert listing.
                        _ = DoUpsertRentParkingListing(cmd, property.Id, unit);
                    }
                }

                cmd.Parameters.Clear();

                // 部屋の削除リストを処理
                if (property.ListingsToBeDeleted.Count > 0)
                {
                    foreach (var delr in property.ListingsToBeDeleted)
                    {
                        // 削除
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM rent_parking_listings WHERE listing_id = @listingId";
                        cmd.Parameters.AddWithValue("@listingId", delr);
                        var delRentLivingRoomResult = cmd.ExecuteNonQuery();
                        if (delRentLivingRoomResult > 0)
                        {
                            // TODO:
                            Debug.WriteLine("Room deleted @UpdateRentParking in DataAccessService");
                        }
                    }
                    // Let's not
                    //building.RoomsToBeDeleted.Clear();
                }

                // commit
                cmd.Transaction.Commit();

                property.LessorsToBeDeleted.Clear();
                property.BrokersToBeDeleted.Clear();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentParking));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open()", "Failed to connect to a SQLite database file", nameof(UpsertRentParking));
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        if (res.IsError) return res;

        // Reset the status of saved pictures after the transaction is committed.
        foreach (var picture in savedPictures)
        {
            picture.SetStatus(EntityStatus.Saved);
            picture.SetIsModified(false);
        }

        // Reset the status of saved PDFs after the transaction is committed.
        foreach (var pdf in savedPdfs)
        {
            pdf.SetStatus(EntityStatus.Saved);
            pdf.SetIsModified(false);
        }

        //Debug.WriteLine(string.Format("{0} Entries Inserted to DB", res.AffectedCount.ToString()));

        property.SetIsModified(false);
        property.SetStatus(EntityStatus.Saved);

        return res;
    }

    public RentParkingPropertyResultWrapper SelectRentParkingById(string propertyId, bool duplicate = false)
    {
        var res = new RentParkingPropertyResultWrapper();

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            // TODO:
            return res;
        }

        ZumenSearch.Domain.Entities.Rent.Parkings.Property property;

        if (duplicate)
        {
            property = new ZumenSearch.Domain.Entities.Rent.Parkings.Property(Guid.CreateVersion7().ToString("N"), EntityStatus.New);
        }
        else
        {
            property = new ZumenSearch.Domain.Entities.Rent.Parkings.Property(propertyId, EntityStatus.Saved);
        }

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT properties.name as propertyName, " +
                "properties.property_context_type as propertyContextType, " +
                "properties.fudousan_id as fudousanId, " +
                "properties.fudousan_id_additional_code as fudousanIdAdditionalCode, " +
                "properties.location_prefecture_code as locPrefId, " +
                "properties.location_prefecture as locPrefecture, " +
                "properties.location_machiaza_id as locMachiazaId, " +
                "properties.location_county as locCounty, " +
                "properties.location_city as locCity, " +
                "properties.location_ward as locWard, " +
                "properties.location_oaza_cho as locOazaCho, " +
                "properties.location_choume as locChoume, " +
                "properties.location_edaban as locEdaban, " +
                "properties.location_postal_code as locPostalCode, " +
                "properties.location_full as locLocationFull, " +
                "properties.location_latitude as locationLatitude, " +
                "properties.location_longitude as locationLongitude, " +
                "properties.train1_line_code as train1LineCode, " +
                "properties.train1_line_name as train1LineName, " +
                "properties.train1_station_code as train1StationCode, " +
                "properties.train1_station_name as train1StationName, " +
                "properties.train1_ekitoho as train1EkiToho, " +
                "properties.buss1_stop_name as buss1StopName, " +
                "properties.buss1_Jyousya as buss1Jyousya, " +
                "properties.buss1_Toho as buss1Toho, " +
                "properties.train2_line_code as train2LineCode, " +
                "properties.train2_line_name as train2LineName, " +
                "properties.train2_station_code as train2StationCode, " +
                "properties.train2_station_name as train2StationName, " +
                "properties.train2_ekitoho as train2EkiToho, " +
                "properties.buss2_stop_name as buss2StopName, " +
                "properties.buss2_Jyousya as buss2Jyousya, " +
                "properties.buss2_Toho as buss2Toho, " +
                "properties.train3_line_code as train3LineCode, " +
                "properties.train3_line_name as train3LineName, " +
                "properties.train3_station_code as train3StationCode, " +
                "properties.train3_station_name as train3StationName, " +
                "properties.train3_ekitoho as train3EkiToho, " +
                "properties.buss3_stop_name as buss3StopName, " +
                "properties.buss3_Jyousya as buss3Jyousya, " +
                "properties.buss3_Toho as buss3Toho, " +
                "properties.train4_line_code as train4LineCode, " +
                "properties.train4_line_name as train4LineName, " +
                "properties.train4_station_code as train4StationCode, " +
                "properties.train4_station_name as train4StationName, " +
                "properties.train4_ekitoho as train4EkiToho, " +
                "properties.buss4_stop_name as buss4StopName, " +
                "properties.buss4_Jyousya as buss4Jyousya, " +
                "properties.buss4_Toho as buss4Toho, " +
                "properties.updated_at as UpdatedAt, " +

                "rent_parkings.is_unit_ownership as isUnitOwnership, " +
                "rent_parkings.remarks as remarks, " +

                "properties.property_id as propertyId " +
                "FROM rent_parkings INNER JOIN properties USING (property_id) WHERE properties.property_id = @propertyId";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@propertyId", propertyId);

            bool isFound = false;

            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    var pId = Convert.ToString(reader["propertyId"], CultureInfo.InvariantCulture);

                    if (!propertyId.Equals(pId, StringComparison.Ordinal))
                    {
                        Debug.WriteLine("DataAccess::SelectRentParkingsById: propertyId is null or empty for a rent parking entry.");
                        //continue;
                    }

                    isFound = true;

                    property.SetName(Convert.ToString(reader["propertyName"], CultureInfo.InvariantCulture) ?? "");

                    // Address/Location
                    property.Address.SetMachiazaId(Convert.ToString(reader["locMachiazaId"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetPrefectureByMunicipalityCode(Convert.ToString(reader["locPrefId"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["locPrefecture"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetCountyAndCity(property.Address.MachiazaId, Convert.ToString(reader["locCounty"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["locCity"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetWardAndOaza(property.Address.MachiazaId, Convert.ToString(reader["locWard"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["locOazaCho"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetChoume(property.Address.MachiazaId, Convert.ToString(reader["locChoume"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetEdaban(Convert.ToString(reader["locEdaban"], CultureInfo.InvariantCulture) ?? "");
                    property.Address.SetPostalCode(Convert.ToString(reader["locPostalCode"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.Address.SetLocationLatitude(Convert.ToString(reader["locationLatitude"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.Address.SetLocationLongitude(Convert.ToString(reader["locationLongitude"], CultureInfo.InvariantCulture) ?? string.Empty);

                    property.Train1.SetRailLine(Convert.ToString(reader["train1LineCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train1LineName"], CultureInfo.InvariantCulture) ?? "");
                    property.Train1.SetRailStation(property.Train1.RailLine.LineCode, Convert.ToString(reader["train1StationCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train1StationName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStop1(Convert.ToString(reader["buss1StopName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusJyousya1(Convert.ToString(reader["buss1Jyousya"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStopToho1(Convert.ToString(reader["buss1Toho"], CultureInfo.InvariantCulture) ?? "");
                    property.Train1.SetEkiToho(Convert.ToInt32(reader["train1EkiToho"], CultureInfo.InvariantCulture));

                    property.Train2.SetRailLine(Convert.ToString(reader["train2LineCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train2LineName"], CultureInfo.InvariantCulture) ?? "");
                    property.Train2.SetRailStation(property.Train2.RailLine.LineCode, Convert.ToString(reader["train2StationCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train2StationName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStop2(Convert.ToString(reader["buss2StopName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusJyousya2(Convert.ToString(reader["buss2Jyousya"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStopToho2(Convert.ToString(reader["buss2Toho"], CultureInfo.InvariantCulture) ?? "");
                    property.Train2.SetEkiToho(Convert.ToInt32(reader["train2EkiToho"], CultureInfo.InvariantCulture));

                    property.Train3.SetRailLine(Convert.ToString(reader["train3LineCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train3LineName"], CultureInfo.InvariantCulture) ?? "");
                    property.Train3.SetRailStation(property.Train3.RailLine.LineCode, Convert.ToString(reader["train3StationCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train3StationName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStop3(Convert.ToString(reader["buss3StopName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusJyousya3(Convert.ToString(reader["buss3Jyousya"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStopToho3(Convert.ToString(reader["buss3Toho"], CultureInfo.InvariantCulture) ?? "");
                    property.Train3.SetEkiToho(Convert.ToInt32(reader["train3EkiToho"], CultureInfo.InvariantCulture));

                    property.Train4.SetRailLine(Convert.ToString(reader["train4LineCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train4LineName"], CultureInfo.InvariantCulture) ?? "");
                    property.Train4.SetRailStation(property.Train4.RailLine.LineCode, Convert.ToString(reader["train4StationCode"], CultureInfo.InvariantCulture) ?? "", Convert.ToString(reader["train4StationName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStop4(Convert.ToString(reader["buss4StopName"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusJyousya4(Convert.ToString(reader["buss4Jyousya"], CultureInfo.InvariantCulture) ?? "");
                    property.SetBusStopToho4(Convert.ToString(reader["buss4Toho"], CultureInfo.InvariantCulture) ?? "");
                    property.Train4.SetEkiToho(Convert.ToInt32(reader["train4EkiToho"], CultureInfo.InvariantCulture));

                    property.SetIsUnitLevelOwnership(Convert.ToInt32(reader["isUnitOwnership"], CultureInfo.InvariantCulture) != 0);
                    property.SetFudousanId(Convert.ToString(reader["fudousanId"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousanIdAdditionalCode"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetRemarks(Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetIsModified(false);

                }
            }

            if (!isFound)
            {
                // TODO: IsError?
                return res;
            }

            // 物件写真（建物）
            cmd.CommandText = "SELECT * FROM rent_parking_pictures WHERE property_id = @propertyId";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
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
                        var rlpic = new ZumenSearch.Domain.Entities.Rent.Parkings.PropertyPicture(picid, picpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty,
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Parkings.PropertyPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                        {
                            Debug.WriteLine($"Invalid parking property Picture type: {strType}. Defaulting to Unspecified.");
                            pictureType = ZumenSearch.Domain.Enums.Rent.Parkings.PropertyPictureType.Unspecified;
                        }
                        rlpic.PictureType = pictureType;
                        rlpic.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                        rlpic.SetIsModified(false);

                        property.Pictures.Add(rlpic);
                    }
                    else
                    {
                        Debug.WriteLine("picture_id or filename is null/empty.");
                    }
                }
            }

            // PDF（建物）
            cmd.CommandText = "SELECT * FROM rent_parking_pdfs WHERE property_id = @propertyId";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var pdfid = Convert.ToString(reader["pdf_id"], CultureInfo.InvariantCulture) ?? string.Empty;

                    // If duplicate is true, generate a new PDF ID; otherwise, use the existing one.
                    pdfid = duplicate ? Guid.CreateVersion7().ToString("N") : pdfid;

                    var pdfpath = Convert.ToString(reader["filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                    var thumbpath = Convert.ToString(reader["thumbnail_filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(pdfid) && !string.IsNullOrWhiteSpace(pdfpath) && !string.IsNullOrWhiteSpace(thumbpath))
                    {
                        var rlpdf = new ZumenSearch.Domain.Entities.Rent.Parkings.PropertyPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Parkings.PropertyPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                        {
                            Debug.WriteLine($"Invalid parking property PDF type: {strType}. Defaulting to Unspecified.");
                            pdfType = ZumenSearch.Domain.Enums.Rent.Parkings.PropertyPdfType.Unspecified;
                        }
                        rlpdf.PdfType = pdfType;
                        rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                        rlpdf.SetIsModified(false);

                        property.Pdfs.Add(rlpdf);
                    }
                    else
                    {
                        throw new InvalidDataException("Parking property PDF has an empty ID, filename or thumbnail filename.");
                    }
                }
            }

            // 貸主（建物）
            var lessorIdList = new List<string>();
            cmd.CommandText = "SELECT * FROM rent_lessors_properties WHERE property_id = @propertyId";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var lessorId = Convert.ToString(reader["lessor_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!string.IsNullOrEmpty(lessorId))
                    {
                        lessorIdList.Add(lessorId);
                    }
                    else
                    {
                        Debug.WriteLine("lessor_id is null/empty.");
                    }
                }
            }
            if (lessorIdList.Count > 0)
            {
                foreach (var lessId in lessorIdList)
                {
                    // Get actuall lessors
                    cmd.CommandText = "SELECT lessor_id, name, person_kind, name_last, name_first, name_company, name_company_type, name_company_type_position, phone_number, mobile_phone_number, contact_name, location_postal_code, location_full, location_machiaza_id, location_prefecture, location_county, location_city, location_ward, location_oaza, location_choume, location_edaban, remarks FROM rent_lessors WHERE lessor_id = @lessorId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@lessorId", lessId);
#pragma warning disable IDE0063 // Use simple 'using' statement
                    using (var reader2 = cmd.ExecuteReader())
                    {
                        while (reader2.Read())
                        {
                            var s = Convert.ToString(reader2["lessor_id"], CultureInfo.InvariantCulture);
                            if (string.IsNullOrEmpty(s))
                            {
                                Debug.WriteLine("DataAccess::SelectRentParkingById: lessor_id is null or empty.");
                                continue;
                            }

                            var lessor = GetPerson(reader2, lessId);

                            if (lessor is not null)
                            {
                                property.Lessors.Add(lessor);
                            }

                            //break; // Assuming we only want the first match
                        }
                    }
#pragma warning restore IDE0063 // Use simple 'using' statement
                }
            }

            // 宅建業者（建物）
            var brokerIdList = new List<string>();
            cmd.CommandText = "SELECT * FROM brokers_properties WHERE property_id = @propertyId";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var brokerId = Convert.ToString(reader["broker_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!string.IsNullOrEmpty(brokerId))
                    {
                        brokerIdList.Add(brokerId);
                    }
                    else
                    {
                        Debug.WriteLine("broker_id is null/empty.");
                    }
                }
            }
            if (brokerIdList.Count > 0)
            {
                foreach (var brokerId in brokerIdList)
                {
                    // Get actuall brokers
                    cmd.CommandText = "SELECT broker_id, name, person_kind, name_last, name_first, name_company, name_company_type, name_company_type_position, phone_number, mobile_phone_number, contact_name, location_postal_code, location_full, location_machiaza_id, location_prefecture, location_county, location_city, location_ward, location_oaza, location_choume, location_edaban, remarks FROM brokers WHERE broker_id = @brokerId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@brokerId", brokerId);
#pragma warning disable IDE0063 // Use simple 'using' statement
                    using (var reader2 = cmd.ExecuteReader())
                    {
                        while (reader2.Read())
                        {
                            var s = Convert.ToString(reader2["broker_id"], CultureInfo.InvariantCulture);
                            if (string.IsNullOrEmpty(s))
                            {
                                Debug.WriteLine("DataAccess::SelectRentParkingById: broker_id is null or empty.");
                                continue;
                            }

                            var broker = GetPerson(reader2, brokerId);

                            if (broker is not null)
                            {
                                property.Brokers.Add(broker);
                            }

                            //break; // Assuming we only want the first match
                        }
                    }
#pragma warning restore IDE0063 // Use simple 'using' statement
                }
            }

            // Do not duplicate the listings if this is a duplicate operation; otherwise, retrieve the listings for the property.
            if (!duplicate)
            {
                // 部屋
                cmd.CommandText = "SELECT listing_id, name FROM rent_parking_listings WHERE property_id = @propertyId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var listingId = reader.GetString(reader.GetOrdinal("listing_id"));
                        var listingName = reader.GetString(reader.GetOrdinal("name"));
                        if (string.IsNullOrWhiteSpace(listingId)) throw new InvalidOperationException("Parking listing ID is empty.");
                        property.ListingSummaries.Add(new ZumenSearch.Domain.Entities.Rent.Parkings.ListingSummary(listingId, listingName));
                    }
                }
            }

            // Reset property Isdirty flag.
            if (duplicate)
            {
                property.SetStatus(EntityStatus.New);
            }
            else
            {
                property.SetStatus(EntityStatus.Saved);
            }
            property.SetIsModified(duplicate);

            res.Property = property;
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentParkingById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentParking(string propertyId)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrEmpty(propertyId))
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
                cmd.CommandText = "DELETE FROM properties WHERE property_id = @propertyId;";
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database recode. Transaction.Rollback()", nameof(DeleteRentParking));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "Connection.Open", "Failed to Connect to a SQLite database file", nameof(DeleteRentParking));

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
