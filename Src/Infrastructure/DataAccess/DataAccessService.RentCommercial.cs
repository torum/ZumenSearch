using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Rent Commercial ==

    ResultWrapper IRentCommercialPropertyRepository.Upsert(ZumenSearch.Domain.Entities.Rent.Commercials.Property commercialProperty) => UpsertRentCommercial(commercialProperty);

    RentCommercialPropertyResultWrapper IRentCommercialPropertyRepository.SelectById(string propertyId, bool duplicate) => SelectRentCommercialById(propertyId, duplicate);

    ResultWrapper IRentCommercialPropertyRepository.Delete(string propertyId) => DeleteRentCommercial(propertyId);

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentCommercial(ZumenSearch.Domain.Entities.Rent.Commercials.Property property)
    {
        var res = new ResultWrapper();
        var savedPictures = new List<ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPicture>();
        var savedPdfs = new List<ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPdf>();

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
                    throw new InvalidOperationException("The commercial property was already created or no longer exists. Reload before saving.");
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

                // rent_commercials
                cmd.Parameters.Clear();

                sqlUpsert = "INSERT INTO rent_commercials (property_id, commercial_kind, is_unit_ownership, property_structure, floor_count_above_ground, floor_count_basement, total_floor_area, built_year_month, seismic_standard, refurbished_year_month, refurbishment_details, remarks, " +
                    "passenger_elevator_availability, passenger_elevator_count, freight_elevator_availability, freight_elevator_details, loading_area_availability, loading_area_details, " +
                    "security_availability, security_mechanical, security_staffed, security_autolock, security_camera, security_other, security_details, " +
                    "electricity_availability, electricity_details, gas_availability, gas_type, gas_details, water_availability, water_type, water_details, sewerage_type, sewerage_details, " +
                    "internet_availability, fiber_availability, internet_details, fire_safety_availability, fire_safety_details, " +
                    "parking_availability, parking_vacancy, parking_spaces, parking_monthly_fee, parking_tax, parking_free, parking_details, " +
                    "management_type, management_maintenance, management_tenant, management_payment, management_other, management_company_remarks, management_external_name, management_external_contact, management_external_remarks, management_lessor_remarks, updated_at) ";
                sqlUpsert += "VALUES (@propertyId, @commercialKind, @isUnitOwnership, @buildingStructure, @floorCountAboveGround, @floorCountBasement, @totalFloorArea, @builtYearMonth, @seismicStandard, @refurbishedYearMonth, @refurbishmentDetails, @remarks, " +
                    "@passengerElevatorAvailability, @passengerElevatorCount, @freightElevatorAvailability, @freightElevatorDetails, @loadingAreaAvailability, @loadingAreaDetails, " +
                    "@securityAvailability, @securityMechanical, @securityStaffed, @securityAutolock, @securityCamera, @securityOther, @securityDetails, " +
                    "@electricityAvailability, @electricityDetails, @gasAvailability, @gasType, @gasDetails, @waterAvailability, @waterType, @waterDetails, @sewerageType, @sewerageDetails, " +
                    "@internetAvailability, @fiberAvailability, @internetDetails, @fireSafetyAvailability, @fireSafetyDetails, " +
                    "@parkingAvailability, @parkingVacancy, @parkingSpaces, @parkingMonthlyFee, @parkingTax, @parkingFree, @parkingDetails, " +
                    "@managementType, @managementMaintenance, @managementTenant, @managementPayment, @managementOther, @managementCompanyRemarks, @managementExternalName, @managementExternalContact, @managementExternalRemarks, @managementLessorRemarks, @updatedAt) ";
                sqlUpsert += "ON CONFLICT(property_id) ";
                sqlUpsert += "DO UPDATE SET commercial_kind = excluded.commercial_kind, is_unit_ownership = excluded.is_unit_ownership, property_structure = excluded.property_structure, floor_count_above_ground = excluded.floor_count_above_ground, floor_count_basement = excluded.floor_count_basement, total_floor_area = excluded.total_floor_area, built_year_month = excluded.built_year_month, seismic_standard = excluded.seismic_standard, refurbished_year_month = excluded.refurbished_year_month, refurbishment_details = excluded.refurbishment_details, remarks = excluded.remarks, " +
                    "passenger_elevator_availability = excluded.passenger_elevator_availability, passenger_elevator_count = excluded.passenger_elevator_count, freight_elevator_availability = excluded.freight_elevator_availability, freight_elevator_details = excluded.freight_elevator_details, loading_area_availability = excluded.loading_area_availability, loading_area_details = excluded.loading_area_details, " +
                    "security_availability = excluded.security_availability, security_mechanical = excluded.security_mechanical, security_staffed = excluded.security_staffed, security_autolock = excluded.security_autolock, security_camera = excluded.security_camera, security_other = excluded.security_other, security_details = excluded.security_details, " +
                    "electricity_availability = excluded.electricity_availability, electricity_details = excluded.electricity_details, gas_availability = excluded.gas_availability, gas_type = excluded.gas_type, gas_details = excluded.gas_details, water_availability = excluded.water_availability, water_type = excluded.water_type, water_details = excluded.water_details, sewerage_type = excluded.sewerage_type, sewerage_details = excluded.sewerage_details, " +
                    "internet_availability = excluded.internet_availability, fiber_availability = excluded.fiber_availability, internet_details = excluded.internet_details, fire_safety_availability = excluded.fire_safety_availability, fire_safety_details = excluded.fire_safety_details, " +
                    "parking_availability = excluded.parking_availability, parking_vacancy = excluded.parking_vacancy, parking_spaces = excluded.parking_spaces, parking_monthly_fee = excluded.parking_monthly_fee, parking_tax = excluded.parking_tax, parking_free = excluded.parking_free, parking_details = excluded.parking_details, " +
                    "management_type = excluded.management_type, management_maintenance = excluded.management_maintenance, management_tenant = excluded.management_tenant, management_payment = excluded.management_payment, management_other = excluded.management_other, management_company_remarks = excluded.management_company_remarks, management_external_name = excluded.management_external_name, management_external_contact = excluded.management_external_contact, management_external_remarks = excluded.management_external_remarks, management_lessor_remarks = excluded.management_lessor_remarks, updated_at = excluded.updated_at";

                cmd.CommandText = sqlUpsert;

                cmd.Parameters.AddWithValue("@propertyId", property.Id);
                cmd.Parameters.AddWithValue("@commercialKind", property.CommercialKind.ToString());
                cmd.Parameters.AddWithValue("@isUnitOwnership", property.IsUnitOwnership ? 1 : 0);
                cmd.Parameters.AddWithValue("@buildingStructure", property.PropertyStructure.ToString());
                cmd.Parameters.AddWithValue("@floorCountAboveGround", property.FloorCountAboveGround);
                cmd.Parameters.AddWithValue("@floorCountBasement", property.FloorCountBasement);
                cmd.Parameters.AddWithValue("@totalFloorArea", property.TotalFloorArea.ToString(CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("@builtYearMonth", property.BuiltYearAndMonth?.ToString("s", CultureInfo.InvariantCulture) ?? string.Empty);
                cmd.Parameters.AddWithValue("@seismicStandard", property.SeismicStandard.ToString());
                cmd.Parameters.AddWithValue("@refurbishedYearMonth", property.RefurbishedYearAndMonth?.ToString("s", CultureInfo.InvariantCulture) ?? string.Empty);
                cmd.Parameters.AddWithValue("@refurbishmentDetails", property.RefurbishmentDetails);
                cmd.Parameters.AddWithValue("@remarks", property.Remarks);
                cmd.Parameters.AddWithValue("@managementType", (int)property.KanriShutai);
                cmd.Parameters.AddWithValue("@managementMaintenance", property.KanriIsMaintenanceManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@managementTenant", property.KanriIsTenantManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@managementPayment", property.KanriIsPaymentManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@managementOther", property.KanriIsOtherManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@managementCompanyRemarks", property.KanriRemarkIfIsKanriJisya);
                cmd.Parameters.AddWithValue("@managementExternalName", property.KanriNameOfCompanyIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@managementExternalContact", property.KanriContactInfoOfCompanyIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@managementExternalRemarks", property.KanriRemarkIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@managementLessorRemarks", property.KanriRemarkIfIsKanriKashinushi);
                cmd.Parameters.AddWithValue("@passengerElevatorAvailability", property.HasPassengerElevator ? 1 : 0);
                cmd.Parameters.AddWithValue("@passengerElevatorCount", property.PassengerElevatorCount is int count ? count : DBNull.Value);
                cmd.Parameters.AddWithValue("@freightElevatorAvailability", property.HasFreightElevator ? 1 : 0);
                cmd.Parameters.AddWithValue("@freightElevatorDetails", property.FreightElevatorDetails);
                cmd.Parameters.AddWithValue("@loadingAreaAvailability", property.HasLoadingArea ? 1 : 0);
                cmd.Parameters.AddWithValue("@loadingAreaDetails", property.LoadingAreaDetails);
                cmd.Parameters.AddWithValue("@securityAvailability", property.HasSecurity ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityMechanical", property.HasMechanicalSecurity ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityStaffed", property.HasStaffedSecurity ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityAutolock", property.HasAutolock ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityCamera", property.HasSecurityCamera ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityOther", property.HasOtherSecurity ? 1 : 0);
                cmd.Parameters.AddWithValue("@securityDetails", property.SecurityDetails);
                cmd.Parameters.AddWithValue("@electricityAvailability", property.HasElectricity ? 1 : 0);
                cmd.Parameters.AddWithValue("@electricityDetails", property.ElectricityDetails);
                cmd.Parameters.AddWithValue("@gasAvailability", property.HasGas ? 1 : 0);
                cmd.Parameters.AddWithValue("@gasType", (int)property.GasType);
                cmd.Parameters.AddWithValue("@gasDetails", property.GasDetails);
                cmd.Parameters.AddWithValue("@waterAvailability", property.HasWater ? 1 : 0);
                cmd.Parameters.AddWithValue("@waterType", (int)property.WaterType);
                cmd.Parameters.AddWithValue("@waterDetails", property.WaterDetails);
                cmd.Parameters.AddWithValue("@sewerageType", (int)property.SewerageType);
                cmd.Parameters.AddWithValue("@sewerageDetails", property.SewerageDetails);
                cmd.Parameters.AddWithValue("@internetAvailability", property.HasInternet ? 1 : 0);
                cmd.Parameters.AddWithValue("@fiberAvailability", property.HasFiber ? 1 : 0);
                cmd.Parameters.AddWithValue("@internetDetails", property.InternetDetails);
                cmd.Parameters.AddWithValue("@fireSafetyAvailability", property.HasFireSafety ? 1 : 0);
                cmd.Parameters.AddWithValue("@fireSafetyDetails", property.FireSafetyDetails);
                cmd.Parameters.AddWithValue("@parkingAvailability", property.HasParking ? 1 : 0);
                cmd.Parameters.AddWithValue("@parkingVacancy", (int)property.ParkingVacancy);
                cmd.Parameters.AddWithValue("@parkingSpaces", property.ParkingSpaces is int spaces ? spaces : DBNull.Value);
                cmd.Parameters.AddWithValue("@parkingMonthlyFee", property.ParkingMonthlyFee is decimal fee ? fee.ToString(CultureInfo.InvariantCulture) : DBNull.Value);
                cmd.Parameters.AddWithValue("@parkingTax", (int)property.ParkingTax);
                cmd.Parameters.AddWithValue("@parkingFree", property.IsParkingFree ? 1 : 0);
                cmd.Parameters.AddWithValue("@parkingDetails", property.ParkingDetails);
                cmd.Parameters.AddWithValue("@updatedAt", DateTimeOffset.UtcNow.ToString("s"));

                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                // 写真（建物）rent_commercial_pictures
                if (property.Pictures.Count > 0)
                {
                    foreach (var pic in property.Pictures)
                    {
                        var sqlUpsertPicture = "INSERT INTO rent_commercial_pictures (picture_id, property_id, filename, type, description, is_main) ";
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

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentCommercial");

                        var paramIsMain = new SqliteParameter("@isMain", System.Data.DbType.Int32)
                        {
                            Value = pic.IsMain ? 1 : 0
                        };
                        cmd.Parameters.Add(paramIsMain);

                        var r = cmd.ExecuteNonQuery();
                        if (r > 0)
                        {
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
                        cmd.CommandText = "DELETE FROM rent_commercial_pictures WHERE picture_id = @pictureId";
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

                // PDF（建物）rent_commercial_pdfs
                if (property.Pdfs.Count > 0)
                {
                    foreach (var pic in property.Pdfs)
                    {
                        var sqlUpsertPdf = "INSERT INTO rent_commercial_pdfs (pdf_id, property_id, filename, thumbnail_filename, type, description, is_main) ";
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

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentCommercial");

                        var paramIsMain = new SqliteParameter("@isMain", System.Data.DbType.Int32)
                        {
                            Value = pic.IsMain ? 1 : 0
                        };
                        cmd.Parameters.Add(paramIsMain);

                        var r = cmd.ExecuteNonQuery();
                        if (r > 0)
                        {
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
                        cmd.CommandText = "DELETE FROM rent_commercial_pdfs WHERE pdf_id = @pdfId";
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

                // 募集物件 rent_commercial_units
                if (property.ListingsToBeSaved.Count > 0)
                {
                    foreach (var listing in property.ListingsToBeSaved)
                    {
                        // Reuse the code for upsert listing.
                        _ = DoUpsertRentCommercialListing(cmd, property.Id, listing);
                    }
                }

                cmd.Parameters.Clear();

                // 募集物件の削除リストを処理
                if (property.ListingsToBeDeleted.Count > 0)
                {
                    foreach (var delr in property.ListingsToBeDeleted)
                    {
                        // 削除
                        cmd.Parameters.Clear();
                        cmd.CommandText = "DELETE FROM rent_commercial_units WHERE listing_id = @listingId";
                        cmd.Parameters.AddWithValue("@listingId", delr);
                        var deletedListingResult = cmd.ExecuteNonQuery();
                        if (deletedListingResult > 0)
                        {
                            // TODO:
                            Debug.WriteLine("Listing deleted @UpdateRentCommercial in DataAccessService");
                        }
                    }
                    // Let's not
                    //property.ListingsToBeDeleted.Clear();
                }

                // commit
                cmd.Transaction.Commit();

                property.LessorsToBeDeleted.Clear();
                property.BrokersToBeDeleted.Clear();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentCommercial));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open()", "Failed to connect to a SQLite database file", nameof(UpsertRentCommercial));
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        if (res.IsError) return res;

        foreach (var picture in savedPictures)
        {
            picture.SetStatus(EntityStatus.Saved);
            picture.SetIsModified(false);
        }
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

    public RentCommercialPropertyResultWrapper SelectRentCommercialById(string propertyId, bool duplicate = false)
    {
        var res = new RentCommercialPropertyResultWrapper();

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            // TODO:
            return res;
        }

        ZumenSearch.Domain.Entities.Rent.Commercials.Property property;

        if (duplicate)
        {
            property = new ZumenSearch.Domain.Entities.Rent.Commercials.Property(Guid.CreateVersion7().ToString("N"), EntityStatus.New);
        }
        else
        {
            property = new ZumenSearch.Domain.Entities.Rent.Commercials.Property(propertyId, EntityStatus.Saved);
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
                "properties.thumbnail_filename as thumbnail_filename, " +

                "rent_commercials.commercial_kind as commercial_kind, " +
                "rent_commercials.is_unit_ownership as is_unit_ownership, " +
                "rent_commercials.property_structure as property_structure, " +
                "rent_commercials.floor_count_above_ground as floor_count_above_ground, " +
                "rent_commercials.floor_count_basement as floor_count_basement, " +
                "rent_commercials.total_floor_area as total_floor_area, " +
                "rent_commercials.built_year_month as built_year_month, " +
                "rent_commercials.seismic_standard as seismic_standard, " +
                "rent_commercials.refurbished_year_month as refurbished_year_month, " +
                "rent_commercials.refurbishment_details as refurbishment_details, " +
                "rent_commercials.remarks as remarks, " +
                "rent_commercials.passenger_elevator_availability as passenger_elevator_availability, " +
                "rent_commercials.passenger_elevator_count as passenger_elevator_count, " +
                "rent_commercials.freight_elevator_availability as freight_elevator_availability, " +
                "rent_commercials.freight_elevator_details as freight_elevator_details, " +
                "rent_commercials.loading_area_availability as loading_area_availability, " +
                "rent_commercials.loading_area_details as loading_area_details, " +
                "rent_commercials.security_availability as security_availability, " +
                "rent_commercials.security_mechanical as security_mechanical, " +
                "rent_commercials.security_staffed as security_staffed, " +
                "rent_commercials.security_autolock as security_autolock, " +
                "rent_commercials.security_camera as security_camera, " +
                "rent_commercials.security_other as security_other, " +
                "rent_commercials.security_details as security_details, " +
                "rent_commercials.electricity_availability as electricity_availability, " +
                "rent_commercials.electricity_details as electricity_details, " +
                "rent_commercials.gas_availability as gas_availability, " +
                "rent_commercials.gas_type as gas_type, " +
                "rent_commercials.gas_details as gas_details, " +
                "rent_commercials.water_availability as water_availability, " +
                "rent_commercials.water_type as water_type, " +
                "rent_commercials.water_details as water_details, " +
                "rent_commercials.sewerage_type as sewerage_type, " +
                "rent_commercials.sewerage_details as sewerage_details, " +
                "rent_commercials.internet_availability as internet_availability, " +
                "rent_commercials.fiber_availability as fiber_availability, " +
                "rent_commercials.internet_details as internet_details, " +
                "rent_commercials.fire_safety_availability as fire_safety_availability, " +
                "rent_commercials.fire_safety_details as fire_safety_details, " +
                "rent_commercials.parking_availability as parking_availability, " +
                "rent_commercials.parking_vacancy as parking_vacancy, " +
                "rent_commercials.parking_spaces as parking_spaces, " +
                "rent_commercials.parking_monthly_fee as parking_monthly_fee, " +
                "rent_commercials.parking_tax as parking_tax, " +
                "rent_commercials.parking_free as parking_free, " +
                "rent_commercials.parking_details as parking_details, " +
                "rent_commercials.management_type as management_type, " +
                "rent_commercials.management_maintenance as management_maintenance, " +
                "rent_commercials.management_tenant as management_tenant, " +
                "rent_commercials.management_payment as management_payment, " +
                "rent_commercials.management_other as management_other, " +
                "rent_commercials.management_company_remarks as management_company_remarks, " +
                "rent_commercials.management_external_name as management_external_name, " +
                "rent_commercials.management_external_contact as management_external_contact, " +
                "rent_commercials.management_external_remarks as management_external_remarks, " +
                "rent_commercials.management_lessor_remarks as management_lessor_remarks, " +

                "properties.property_id as propertyId " +
                "FROM rent_commercials INNER JOIN properties USING (property_id) WHERE properties.property_id = @propertyId";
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
                        Debug.WriteLine("DataAccess::SelectRentCommercialsById: propertyId is null or empty for a rent commercial entry.");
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

                    property.SetCommercialKindTypeLabelFromString(Convert.ToString(reader["commercial_kind"], CultureInfo.InvariantCulture) ?? "");
                    property.SetIsUnitOwnership(Convert.ToInt32(reader["is_unit_ownership"], CultureInfo.InvariantCulture) != 0); // int to bool
                    property.SetPropertyStructureTypeLabelFromString(Convert.ToString(reader["property_structure"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetFloorCountAboveGround(Convert.ToInt32(reader["floor_count_above_ground"], CultureInfo.InvariantCulture));
                    property.SetFloorCountBasement(Convert.ToInt32(reader["floor_count_basement"], CultureInfo.InvariantCulture));
                    property.SetTotalFloorArea(decimal.Parse(reader.GetString(reader.GetOrdinal("total_floor_area")), CultureInfo.InvariantCulture));
                    property.SetBuiltYearAndMonthFromString(Convert.ToString(reader["built_year_month"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetSeismicStandardFromString(Convert.ToString(reader["seismic_standard"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetRefurbishedYearAndMonthFromString(Convert.ToString(reader["refurbished_year_month"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetRefurbishmentDetails(Convert.ToString(reader["refurbishment_details"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.ThumbnailFilename = Convert.ToString(reader["thumbnail_filename"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.SetFudousanId(Convert.ToString(reader["fudousanId"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousanIdAdditionalCode"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetRemarks(Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetKanriShutai((ZumenSearch.Domain.Entities.Rent.Commercials.Property.EnumKanriShutai)Convert.ToInt32(reader["management_type"], CultureInfo.InvariantCulture));
                    property.SetKanriIsMaintenanceManagementIfIsKanriJisya(Convert.ToInt32(reader["management_maintenance"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsTenantManagementIfIsKanriJisya(Convert.ToInt32(reader["management_tenant"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsPaymentManagementIfIsKanriJisya(Convert.ToInt32(reader["management_payment"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsOtherManagementIfIsKanriJisya(Convert.ToInt32(reader["management_other"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriRemarkIfIsKanriJisya(Convert.ToString(reader["management_company_remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetKanriNameOfCompanyIfIsKanriTasya(Convert.ToString(reader["management_external_name"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetKanriContactInfoOfCompanyIfIsKanriTasya(Convert.ToString(reader["management_external_contact"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetKanriRemarkIfIsKanriTasya(Convert.ToString(reader["management_external_remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
                    property.SetKanriRemarkIfIsKanriKashinushi(Convert.ToString(reader["management_lessor_remarks"], CultureInfo.InvariantCulture) ?? string.Empty);

                    property.HasPassengerElevator = Convert.ToInt32(reader["passenger_elevator_availability"], CultureInfo.InvariantCulture) != 0;
                    property.PassengerElevatorCount = reader.IsDBNull(reader.GetOrdinal("passenger_elevator_count")) ? null : Convert.ToInt32(reader["passenger_elevator_count"], CultureInfo.InvariantCulture);
                    property.HasFreightElevator = Convert.ToInt32(reader["freight_elevator_availability"], CultureInfo.InvariantCulture) != 0;
                    property.FreightElevatorDetails = Convert.ToString(reader["freight_elevator_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasLoadingArea = Convert.ToInt32(reader["loading_area_availability"], CultureInfo.InvariantCulture) != 0;
                    property.LoadingAreaDetails = Convert.ToString(reader["loading_area_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasSecurity = Convert.ToInt32(reader["security_availability"], CultureInfo.InvariantCulture) != 0;
                    property.HasMechanicalSecurity = Convert.ToInt32(reader["security_mechanical"], CultureInfo.InvariantCulture) != 0;
                    property.HasStaffedSecurity = Convert.ToInt32(reader["security_staffed"], CultureInfo.InvariantCulture) != 0;
                    property.HasAutolock = Convert.ToInt32(reader["security_autolock"], CultureInfo.InvariantCulture) != 0;
                    property.HasSecurityCamera = Convert.ToInt32(reader["security_camera"], CultureInfo.InvariantCulture) != 0;
                    property.HasOtherSecurity = Convert.ToInt32(reader["security_other"], CultureInfo.InvariantCulture) != 0;
                    property.SecurityDetails = Convert.ToString(reader["security_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasElectricity = Convert.ToInt32(reader["electricity_availability"], CultureInfo.InvariantCulture) != 0;
                    property.ElectricityDetails = Convert.ToString(reader["electricity_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasGas = Convert.ToInt32(reader["gas_availability"], CultureInfo.InvariantCulture) != 0;
                    property.GasType = (ZumenSearch.Domain.Entities.Rent.Commercials.GasSupplyType)Convert.ToInt32(reader["gas_type"], CultureInfo.InvariantCulture);
                    property.GasDetails = Convert.ToString(reader["gas_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasWater = Convert.ToInt32(reader["water_availability"], CultureInfo.InvariantCulture) != 0;
                    property.WaterType = (ZumenSearch.Domain.Entities.Rent.Commercials.WaterSupplyType)Convert.ToInt32(reader["water_type"], CultureInfo.InvariantCulture);
                    property.WaterDetails = Convert.ToString(reader["water_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.SewerageType = (ZumenSearch.Domain.Entities.Rent.Commercials.SewerageType)Convert.ToInt32(reader["sewerage_type"], CultureInfo.InvariantCulture);
                    property.SewerageDetails = Convert.ToString(reader["sewerage_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasInternet = Convert.ToInt32(reader["internet_availability"], CultureInfo.InvariantCulture) != 0;
                    property.HasFiber = Convert.ToInt32(reader["fiber_availability"], CultureInfo.InvariantCulture) != 0;
                    property.InternetDetails = Convert.ToString(reader["internet_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasFireSafety = Convert.ToInt32(reader["fire_safety_availability"], CultureInfo.InvariantCulture) != 0;
                    property.FireSafetyDetails = Convert.ToString(reader["fire_safety_details"], CultureInfo.InvariantCulture) ?? string.Empty;
                    property.HasParking = Convert.ToInt32(reader["parking_availability"], CultureInfo.InvariantCulture) != 0;
                    property.ParkingVacancy = (ZumenSearch.Domain.Entities.Rent.Commercials.ParkingVacancyType)Convert.ToInt32(reader["parking_vacancy"], CultureInfo.InvariantCulture);
                    property.ParkingSpaces = reader.IsDBNull(reader.GetOrdinal("parking_spaces")) ? null : Convert.ToInt32(reader["parking_spaces"], CultureInfo.InvariantCulture);
                    property.ParkingMonthlyFee = reader.IsDBNull(reader.GetOrdinal("parking_monthly_fee")) ? null : decimal.Parse(reader.GetString(reader.GetOrdinal("parking_monthly_fee")), CultureInfo.InvariantCulture);
                    property.ParkingTax = (ZumenSearch.Domain.Entities.Rent.Commercials.ParkingTaxType)Convert.ToInt32(reader["parking_tax"], CultureInfo.InvariantCulture);
                    property.IsParkingFree = Convert.ToInt32(reader["parking_free"], CultureInfo.InvariantCulture) != 0;
                    property.ParkingDetails = Convert.ToString(reader["parking_details"], CultureInfo.InvariantCulture) ?? string.Empty;

                    property.SetIsModified(false);

                    //res.AffectedCount++;

                    //break; // Assuming we only want the first match
                }
            }

            if (!isFound)
            {
                // TODO: IsError?
                return res;
            }

            // 物件写真（建物）
            cmd.CommandText = "SELECT * FROM rent_commercial_pictures WHERE property_id = @propertyId";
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
                        var rlpic = new ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPicture(picid, picpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty,
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Commercials.PropertyPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                        {
                            Debug.WriteLine($"Invalid commercial property picture type: {strType}. Defaulting to Unspecified.");
                            pictureType = ZumenSearch.Domain.Enums.Rent.Commercials.PropertyPictureType.Unspecified;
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
            cmd.CommandText = "SELECT * FROM rent_commercial_pdfs WHERE property_id = @propertyId";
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
                        var rlpdf = new ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Commercials.PropertyPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                        {
                            Debug.WriteLine($"Invalid commercial property PDF type: {strType}. Defaulting to Unspecified.");
                            pdfType = ZumenSearch.Domain.Enums.Rent.Commercials.PropertyPdfType.Unspecified;
                        }
                        rlpdf.PdfType = pdfType;
                        rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                        rlpdf.SetIsModified(false);

                        property.Pdfs.Add(rlpdf);
                    }
                    else
                    {
                        throw new InvalidDataException("Commercial property PDF has an empty ID, filename or thumbnail filename.");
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
                                Debug.WriteLine("DataAccess::SelectRentCommercialById: lessor_id is null or empty.");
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
                                Debug.WriteLine("DataAccess::SelectRentCommercialById: broker_id is null or empty.");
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
                // 募集物件
                cmd.CommandText = "SELECT listing_id, name FROM rent_commercial_units WHERE property_id = @propertyId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var listingId = reader.GetString(reader.GetOrdinal("listing_id"));
                        var listingName = reader.GetString(reader.GetOrdinal("name"));
                        if (string.IsNullOrWhiteSpace(listingId)) throw new InvalidOperationException("Commercial listing ID is empty.");
                        property.ListingSummaries.Add(new ZumenSearch.Domain.Entities.Rent.Commercials.ListingSummary(listingId, listingName));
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
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentCommercialById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentCommercial(string propertyId)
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

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database recode. Transaction.Rollback()", nameof(DeleteRentCommercial));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "Connection.Open", "Failed to Connect to a SQLite database file", nameof(DeleteRentCommercial));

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
