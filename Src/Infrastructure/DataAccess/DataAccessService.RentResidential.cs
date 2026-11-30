using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Rent Residential ==

    ResultWrapper IRentResidentialPropertyRepository.Upsert(ZumenSearch.Domain.Entities.Rent.Residentials.Property residentialProperty) => UpsertRentResidential(residentialProperty);

    RentResidentialPropertyResultWrapper IRentResidentialPropertyRepository.SelectById(string propertyId, bool duplicate) => SelectRentResidentialById(propertyId, duplicate);

    ResultWrapper IRentResidentialPropertyRepository.Delete(string propertyId) => DeleteRentResidential(propertyId);

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentResidential(ZumenSearch.Domain.Entities.Rent.Residentials.Property property)
    {
        var res = new ResultWrapper();
        var savedPictures = new List<ZumenSearch.Domain.Entities.Rent.Residentials.PropertyPicture>();
        var savedPdfs = new List<ZumenSearch.Domain.Entities.Rent.Residentials.PropertyPdf>();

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
                    throw new InvalidOperationException("The residential property was already created or no longer exists. Reload before saving.");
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

                // rent_residentials
                cmd.Parameters.Clear();

                sqlUpsert = "INSERT INTO rent_residentials (property_id, property_kind, is_unit_ownership, property_structure, floor_count_above_ground, floor_count_basement, total_unit_count, built_year_month, remarks, " +
                    "kanri_shutai, kanri_is_maintenance_management, kanri_is_tenant_management, kanri_is_payment_management, kanri_is_other_management, kanri_remark_jisya, kanri_name_of_company_tasya, kanri_contact_info_of_company_tasya, kanri_remark_tasya, kanri_remark_kashinushi, " +
                    "has_autolock, has_elevator, has_security_camera, has_parcel_locker, has_electric, " +
                    "property_electric_kind, electric_detail, has_gas, gas_type, gas_detail, " +
                    "tap_water_type, tap_water_detail, sewerage_type, sewerage_detail, ground_digital, " +
                    "bs_antenna, cs_antenna, catv, usen, internet, " +
                    "fiber, internet_free, tv_antenna_detail, internet_detail, has_parking, " +
                    "parking_contract_type, parking_availability, is_parking_free, parking_fee, parking_fee_tax_type, " +
                    "parking_spaces, parking_distance, parking_notes, has_bicycle_parking, bicycle_parking_availability, " +
                    "is_bicycle_parking_free, bicycle_parking_fee, bicycle_parking_fee_tax_type, bicycle_parking_notes, has_motorcycle_parking, " +
                    "motorcycle_parking_availability, is_motorcycle_parking_free, motorcycle_parking_fee, motorcycle_parking_fee_tax_type, motorcycle_parking_notes) ";
                sqlUpsert += "VALUES (@propertyId, @propertyKind, @isUnitOwnership, @propertyStructure, @floorCountAboveGround, @floorCountBasement, @totalUnitCount, @builtYearMonth, @remarks, " +
                    "@kanri_shutai, @kanri_is_maintenance_management, @kanri_is_tenant_management, @kanri_is_payment_management, @kanri_is_other_management, @kanri_remark_jisya, @kanri_name_of_company_tasya, @kanri_contact_info_of_company_tasya, @kanri_remark_tasya, @kanri_remark_kashinushi, " +
                    "@facility_has_autolock, @facility_has_elevator, @facility_has_security_camera, @facility_has_parcel_locker, @facility_has_electric, " +
                    "@facility_property_electric_kind, @facility_electric_detail, @facility_has_gas, @facility_gas_type, @facility_gas_detail, " +
                    "@facility_tap_water_type, @facility_tap_water_detail, @facility_sewerage_type, @facility_sewerage_detail, @facility_ground_digital, " +
                    "@facility_bs_antenna, @facility_cs_antenna, @facility_catv, @facility_usen, @facility_internet, " +
                    "@facility_fiber, @facility_internet_free, @facility_tv_antenna_detail, @facility_internet_detail, @facility_has_parking, " +
                    "@facility_parking_contract_type, @facility_parking_availability, @facility_is_parking_free, @facility_parking_fee, @facility_parking_fee_tax_type, " +
                    "@facility_parking_spaces, @facility_parking_distance, @facility_parking_notes, @facility_has_bicycle_parking, @facility_bicycle_parking_availability, " +
                    "@facility_is_bicycle_parking_free, @facility_bicycle_parking_fee, @facility_bicycle_parking_fee_tax_type, @facility_bicycle_parking_notes, @facility_has_motorcycle_parking, " +
                    "@facility_motorcycle_parking_availability, @facility_is_motorcycle_parking_free, @facility_motorcycle_parking_fee, @facility_motorcycle_parking_fee_tax_type, @facility_motorcycle_parking_notes) ";
                sqlUpsert += "ON CONFLICT(property_id) ";
                sqlUpsert += "DO UPDATE SET property_kind = @propertyKind, is_unit_ownership = @isUnitOwnership, property_structure = @propertyStructure, floor_count_above_ground = @floorCountAboveGround, floor_count_basement = @floorCountBasement, total_unit_count = @totalUnitCount, built_year_month = @builtYearMonth, remarks = @remarks, " +
                    "kanri_shutai = excluded.kanri_shutai, kanri_is_maintenance_management = excluded.kanri_is_maintenance_management, kanri_is_tenant_management = excluded.kanri_is_tenant_management, kanri_is_payment_management = excluded.kanri_is_payment_management, kanri_is_other_management = excluded.kanri_is_other_management, " +
                    "kanri_remark_jisya = excluded.kanri_remark_jisya, kanri_name_of_company_tasya = excluded.kanri_name_of_company_tasya, kanri_contact_info_of_company_tasya = excluded.kanri_contact_info_of_company_tasya, kanri_remark_tasya = excluded.kanri_remark_tasya, kanri_remark_kashinushi = excluded.kanri_remark_kashinushi, " +
                    "has_autolock = excluded.has_autolock, has_elevator = excluded.has_elevator, has_security_camera = excluded.has_security_camera, has_parcel_locker = excluded.has_parcel_locker, has_electric = excluded.has_electric, " +
                    "property_electric_kind = excluded.property_electric_kind, electric_detail = excluded.electric_detail, has_gas = excluded.has_gas, gas_type = excluded.gas_type, gas_detail = excluded.gas_detail, " +
                    "tap_water_type = excluded.tap_water_type, tap_water_detail = excluded.tap_water_detail, sewerage_type = excluded.sewerage_type, sewerage_detail = excluded.sewerage_detail, ground_digital = excluded.ground_digital, " +
                    "bs_antenna = excluded.bs_antenna, cs_antenna = excluded.cs_antenna, catv = excluded.catv, usen = excluded.usen, internet = excluded.internet, " +
                    "fiber = excluded.fiber, internet_free = excluded.internet_free, tv_antenna_detail = excluded.tv_antenna_detail, internet_detail = excluded.internet_detail, has_parking = excluded.has_parking, " +
                    "parking_contract_type = excluded.parking_contract_type, parking_availability = excluded.parking_availability, is_parking_free = excluded.is_parking_free, parking_fee = excluded.parking_fee, parking_fee_tax_type = excluded.parking_fee_tax_type, " +
                    "parking_spaces = excluded.parking_spaces, parking_distance = excluded.parking_distance, parking_notes = excluded.parking_notes, has_bicycle_parking = excluded.has_bicycle_parking, bicycle_parking_availability = excluded.bicycle_parking_availability, " +
                    "is_bicycle_parking_free = excluded.is_bicycle_parking_free, bicycle_parking_fee = excluded.bicycle_parking_fee, bicycle_parking_fee_tax_type = excluded.bicycle_parking_fee_tax_type, bicycle_parking_notes = excluded.bicycle_parking_notes, has_motorcycle_parking = excluded.has_motorcycle_parking, " +
                    "motorcycle_parking_availability = excluded.motorcycle_parking_availability, is_motorcycle_parking_free = excluded.is_motorcycle_parking_free, motorcycle_parking_fee = excluded.motorcycle_parking_fee, motorcycle_parking_fee_tax_type = excluded.motorcycle_parking_fee_tax_type, motorcycle_parking_notes = excluded.motorcycle_parking_notes";

                cmd.CommandText = sqlUpsert;

                cmd.Parameters.AddWithValue("@propertyId", property.Id);
                cmd.Parameters.AddWithValue("@propertyKind", property.PropertyKind.ToString());
                cmd.Parameters.AddWithValue("@isUnitOwnership", property.IsUnitLevelOwnership ? 1 : 0); // bool to int
                cmd.Parameters.AddWithValue("@propertyStructure", property.PropertyStructure.ToString());
                cmd.Parameters.AddWithValue("@floorCountAboveGround", property.FloorCountAboveGround);// int
                cmd.Parameters.AddWithValue("@floorCountBasement", property.FloorCountBasement);// int
                cmd.Parameters.AddWithValue("@totalUnitCount", property.TotalUnitCount);// int
                cmd.Parameters.AddWithValue("@builtYearMonth", property.BuiltYearAndMonth?.ToString("s", CultureInfo.InvariantCulture) ?? string.Empty);
                cmd.Parameters.AddWithValue("@remarks", property.Remarks);
                cmd.Parameters.AddWithValue("@kanri_shutai", property.KanriShutai.ToString());
                cmd.Parameters.AddWithValue("@kanri_is_maintenance_management", property.KanriIsMaintenanceManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@kanri_is_tenant_management", property.KanriIsTenantManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@kanri_is_payment_management", property.KanriIsPaymentManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@kanri_is_other_management", property.KanriIsOtherManagementIfIsKanriJisya ? 1 : 0);
                cmd.Parameters.AddWithValue("@kanri_remark_jisya", property.KanriRemarkIfIsKanriJisya);
                cmd.Parameters.AddWithValue("@kanri_name_of_company_tasya", property.KanriNameOfCompanyIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@kanri_contact_info_of_company_tasya", property.KanriContactInfoOfCompanyIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@kanri_remark_tasya", property.KanriRemarkIfIsKanriTasya);
                cmd.Parameters.AddWithValue("@kanri_remark_kashinushi", property.KanriRemarkIfIsKanriKashinushi);
                cmd.Parameters.AddWithValue("@facility_has_autolock", property.HasAutolock ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_has_elevator", property.HasElevator ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_has_security_camera", property.HasSecurityCamera ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_has_parcel_locker", property.HasParcelLocker ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_has_electric", property.HasElectric ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_property_electric_kind", property.PropertyElectricKind.ToString());
                cmd.Parameters.AddWithValue("@facility_electric_detail", property.ElectricDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_has_gas", property.HasGas ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_gas_type", property.GasType.ToString());
                cmd.Parameters.AddWithValue("@facility_gas_detail", property.GasDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_tap_water_type", property.TapWaterType.ToString());
                cmd.Parameters.AddWithValue("@facility_tap_water_detail", property.TapWaterDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_sewerage_type", property.SewerageType.ToString());
                cmd.Parameters.AddWithValue("@facility_sewerage_detail", property.SewerageDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_ground_digital", property.GroundDigital ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_bs_antenna", property.BsAntenna ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_cs_antenna", property.CsAntenna ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_catv", property.Catv ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_usen", property.Usen ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_internet", property.Internet ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_fiber", property.Fiber ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_internet_free", property.InternetFree ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_tv_antenna_detail", property.TvAntennaDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_internet_detail", property.InternetDetail ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_has_parking", property.HasParking ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_parking_contract_type", property.ParkingContractType.ToString());
                cmd.Parameters.AddWithValue("@facility_parking_availability", property.ParkingAvailability.ToString());
                cmd.Parameters.AddWithValue("@facility_is_parking_free", property.IsParkingFree ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_parking_fee", property.ParkingFee ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_parking_fee_tax_type", property.ParkingFeeTaxType.ToString());
                cmd.Parameters.AddWithValue("@facility_parking_spaces", property.ParkingSpaces ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_parking_distance", property.ParkingDistance ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_parking_notes", property.ParkingNotes ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_has_bicycle_parking", property.HasBicycleParking ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_bicycle_parking_availability", property.BicycleParkingAvailability.ToString());
                cmd.Parameters.AddWithValue("@facility_is_bicycle_parking_free", property.IsBicycleParkingFree ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_bicycle_parking_fee", property.BicycleParkingFee ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_bicycle_parking_fee_tax_type", property.BicycleParkingFeeTaxType.ToString());
                cmd.Parameters.AddWithValue("@facility_bicycle_parking_notes", property.BicycleParkingNotes ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_has_motorcycle_parking", property.HasMotorcycleParking ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_motorcycle_parking_availability", property.MotorcycleParkingAvailability.ToString());
                cmd.Parameters.AddWithValue("@facility_is_motorcycle_parking_free", property.IsMotorcycleParkingFree ? 1 : 0);
                cmd.Parameters.AddWithValue("@facility_motorcycle_parking_fee", property.MotorcycleParkingFee ?? string.Empty);
                cmd.Parameters.AddWithValue("@facility_motorcycle_parking_fee_tax_type", property.MotorcycleParkingFeeTaxType.ToString());
                cmd.Parameters.AddWithValue("@facility_motorcycle_parking_notes", property.MotorcycleParkingNotes ?? string.Empty);

                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                // 写真（建物）rent_residential_pictures
                if (property.Pictures.Count > 0)
                {
                    foreach (var pic in property.Pictures)
                    {
                        var sqlUpsertPicture = "INSERT INTO rent_residential_pictures (picture_id, property_id, filename, type, description, is_main) ";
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

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentResidential");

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
                        cmd.CommandText = "DELETE FROM rent_residential_pictures WHERE picture_id = @pictureId";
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

                // PDF（建物）rent_residential_pdfs
                if (property.Pdfs.Count > 0)
                {
                    foreach (var pic in property.Pdfs)
                    {
                        var sqlUpsertPdf = "INSERT INTO rent_residential_pdfs (pdf_id, property_id, filename, thumbnail_filename, type, description, is_main) ";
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

                        //Debug.WriteLine($"Inserting picture: {pic.ImageLocation}, {pic.Id}, isMain: {pic.IsMain} @DataAccess::InsertRentResidential");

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
                        cmd.CommandText = "DELETE FROM rent_residential_pdfs WHERE pdf_id = @pdfId";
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

                // 部屋 rent_residential_listings
                if (property.ListingsToBeSaved.Count > 0)
                {
                    foreach (var unit in property.ListingsToBeSaved)
                    {
                        // Reuse the code for upsert listing.
                        _ = DoUpsertRentResidentialListing(cmd, property.Id, unit);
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
                        cmd.CommandText = "DELETE FROM rent_residential_listings WHERE listing_id = @listingId";
                        cmd.Parameters.AddWithValue("@listingId", delr);
                        var delRentLivingRoomResult = cmd.ExecuteNonQuery();
                        if (delRentLivingRoomResult > 0)
                        {
                            // TODO:
                            Debug.WriteLine("Room deleted @UpdateRentResidential in DataAccessService");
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

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentResidential));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open()", "Failed to connect to a SQLite database file", nameof(UpsertRentResidential));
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

    public RentResidentialPropertyResultWrapper SelectRentResidentialById(string propertyId, bool duplicate = false)
    {
        var res = new RentResidentialPropertyResultWrapper();

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            // TODO:
            return res;
        }

        ZumenSearch.Domain.Entities.Rent.Residentials.Property property;

        if (duplicate)
        {
            property = new ZumenSearch.Domain.Entities.Rent.Residentials.Property(Guid.CreateVersion7().ToString("N"), EntityStatus.New);
        }
        else
        {
            property = new ZumenSearch.Domain.Entities.Rent.Residentials.Property(propertyId, EntityStatus.Saved);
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

                "rent_residentials.property_kind as resiPropertyKind, " +
                "rent_residentials.is_unit_ownership as resiUnitOwnership, " +
                "rent_residentials.property_structure as resiPropertyStructure, " +
                "rent_residentials.floor_count_above_ground as resiAboveGroundFloorCount, " +
                "rent_residentials.floor_count_basement as resiBasementFloorCount, " +
                "rent_residentials.total_unit_count as resiTotalUnitCount, " +
                "rent_residentials.built_year_month as resiBuiltYearMonth, " +
                "rent_residentials.remarks as resiRemarks, " +

                "rent_residentials.has_autolock as has_autolock, " +
                "rent_residentials.has_elevator as has_elevator, " +
                "rent_residentials.has_security_camera as has_security_camera, " +
                "rent_residentials.has_parcel_locker as has_parcel_locker, " +
                "rent_residentials.has_electric as has_electric, " +
                "rent_residentials.property_electric_kind as property_electric_kind, " +
                "rent_residentials.electric_detail as electric_detail, " +
                "rent_residentials.has_gas as has_gas, " +
                "rent_residentials.gas_type as gas_type, " +
                "rent_residentials.gas_detail as gas_detail, " +
                "rent_residentials.tap_water_type as tap_water_type, " +
                "rent_residentials.tap_water_detail as tap_water_detail, " +
                "rent_residentials.sewerage_type as sewerage_type, " +
                "rent_residentials.sewerage_detail as sewerage_detail, " +
                "rent_residentials.ground_digital as ground_digital, " +
                "rent_residentials.bs_antenna as bs_antenna, " +
                "rent_residentials.cs_antenna as cs_antenna, " +
                "rent_residentials.catv as catv, " +
                "rent_residentials.usen as usen, " +
                "rent_residentials.internet as internet, " +
                "rent_residentials.fiber as fiber, " +
                "rent_residentials.internet_free as internet_free, " +
                "rent_residentials.tv_antenna_detail as tv_antenna_detail, " +
                "rent_residentials.internet_detail as internet_detail, " +
                "rent_residentials.has_parking as has_parking, " +
                "rent_residentials.parking_contract_type as parking_contract_type, " +
                "rent_residentials.parking_availability as parking_availability, " +
                "rent_residentials.is_parking_free as is_parking_free, " +
                "rent_residentials.parking_fee as parking_fee, " +
                "rent_residentials.parking_fee_tax_type as parking_fee_tax_type, " +
                "rent_residentials.parking_spaces as parking_spaces, " +
                "rent_residentials.parking_distance as parking_distance, " +
                "rent_residentials.parking_notes as parking_notes, " +
                "rent_residentials.has_bicycle_parking as has_bicycle_parking, " +
                "rent_residentials.bicycle_parking_availability as bicycle_parking_availability, " +
                "rent_residentials.is_bicycle_parking_free as is_bicycle_parking_free, " +
                "rent_residentials.bicycle_parking_fee as bicycle_parking_fee, " +
                "rent_residentials.bicycle_parking_fee_tax_type as bicycle_parking_fee_tax_type, " +
                "rent_residentials.bicycle_parking_notes as bicycle_parking_notes, " +
                "rent_residentials.has_motorcycle_parking as has_motorcycle_parking, " +
                "rent_residentials.motorcycle_parking_availability as motorcycle_parking_availability, " +
                "rent_residentials.is_motorcycle_parking_free as is_motorcycle_parking_free, " +
                "rent_residentials.motorcycle_parking_fee as motorcycle_parking_fee, " +
                "rent_residentials.motorcycle_parking_fee_tax_type as motorcycle_parking_fee_tax_type, " +
                "rent_residentials.motorcycle_parking_notes as motorcycle_parking_notes, " +
                "rent_residentials.kanri_shutai as kanri_shutai, " +
                "rent_residentials.kanri_is_maintenance_management as kanri_is_maintenance_management, " +
                "rent_residentials.kanri_is_tenant_management as kanri_is_tenant_management, " +
                "rent_residentials.kanri_is_payment_management as kanri_is_payment_management, " +
                "rent_residentials.kanri_is_other_management as kanri_is_other_management, " +
                "rent_residentials.kanri_remark_jisya as kanri_remark_jisya, " +
                "rent_residentials.kanri_name_of_company_tasya as kanri_name_of_company_tasya, " +
                "rent_residentials.kanri_contact_info_of_company_tasya as kanri_contact_info_of_company_tasya, " +
                "rent_residentials.kanri_remark_tasya as kanri_remark_tasya, " +
                "rent_residentials.kanri_remark_kashinushi as kanri_remark_kashinushi, " +

                "properties.property_id as propertyId " +
                "FROM rent_residentials INNER JOIN properties USING (property_id) WHERE properties.property_id = @propertyId";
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
                        Debug.WriteLine("DataAccess::SelectRentResidentialsById: propertyId is null or empty for a rent residential entry.");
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

                    property.SetPropertyKindFromString(Convert.ToString(reader["resiPropertyKind"], CultureInfo.InvariantCulture) ?? "");
                    property.SetIsUnitLevelOwnership(Convert.ToInt32(reader["resiUnitOwnership"], CultureInfo.InvariantCulture) != 0); // int to bool
                    property.SetStructureTypeFromString(Convert.ToString(reader["resiPropertyStructure"], CultureInfo.InvariantCulture) ?? "");
                    property.SetFloorCountAboveGround(Convert.ToInt32(reader["resiAboveGroundFloorCount"], CultureInfo.InvariantCulture));
                    property.SetFloorCountBasement(Convert.ToInt32(reader["resiBasementFloorCount"], CultureInfo.InvariantCulture));
                    property.SetTotalUnitCount(Convert.ToInt32(reader["resiTotalUnitCount"], CultureInfo.InvariantCulture));
                    property.SetBuiltYearAndMonthFromString(Convert.ToString(reader["resiBuiltYearMonth"], CultureInfo.InvariantCulture) ?? "");
                    property.SetFudousanId(Convert.ToString(reader["fudousanId"], CultureInfo.InvariantCulture) ?? "");
                    property.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousanIdAdditionalCode"], CultureInfo.InvariantCulture) ?? "");
                    property.SetRemarks(Convert.ToString(reader["resiRemarks"], CultureInfo.InvariantCulture) ?? "");
                    property.SetKanriShutaiFromString(reader.GetString(reader.GetOrdinal("kanri_shutai")));
                    property.SetKanriIsMaintenanceManagementIfIsKanriJisya(Convert.ToInt32(reader["kanri_is_maintenance_management"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsTenantManagementIfIsKanriJisya(Convert.ToInt32(reader["kanri_is_tenant_management"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsPaymentManagementIfIsKanriJisya(Convert.ToInt32(reader["kanri_is_payment_management"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriIsOtherManagementIfIsKanriJisya(Convert.ToInt32(reader["kanri_is_other_management"], CultureInfo.InvariantCulture) != 0);
                    property.SetKanriRemarkIfIsKanriJisya(reader.GetString(reader.GetOrdinal("kanri_remark_jisya")));
                    property.SetKanriNameOfCompanyIfIsKanriTasya(reader.GetString(reader.GetOrdinal("kanri_name_of_company_tasya")));
                    property.SetKanriContactInfoOfCompanyIfIsKanriTasya(reader.GetString(reader.GetOrdinal("kanri_contact_info_of_company_tasya")));
                    property.SetKanriRemarkIfIsKanriTasya(reader.GetString(reader.GetOrdinal("kanri_remark_tasya")));
                    property.SetKanriRemarkIfIsKanriKashinushi(reader.GetString(reader.GetOrdinal("kanri_remark_kashinushi")));

                    property.HasAutolock = Convert.ToInt32(reader["has_autolock"], CultureInfo.InvariantCulture) != 0;
                    property.HasElevator = Convert.ToInt32(reader["has_elevator"], CultureInfo.InvariantCulture) != 0;
                    property.HasSecurityCamera = Convert.ToInt32(reader["has_security_camera"], CultureInfo.InvariantCulture) != 0;
                    property.HasParcelLocker = Convert.ToInt32(reader["has_parcel_locker"], CultureInfo.InvariantCulture) != 0;
                    property.HasElectric = Convert.ToInt32(reader["has_electric"], CultureInfo.InvariantCulture) != 0;
                    var electricKindValue = reader["property_electric_kind"];
                    if (electricKindValue is string electricKindText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.Property.EnumElectricType>(electricKindText, out var electricKind) && Enum.IsDefined(electricKind))
                    {
                        property.PropertyElectricKind = electricKind;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid property_electric_kind value: {(electricKindValue is DBNull ? "<NULL>" : electricKindValue)}");
                    }
                    property.ElectricDetail = reader.GetString(reader.GetOrdinal("electric_detail"));
                    property.HasGas = Convert.ToInt32(reader["has_gas"], CultureInfo.InvariantCulture) != 0;
                    var gasTypeValue = reader["gas_type"];
                    if (gasTypeValue is string gasTypeText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityGasType>(gasTypeText, out var gasType) && Enum.IsDefined(gasType))
                    {
                        property.GasType = gasType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid gas_type value: {(gasTypeValue is DBNull ? "<NULL>" : gasTypeValue)}");
                    }
                    property.GasDetail = reader.GetString(reader.GetOrdinal("gas_detail"));
                    var tapWaterTypeValue = reader["tap_water_type"];
                    if (tapWaterTypeValue is string tapWaterTypeText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTapWaterType>(tapWaterTypeText, out var tapWaterType) && Enum.IsDefined(tapWaterType))
                    {
                        property.TapWaterType = tapWaterType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid tap_water_type value: {(tapWaterTypeValue is DBNull ? "<NULL>" : tapWaterTypeValue)}");
                    }
                    property.TapWaterDetail = reader.GetString(reader.GetOrdinal("tap_water_detail"));
                    var sewerageTypeValue = reader["sewerage_type"];
                    if (sewerageTypeValue is string sewerageTypeText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilitySewerageType>(sewerageTypeText, out var sewerageType) && Enum.IsDefined(sewerageType))
                    {
                        property.SewerageType = sewerageType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid sewerage_type value: {(sewerageTypeValue is DBNull ? "<NULL>" : sewerageTypeValue)}");
                    }
                    property.SewerageDetail = reader.GetString(reader.GetOrdinal("sewerage_detail"));
                    property.GroundDigital = Convert.ToInt32(reader["ground_digital"], CultureInfo.InvariantCulture) != 0;
                    property.BsAntenna = Convert.ToInt32(reader["bs_antenna"], CultureInfo.InvariantCulture) != 0;
                    property.CsAntenna = Convert.ToInt32(reader["cs_antenna"], CultureInfo.InvariantCulture) != 0;
                    property.Catv = Convert.ToInt32(reader["catv"], CultureInfo.InvariantCulture) != 0;
                    property.Usen = Convert.ToInt32(reader["usen"], CultureInfo.InvariantCulture) != 0;
                    property.Internet = Convert.ToInt32(reader["internet"], CultureInfo.InvariantCulture) != 0;
                    property.Fiber = Convert.ToInt32(reader["fiber"], CultureInfo.InvariantCulture) != 0;
                    property.InternetFree = Convert.ToInt32(reader["internet_free"], CultureInfo.InvariantCulture) != 0;
                    property.TvAntennaDetail = reader.GetString(reader.GetOrdinal("tv_antenna_detail"));
                    property.InternetDetail = reader.GetString(reader.GetOrdinal("internet_detail"));
                    property.HasParking = Convert.ToInt32(reader["has_parking"], CultureInfo.InvariantCulture) != 0;
                    var parkingContractValue = reader["parking_contract_type"];
                    if (parkingContractValue is string parkingContractText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityParkingContractType>(parkingContractText, out var parkingContractType) && Enum.IsDefined(parkingContractType))
                    {
                        property.ParkingContractType = parkingContractType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid parking_contract_type value: {(parkingContractValue is DBNull ? "<NULL>" : parkingContractValue)}");
                    }
                    var parkingAvailabilityValue = reader["parking_availability"];
                    if (parkingAvailabilityValue is string parkingAvailabilityText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType>(parkingAvailabilityText, out var parkingAvailability) && Enum.IsDefined(parkingAvailability))
                    {
                        property.ParkingAvailability = parkingAvailability;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid parking_availability value: {(parkingAvailabilityValue is DBNull ? "<NULL>" : parkingAvailabilityValue)}");
                    }
                    property.IsParkingFree = Convert.ToInt32(reader["is_parking_free"], CultureInfo.InvariantCulture) != 0;
                    property.ParkingFee = reader.GetString(reader.GetOrdinal("parking_fee"));
                    var parkingFeeTaxValue = reader["parking_fee_tax_type"];
                    if (parkingFeeTaxValue is string parkingFeeTaxText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType>(parkingFeeTaxText, out var parkingFeeTaxType) && Enum.IsDefined(parkingFeeTaxType))
                    {
                        property.ParkingFeeTaxType = parkingFeeTaxType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid parking_fee_tax_type value: {(parkingFeeTaxValue is DBNull ? "<NULL>" : parkingFeeTaxValue)}");
                    }
                    property.ParkingSpaces = reader.GetString(reader.GetOrdinal("parking_spaces"));
                    property.ParkingDistance = reader.GetString(reader.GetOrdinal("parking_distance"));
                    property.ParkingNotes = reader.GetString(reader.GetOrdinal("parking_notes"));
                    property.HasBicycleParking = Convert.ToInt32(reader["has_bicycle_parking"], CultureInfo.InvariantCulture) != 0;
                    var bicycleParkingAvailabilityValue = reader["bicycle_parking_availability"];
                    if (bicycleParkingAvailabilityValue is string bicycleParkingAvailabilityText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType>(bicycleParkingAvailabilityText, out var bicycleParkingAvailability) && Enum.IsDefined(bicycleParkingAvailability))
                    {
                        property.BicycleParkingAvailability = bicycleParkingAvailability;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid bicycle_parking_availability value: {(bicycleParkingAvailabilityValue is DBNull ? "<NULL>" : bicycleParkingAvailabilityValue)}");
                    }
                    property.IsBicycleParkingFree = Convert.ToInt32(reader["is_bicycle_parking_free"], CultureInfo.InvariantCulture) != 0;
                    property.BicycleParkingFee = reader.GetString(reader.GetOrdinal("bicycle_parking_fee"));
                    var bicycleParkingFeeTaxValue = reader["bicycle_parking_fee_tax_type"];
                    if (bicycleParkingFeeTaxValue is string bicycleParkingFeeTaxText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType>(bicycleParkingFeeTaxText, out var bicycleParkingFeeTaxType) && Enum.IsDefined(bicycleParkingFeeTaxType))
                    {
                        property.BicycleParkingFeeTaxType = bicycleParkingFeeTaxType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid bicycle_parking_fee_tax_type value: {(bicycleParkingFeeTaxValue is DBNull ? "<NULL>" : bicycleParkingFeeTaxValue)}");
                    }
                    property.BicycleParkingNotes = reader.GetString(reader.GetOrdinal("bicycle_parking_notes"));
                    property.HasMotorcycleParking = Convert.ToInt32(reader["has_motorcycle_parking"], CultureInfo.InvariantCulture) != 0;
                    var motorcycleParkingAvailabilityValue = reader["motorcycle_parking_availability"];
                    if (motorcycleParkingAvailabilityValue is string motorcycleParkingAvailabilityText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType>(motorcycleParkingAvailabilityText, out var motorcycleParkingAvailability) && Enum.IsDefined(motorcycleParkingAvailability))
                    {
                        property.MotorcycleParkingAvailability = motorcycleParkingAvailability;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid motorcycle_parking_availability value: {(motorcycleParkingAvailabilityValue is DBNull ? "<NULL>" : motorcycleParkingAvailabilityValue)}");
                    }
                    property.IsMotorcycleParkingFree = Convert.ToInt32(reader["is_motorcycle_parking_free"], CultureInfo.InvariantCulture) != 0;
                    property.MotorcycleParkingFee = reader.GetString(reader.GetOrdinal("motorcycle_parking_fee"));
                    var motorcycleParkingFeeTaxValue = reader["motorcycle_parking_fee_tax_type"];
                    if (motorcycleParkingFeeTaxValue is string motorcycleParkingFeeTaxText && Enum.TryParse<ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType>(motorcycleParkingFeeTaxText, out var motorcycleParkingFeeTaxType) && Enum.IsDefined(motorcycleParkingFeeTaxType))
                    {
                        property.MotorcycleParkingFeeTaxType = motorcycleParkingFeeTaxType;
                    }
                    else
                    {
                        Debug.WriteLine($"Invalid motorcycle_parking_fee_tax_type value: {(motorcycleParkingFeeTaxValue is DBNull ? "<NULL>" : motorcycleParkingFeeTaxValue)}");
                    }
                    property.MotorcycleParkingNotes = reader.GetString(reader.GetOrdinal("motorcycle_parking_notes"));

                    property.SetIsModified(false);

                }
            }

            if (!isFound)
            {
                // TODO: IsError?
                return res;
            }

            // 物件写真（建物）
            cmd.CommandText = "SELECT * FROM rent_residential_pictures WHERE property_id = @propertyId";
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
                        var rlpic = new ZumenSearch.Domain.Entities.Rent.Residentials.PropertyPicture(picid, picpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty,
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Residentials.PropertyPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                        {
                            Debug.WriteLine($"Invalid residential property Picture type: {strType}. Defaulting to Unspecified.");
                            pictureType = ZumenSearch.Domain.Enums.Rent.Residentials.PropertyPictureType.Unspecified;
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
            cmd.CommandText = "SELECT * FROM rent_residential_pdfs WHERE property_id = @propertyId";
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
                        var rlpdf = new ZumenSearch.Domain.Entities.Rent.Residentials.PropertyPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                        {
                            Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                        };

                        var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                        if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Residentials.PropertyPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                        {
                            Debug.WriteLine($"Invalid residential property PDF type: {strType}. Defaulting to Unspecified.");
                            pdfType = ZumenSearch.Domain.Enums.Rent.Residentials.PropertyPdfType.Unspecified;
                        }
                        rlpdf.PdfType = pdfType;
                        rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                        rlpdf.SetIsModified(false);

                        property.Pdfs.Add(rlpdf);
                    }
                    else
                    {
                        throw new InvalidDataException("Residential property PDF has an empty ID, filename or thumbnail filename.");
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
                                Debug.WriteLine("DataAccess::SelectRentResidentialById: lessor_id is null or empty.");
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
                                Debug.WriteLine("DataAccess::SelectRentResidentialById: broker_id is null or empty.");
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
                cmd.CommandText = "SELECT listing_id, name FROM rent_residential_listings WHERE property_id = @propertyId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var listingId = reader.GetString(reader.GetOrdinal("listing_id"));
                        var listingName = reader.GetString(reader.GetOrdinal("name"));
                        if (string.IsNullOrWhiteSpace(listingId)) throw new InvalidOperationException("Residential listing ID is empty.");
                        property.ListingSummaries.Add(new ZumenSearch.Domain.Entities.Rent.Residentials.ListingSummary(listingId, listingName));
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
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentResidentialById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentResidential(string propertyId)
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

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database recode. Transaction.Rollback()", nameof(DeleteRentResidential));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "Connection.Open", "Failed to Connect to a SQLite database file", nameof(DeleteRentResidential));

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
