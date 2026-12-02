using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Results;
using ZumenSearch.Infrastructure.Platform;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Initialization ==

    public ResultWrapper InitializeDatabase(string dataBaseFilePath)
    {
        var res = new ResultWrapper();

        try
        {
            // Don't think WAL mode is needed for this application. It is single-user, single-process, single-threading app with ReaderWriterLock.
            // WAL mode is more suitable for multi-threaded or multi-process scenarios where concurrent reads and writes are expected.
            _connectionStringBuilder = new SqliteConnectionStringBuilder("Data Source=" + dataBaseFilePath)
            {
                ForeignKeys = true
            };

            // Known issue. I personaly reported the issue to Microsoft.
            // https://github.com/dotnet/efcore/issues/38275
            // It is not a problem for packaged apps, but it is a problem for unpackaged apps. Database initialization succeeds with the exceptions, but it the debugger stops at the exception.
            // The issue is that Microsoft.Data.Sqlite SqliteConnection() calls Windows.Storage.ApplicationData.Current.get() which results in System.InvalidOperationException "Operation is not valid due to the current state of the object."
            // To avoid the debugger stopping here, change the Visual Studio exception settings for System.InvalidOperationException and System.Reflection.TargetInvocationException so it does not break when thrown; avoid disabling thrown-exception breaks globally if you still need them for other exceptions.
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            if (!RuntimeHelper.IsMSIX)
            {
                // https://github.com/dotnet/efcore/issues/38275
                Debug.WriteLine("* Microsoft.Data.Sqlite SqliteConnection() calls Windows.Storage.ApplicationData.Current.get() results in System.InvalidOperationException \"Operation is not valid due to the current state of the object.\" Since we are in unpackaged, we can safely ignore the exception.");
            }

            connection.Open();

            using var tableCmd = connection.CreateCommand();
            tableCmd.Transaction = connection.BeginTransaction();
            try
            {
                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS properties (" +
                    "property_id TEXT NOT NULL PRIMARY KEY," +
                    "property_context_type TEXT NOT NULL DEFAULT ''," +
                    "name TEXT NOT NULL DEFAULT ''," +
                    "thumbnail_filename TEXT NOT NULL DEFAULT ''," +

                    "fudousan_id TEXT NOT NULL DEFAULT ''," +
                    "fudousan_id_additional_code TEXT NOT NULL DEFAULT ''," +

                    #region == Properties location ==

                    "location_machiaza_id TEXT NOT NULL DEFAULT ''," +
                    "location_prefecture_code TEXT NOT NULL DEFAULT ''," + // MunicipalityCode - rename it?
                    "location_prefecture TEXT NOT NULL DEFAULT ''," +
                    "location_county TEXT NOT NULL DEFAULT ''," +
                    "location_city TEXT NOT NULL DEFAULT ''," +
                    "location_ward TEXT NOT NULL DEFAULT ''," +
                    "location_oaza_cho TEXT NOT NULL DEFAULT ''," +
                    "location_choume TEXT NOT NULL DEFAULT ''," +
                    "location_edaban TEXT NOT NULL DEFAULT ''," +
                    "location_postal_code TEXT NOT NULL DEFAULT ''," +
                    "location_full TEXT NOT NULL DEFAULT ''," +
                    "location_latitude TEXT NOT NULL DEFAULT ''," +
                    "location_longitude TEXT NOT NULL DEFAULT ''," +

                    "train1_line_code TEXT NOT NULL DEFAULT ''," +
                    "train1_line_name TEXT NOT NULL DEFAULT ''," +
                    "train1_station_code TEXT NOT NULL DEFAULT ''," +
                    "train1_station_name TEXT NOT NULL DEFAULT ''," +
                    "train1_ekitoho INTEGER NOT NULL DEFAULT 0," +
                    "buss1_stop_name TEXT NOT NULL DEFAULT ''," +
                    "buss1_Jyousya INTEGER NOT NULL DEFAULT 0," +
                    "buss1_Toho INTEGER NOT NULL DEFAULT 0," +

                    "train2_line_code TEXT NOT NULL DEFAULT ''," +
                    "train2_line_name TEXT NOT NULL DEFAULT ''," +
                    "train2_station_code TEXT NOT NULL DEFAULT ''," +
                    "train2_station_name TEXT NOT NULL DEFAULT ''," +
                    "train2_ekitoho INTEGER NOT NULL DEFAULT 0," +
                    "buss2_stop_name TEXT NOT NULL DEFAULT ''," +
                    "buss2_Jyousya INTEGER NOT NULL DEFAULT 0," +
                    "buss2_Toho INTEGER NOT NULL DEFAULT 0," +

                    "train3_line_code TEXT NOT NULL DEFAULT ''," +
                    "train3_line_name TEXT NOT NULL DEFAULT ''," +
                    "train3_station_code TEXT NOT NULL DEFAULT ''," +
                    "train3_station_name TEXT NOT NULL DEFAULT ''," +
                    "train3_ekitoho INTEGER NOT NULL DEFAULT 0," +
                    "buss3_stop_name TEXT NOT NULL DEFAULT ''," +
                    "buss3_Jyousya INTEGER NOT NULL DEFAULT 0," +
                    "buss3_Toho INTEGER NOT NULL DEFAULT 0," +

                    "train4_line_code TEXT NOT NULL DEFAULT ''," +
                    "train4_line_name TEXT NOT NULL DEFAULT ''," +
                    "train4_station_code TEXT NOT NULL DEFAULT ''," +
                    "train4_station_name TEXT NOT NULL DEFAULT ''," +
                    "train4_ekitoho INTEGER NOT NULL DEFAULT 0," +
                    "buss4_stop_name TEXT NOT NULL DEFAULT ''," +
                    "buss4_Jyousya INTEGER NOT NULL DEFAULT 0," +
                    "buss4_Toho INTEGER NOT NULL DEFAULT 0," +

                    #endregion

                    // TODO: add more columns.

                    "updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))" + // Last column, no comma
                    ")";
                tableCmd.ExecuteNonQuery();

                #region == Rent Residential ==

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residentials (" +
                    "property_id TEXT NOT NULL PRIMARY KEY," +
                    //"residential_id TEXT NOT NULL," +
                    "property_kind TEXT NOT NULL DEFAULT ''," +
                    "is_unit_ownership INTEGER NOT NULL DEFAULT 0," +
                    "property_structure TEXT NOT NULL DEFAULT ''," +
                    "floor_count_above_ground INTEGER NOT NULL DEFAULT 0," +
                    "floor_count_basement INTEGER NOT NULL DEFAULT 0," +
                    "total_unit_count INTEGER NOT NULL DEFAULT 0," +
                    "built_year_month TEXT NOT NULL DEFAULT ''," +
                    "remarks TEXT NOT NULL DEFAULT ''," +

                    "kanri_shutai TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.Property.EnumKanriShutai.Unspecified) + "'," +
                    "kanri_is_maintenance_management INTEGER NOT NULL DEFAULT 0," +
                    "kanri_is_tenant_management INTEGER NOT NULL DEFAULT 0," +
                    "kanri_is_payment_management INTEGER NOT NULL DEFAULT 0," +
                    "kanri_is_other_management INTEGER NOT NULL DEFAULT 0," +
                    "kanri_remark_jisya TEXT NOT NULL DEFAULT ''," +
                    "kanri_name_of_company_tasya TEXT NOT NULL DEFAULT ''," +
                    "kanri_contact_info_of_company_tasya TEXT NOT NULL DEFAULT ''," +
                    "kanri_remark_tasya TEXT NOT NULL DEFAULT ''," +
                    "kanri_remark_kashinushi TEXT NOT NULL DEFAULT ''," +
                    "has_autolock INTEGER NOT NULL DEFAULT 0," +
                    "has_elevator INTEGER NOT NULL DEFAULT 0," +
                    "has_security_camera INTEGER NOT NULL DEFAULT 0," +
                    "has_parcel_locker INTEGER NOT NULL DEFAULT 0," +
                    "has_electric INTEGER NOT NULL DEFAULT 0," +
                    "property_electric_kind TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.Property.EnumElectricType.Unspecified) + "'," +
                    "electric_detail TEXT NOT NULL DEFAULT ''," +
                    "has_gas INTEGER NOT NULL DEFAULT 0," +
                    "gas_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityGasType.Unspecified) + "'," +
                    "gas_detail TEXT NOT NULL DEFAULT ''," +
                    "tap_water_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTapWaterType.Unspecified) + "'," +
                    "tap_water_detail TEXT NOT NULL DEFAULT ''," +
                    "sewerage_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilitySewerageType.Unspecified) + "'," +
                    "sewerage_detail TEXT NOT NULL DEFAULT ''," +
                    "ground_digital INTEGER NOT NULL DEFAULT 0," +
                    "bs_antenna INTEGER NOT NULL DEFAULT 0," +
                    "cs_antenna INTEGER NOT NULL DEFAULT 0," +
                    "catv INTEGER NOT NULL DEFAULT 0," +
                    "usen INTEGER NOT NULL DEFAULT 0," +
                    "internet INTEGER NOT NULL DEFAULT 0," +
                    "fiber INTEGER NOT NULL DEFAULT 0," +
                    "internet_free INTEGER NOT NULL DEFAULT 0," +
                    "tv_antenna_detail TEXT NOT NULL DEFAULT ''," +
                    "internet_detail TEXT NOT NULL DEFAULT ''," +
                    "has_parking INTEGER NOT NULL DEFAULT 0," +
                    "parking_contract_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityParkingContractType.Optional) + "'," +
                    "parking_availability TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType.Unspecified) + "'," +
                    "is_parking_free INTEGER NOT NULL DEFAULT 0," +
                    "parking_fee TEXT NOT NULL DEFAULT ''," +
                    "parking_fee_tax_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType.Included) + "'," +
                    "parking_spaces TEXT NOT NULL DEFAULT ''," +
                    "parking_distance TEXT NOT NULL DEFAULT ''," +
                    "parking_notes TEXT NOT NULL DEFAULT ''," +
                    "has_bicycle_parking INTEGER NOT NULL DEFAULT 0," +
                    "bicycle_parking_availability TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType.Unspecified) + "'," +
                    "is_bicycle_parking_free INTEGER NOT NULL DEFAULT 0," +
                    "bicycle_parking_fee TEXT NOT NULL DEFAULT ''," +
                    "bicycle_parking_fee_tax_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType.Included) + "'," +
                    "bicycle_parking_notes TEXT NOT NULL DEFAULT ''," +
                    "has_motorcycle_parking INTEGER NOT NULL DEFAULT 0," +
                    "motorcycle_parking_availability TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityAvailabilityType.Unspecified) + "'," +
                    "is_motorcycle_parking_free INTEGER NOT NULL DEFAULT 0," +
                    "motorcycle_parking_fee TEXT NOT NULL DEFAULT ''," +
                    "motorcycle_parking_fee_tax_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FacilityTaxType.Included) + "'," +
                    "motorcycle_parking_notes TEXT NOT NULL DEFAULT ''," +


                    //"updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," + // property updated_at is already in properties table, so no need to duplicate it here.
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    ")";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residential_pictures (" +
                    "picture_id TEXT NOT NULL PRIMARY KEY," +
                    "property_id TEXT NOT NULL DEFAULT ''," +
                    "filename TEXT NOT NULL DEFAULT ''," +
                    "type TEXT NOT NULL DEFAULT ''," +
                    "description TEXT NOT NULL DEFAULT ''," +
                    "is_main INTEGER NOT NULL DEFAULT 0," +
                    "FOREIGN KEY (property_id) REFERENCES rent_residentials(property_id) ON DELETE CASCADE," + //?
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    " )";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residential_pdfs (" +
                    "pdf_id TEXT NOT NULL PRIMARY KEY," +
                    "property_id TEXT NOT NULL DEFAULT ''," +
                    "filename TEXT NOT NULL DEFAULT ''," +
                    "thumbnail_filename TEXT NOT NULL DEFAULT ''," +
                    "type TEXT NOT NULL DEFAULT ''," +
                    "description TEXT NOT NULL DEFAULT ''," +
                    "is_main INTEGER  NOT NULL DEFAULT 0," +
                    "created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "FOREIGN KEY (property_id) REFERENCES rent_residentials(property_id) ON DELETE CASCADE," + //?
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    " )";
                tableCmd.ExecuteNonQuery();

                // Listing
                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residential_listings (" +
                    "listing_id TEXT NOT NULL PRIMARY KEY," +
                    "property_id TEXT NOT NULL DEFAULT ''," +
                    "is_property_unit_ownership INTEGER NOT NULL DEFAULT 0," +
                    "name TEXT NOT NULL DEFAULT ''," +

                    "fudousan_id_additional_code TEXT NOT NULL DEFAULT ''," +

                    "floor_plan_type TEXT NOT NULL DEFAULT ''," +
                    "floor_plan_extra_type TEXT NOT NULL DEFAULT ''," +
                    "floor_area INTEGER," +
                    "floor_type TEXT NOT NULL DEFAULT ''," +
                    "floor_number TEXT NOT NULL DEFAULT ''," +
                    "is_corner_room INTEGER NOT NULL DEFAULT 0," +
                    "main_exposure_direction TEXT NOT NULL DEFAULT ''," +
                    "current_status TEXT NOT NULL DEFAULT ''," +
                    "is_available_for_rent INTEGER NOT NULL DEFAULT 0," +
                    "available_from_month TEXT NOT NULL DEFAULT ''," +
                    "available_from_period TEXT NOT NULL DEFAULT ''," +
                    "is_immediate_occupancy INTEGER NOT NULL DEFAULT 0," +
                    "current_status_checked_at TEXT NOT NULL DEFAULT ''," +
                    "remarks TEXT NOT NULL DEFAULT ''," +

                    "management_fee INTEGER," +
                    "security_deposit TEXT NOT NULL DEFAULT ''," +
                    "security_deposit_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Months) + "'," +
                    "guarantee_deposit TEXT NOT NULL DEFAULT ''," +
                    "guarantee_deposit_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Months) + "'," +
                    "deposit_deduction TEXT NOT NULL DEFAULT ''," +
                    "deposit_deduction_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Months) + "'," +
                    "key_money TEXT NOT NULL DEFAULT ''," +
                    "key_money_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Months) + "'," +
                    "contract_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ContractType.Unspecified) + "'," +
                    "contract_period_years TEXT NOT NULL DEFAULT ''," +
                    "renewal_fee TEXT NOT NULL DEFAULT ''," +
                    "renewal_fee_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Months) + "'," +
                    "recontract_fee TEXT NOT NULL DEFAULT ''," +
                    "recontract_fee_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.FeeUnitType.Yen) + "'," +
                    "guarantor_company TEXT NOT NULL DEFAULT ''," +
                    "housing_insurance TEXT NOT NULL DEFAULT ''," +
                    "other_fees TEXT NOT NULL DEFAULT ''," +
                    "pet_friendly INTEGER NOT NULL DEFAULT 0," +
                    "two_person_occupancy INTEGER NOT NULL DEFAULT 0," +
                    "no_guarantor_needed INTEGER NOT NULL DEFAULT 0," +
                    "office_use_allowed INTEGER NOT NULL DEFAULT 0," +
                    "other_conditions TEXT NOT NULL DEFAULT ''," +
                    "contract_remarks TEXT NOT NULL DEFAULT ''," +
                    "handling_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingHandlingType.Unspecified) + "'," +
                    "transaction_type TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingTransactionType.Unspecified) + "'," +
                    "lessor_commission INTEGER," +
                    "lessor_commission_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingCommissionUnitType.Percent) + "'," +
                    "lessee_commission INTEGER," +
                    "lessee_commission_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingCommissionUnitType.Percent) + "'," +
                    "listing_broker_commission INTEGER," +
                    "listing_broker_commission_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingCommissionUnitType.Percent) + "'," +
                    "tenant_broker_commission INTEGER," +
                    "tenant_broker_commission_unit TEXT NOT NULL DEFAULT '" + nameof(ZumenSearch.Domain.Entities.Rent.Residentials.ListingCommissionUnitType.Percent) + "'," +
                    "transaction_remarks TEXT NOT NULL DEFAULT ''," +

                    "has_air_conditioner INTEGER NOT NULL DEFAULT 0," +
                    "has_wood_flooring INTEGER NOT NULL DEFAULT 0," +
                    "has_balcony INTEGER NOT NULL DEFAULT 0," +
                    "has_storage INTEGER NOT NULL DEFAULT 0," +
                    "has_video_intercom INTEGER NOT NULL DEFAULT 0," +
                    "has_bath_reheating INTEGER NOT NULL DEFAULT 0," +
                    "has_gas_stove INTEGER NOT NULL DEFAULT 0," +
                    "has_induction_cooktop INTEGER NOT NULL DEFAULT 0," +
                    "has_multiple_burners INTEGER NOT NULL DEFAULT 0," +
                    "has_system_kitchen INTEGER NOT NULL DEFAULT 0," +
                    "has_loft INTEGER NOT NULL DEFAULT 0," +
                    "has_indoor_washing_machine_space INTEGER NOT NULL DEFAULT 0," +
                    "has_bathroom_dryer INTEGER NOT NULL DEFAULT 0," +
                    "has_separate_bath_and_toilet INTEGER NOT NULL DEFAULT 0," +
                    "has_separate_washbasin INTEGER NOT NULL DEFAULT 0," +
                    "has_warm_water_toilet_seat INTEGER NOT NULL DEFAULT 0," +
                    "appliance_remarks TEXT NOT NULL DEFAULT ''," +

                    "chinryou INTEGER NOT NULL DEFAULT 0," +

                    "created_at TEXT NOT NULL DEFAULT (DATETIME('now'))," +
                    "updated_at TEXT NOT NULL DEFAULT (DATETIME('now'))," +
                    "UNIQUE (property_id, listing_id)," +
                    "FOREIGN KEY (property_id) REFERENCES rent_residentials(property_id) ON DELETE CASCADE," + //?
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    " )";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = """
                    CREATE TABLE IF NOT EXISTS rent_residential_listing_additional_charges (
                        additional_charge_id TEXT NOT NULL PRIMARY KEY,
                        listing_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        name TEXT NOT NULL,
                        amount_yen INTEGER,
                        frequency TEXT NOT NULL,
                        sort_order INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (property_id, listing_id) REFERENCES rent_residential_listings(property_id, listing_id) ON DELETE CASCADE
                    );
                    """;
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residential_listing_pictures (" +
                    "picture_id TEXT NOT NULL PRIMARY KEY," +
                    "listing_id TEXT NOT NULL DEFAULT ''," +
                    "property_id TEXT NOT NULL DEFAULT ''," +
                    "filename TEXT NOT NULL DEFAULT ''," +
                    "type TEXT NOT NULL DEFAULT ''," +
                    "description TEXT NOT NULL DEFAULT ''," +
                    "is_main INTEGER  NOT NULL DEFAULT 0," +
                    "FOREIGN KEY (listing_id) REFERENCES rent_residential_listings(listing_id) ON DELETE CASCADE," +
                    "FOREIGN KEY (property_id) REFERENCES rent_residentials(property_id) ON DELETE CASCADE," + //?
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    " )";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_residential_listing_pdfs (" +
                    "pdf_id TEXT NOT NULL PRIMARY KEY," +
                    "listing_id TEXT NOT NULL DEFAULT ''," +
                    "property_id TEXT NOT NULL DEFAULT ''," +
                    "filename TEXT NOT NULL DEFAULT ''," +
                    "thumbnail_filename TEXT NOT NULL DEFAULT ''," +
                    "type TEXT NOT NULL DEFAULT ''," +
                    "description TEXT NOT NULL DEFAULT ''," +
                    "is_main INTEGER  NOT NULL DEFAULT 0," +
                    "created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "FOREIGN KEY (listing_id) REFERENCES rent_residential_listings(listing_id) ON DELETE CASCADE," +
                    "FOREIGN KEY (property_id) REFERENCES rent_residentials(property_id) ON DELETE CASCADE," + //?
                    "FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE" +
                    " )";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = """
                    CREATE INDEX IF NOT EXISTS ix_properties_updated_at
                        ON properties(updated_at);

                    CREATE INDEX IF NOT EXISTS ix_properties_context_type_name
                        ON properties(property_context_type, name);

                    CREATE INDEX IF NOT EXISTS ix_rent_residential_pictures_property_id
                        ON rent_residential_pictures(property_id);

                    CREATE INDEX IF NOT EXISTS ix_rent_residential_pdfs_property_id
                        ON rent_residential_pdfs(property_id);
                    
                    CREATE INDEX IF NOT EXISTS ix_rent_residential_rooms_property_id
                        ON rent_residential_listings(property_id);

                    CREATE INDEX IF NOT EXISTS ix_rent_residential_room_pictures_listing_id
                        ON rent_residential_listing_pictures(listing_id);

                    CREATE INDEX IF NOT EXISTS ix_rent_residential_room_pdfs_listing_id
                        ON rent_residential_listing_pdfs(listing_id);

                    CREATE INDEX IF NOT EXISTS ix_rent_residential_listing_charges_listing_id
                        ON rent_residential_listing_additional_charges(property_id, listing_id, sort_order);
                    """;
                // TODO: more?
                tableCmd.ExecuteNonQuery();

                #endregion

                #region == Rent Parking ==

                tableCmd.CommandText = """
                    CREATE TABLE IF NOT EXISTS rent_parkings (
                        property_id TEXT NOT NULL PRIMARY KEY,
                        is_unit_ownership INTEGER NOT NULL DEFAULT 0,
                        remarks TEXT NOT NULL DEFAULT '',
                        FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS rent_parking_pictures (
                        picture_id TEXT NOT NULL PRIMARY KEY,
                        property_id TEXT NOT NULL,
                        filename TEXT NOT NULL DEFAULT '',
                        type TEXT NOT NULL DEFAULT '',
                        description TEXT NOT NULL DEFAULT '',
                        is_main INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (property_id) REFERENCES rent_parkings(property_id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS rent_parking_pdfs (
                        pdf_id TEXT NOT NULL PRIMARY KEY,
                        property_id TEXT NOT NULL,
                        filename TEXT NOT NULL DEFAULT '',
                        thumbnail_filename TEXT NOT NULL DEFAULT '',
                        type TEXT NOT NULL DEFAULT '',
                        description TEXT NOT NULL DEFAULT '',
                        is_main INTEGER NOT NULL DEFAULT 0,
                        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        FOREIGN KEY (property_id) REFERENCES rent_parkings(property_id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS rent_parking_listings (
                        listing_id TEXT NOT NULL PRIMARY KEY,
                        property_id TEXT NOT NULL,
                        is_property_unit_ownership INTEGER NOT NULL DEFAULT 0,
                        name TEXT NOT NULL DEFAULT '',
                        fudousan_id_additional_code TEXT NOT NULL DEFAULT '',
                        remarks TEXT NOT NULL DEFAULT '',
                        chinryou INTEGER NOT NULL DEFAULT 0,
                        security_deposit TEXT NOT NULL DEFAULT '',
                        security_deposit_unit TEXT NOT NULL DEFAULT 'Months',
                        key_money TEXT NOT NULL DEFAULT '',
                        key_money_unit TEXT NOT NULL DEFAULT 'Months',
                        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        UNIQUE (property_id, listing_id),
                        FOREIGN KEY (property_id) REFERENCES rent_parkings(property_id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS rent_parking_listing_pictures (
                        picture_id TEXT NOT NULL PRIMARY KEY,
                        listing_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        filename TEXT NOT NULL DEFAULT '',
                        type TEXT NOT NULL DEFAULT '',
                        description TEXT NOT NULL DEFAULT '',
                        is_main INTEGER NOT NULL DEFAULT 0,
                        FOREIGN KEY (property_id, listing_id) REFERENCES rent_parking_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE TABLE IF NOT EXISTS rent_parking_listing_pdfs (
                        pdf_id TEXT NOT NULL PRIMARY KEY,
                        listing_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        filename TEXT NOT NULL DEFAULT '',
                        thumbnail_filename TEXT NOT NULL DEFAULT '',
                        type TEXT NOT NULL DEFAULT '',
                        description TEXT NOT NULL DEFAULT '',
                        is_main INTEGER NOT NULL DEFAULT 0,
                        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        FOREIGN KEY (property_id, listing_id) REFERENCES rent_parking_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_rent_parking_listings_property_id ON rent_parking_listings(property_id);
                    CREATE INDEX IF NOT EXISTS ix_rent_parking_pictures_property_id ON rent_parking_pictures(property_id);
                    CREATE INDEX IF NOT EXISTS ix_rent_parking_pdfs_property_id ON rent_parking_pdfs(property_id);
                    CREATE INDEX IF NOT EXISTS ix_rent_parking_listing_pictures_listing_id ON rent_parking_listing_pictures(property_id, listing_id);
                    CREATE INDEX IF NOT EXISTS ix_rent_parking_listing_pdfs_listing_id ON rent_parking_listing_pdfs(property_id, listing_id);
                    """;
                tableCmd.ExecuteNonQuery();

                #endregion

                #region == Rent Commercial ==

                tableCmd.CommandText = """
    CREATE TABLE IF NOT EXISTS rent_commercials (
        property_id TEXT NOT NULL PRIMARY KEY,
        commercial_kind TEXT NOT NULL DEFAULT '',
        is_unit_ownership INTEGER NOT NULL DEFAULT 0,
        property_structure TEXT NOT NULL DEFAULT '',
        floor_count_above_ground INTEGER NOT NULL DEFAULT 0,
        floor_count_basement INTEGER NOT NULL DEFAULT 0,
        total_floor_area TEXT NOT NULL DEFAULT '0',
        built_year_month TEXT NOT NULL DEFAULT '',
        seismic_standard TEXT NOT NULL DEFAULT 'Unspecified',
        refurbished_year_month TEXT NOT NULL DEFAULT '',
        refurbishment_details TEXT NOT NULL DEFAULT '',
        remarks TEXT NOT NULL DEFAULT '',
        passenger_elevator_availability INTEGER NOT NULL DEFAULT 0,
        passenger_elevator_count INTEGER,
        freight_elevator_availability INTEGER NOT NULL DEFAULT 0,
        freight_elevator_details TEXT NOT NULL DEFAULT '',
        loading_area_availability INTEGER NOT NULL DEFAULT 0,
        loading_area_details TEXT NOT NULL DEFAULT '',
        security_availability INTEGER NOT NULL DEFAULT 0,
        security_mechanical INTEGER NOT NULL DEFAULT 0,
        security_staffed INTEGER NOT NULL DEFAULT 0,
        security_autolock INTEGER NOT NULL DEFAULT 0,
        security_camera INTEGER NOT NULL DEFAULT 0,
        security_other INTEGER NOT NULL DEFAULT 0,
        security_details TEXT NOT NULL DEFAULT '',
        electricity_availability INTEGER NOT NULL DEFAULT 0,
        electricity_details TEXT NOT NULL DEFAULT '',
        gas_availability INTEGER NOT NULL DEFAULT 0,
        gas_type INTEGER NOT NULL DEFAULT 0,
        gas_details TEXT NOT NULL DEFAULT '',
        water_availability INTEGER NOT NULL DEFAULT 0,
        water_type INTEGER NOT NULL DEFAULT 0,
        water_details TEXT NOT NULL DEFAULT '',
        sewerage_type INTEGER NOT NULL DEFAULT 0,
        sewerage_details TEXT NOT NULL DEFAULT '',
        internet_availability INTEGER NOT NULL DEFAULT 0,
        fiber_availability INTEGER NOT NULL DEFAULT 0,
        internet_details TEXT NOT NULL DEFAULT '',
        fire_safety_availability INTEGER NOT NULL DEFAULT 0,
        fire_safety_details TEXT NOT NULL DEFAULT '',
        parking_availability INTEGER NOT NULL DEFAULT 0,
        parking_vacancy INTEGER NOT NULL DEFAULT 0,
        parking_spaces INTEGER,
        parking_monthly_fee TEXT,
        parking_tax INTEGER NOT NULL DEFAULT 0,
        parking_free INTEGER NOT NULL DEFAULT 0,
        parking_details TEXT NOT NULL DEFAULT '',
        management_type INTEGER NOT NULL DEFAULT 0,
        management_maintenance INTEGER NOT NULL DEFAULT 0,
        management_tenant INTEGER NOT NULL DEFAULT 0,
        management_payment INTEGER NOT NULL DEFAULT 0,
        management_other INTEGER NOT NULL DEFAULT 0,
        management_company_remarks TEXT NOT NULL DEFAULT '',
        management_external_name TEXT NOT NULL DEFAULT '',
        management_external_contact TEXT NOT NULL DEFAULT '',
        management_external_remarks TEXT NOT NULL DEFAULT '',
        management_lessor_remarks TEXT NOT NULL DEFAULT '',
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id)
            REFERENCES properties(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS rent_commercial_units (
        listing_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL DEFAULT '',
        is_property_unit_ownership INTEGER NOT NULL DEFAULT 0,
        name TEXT NOT NULL DEFAULT '',
    
        fudousan_id_additional_code TEXT NOT NULL DEFAULT '',

        chinryou INTEGER,
        rent_tax TEXT NOT NULL DEFAULT 'Unconfirmed',
        kyoueki_fee INTEGER,
        management_fee_tax TEXT NOT NULL DEFAULT 'Unconfirmed',
        shikikin TEXT,
        shikikin_unit TEXT NOT NULL DEFAULT 'Months',
        guarantee_deposit TEXT,
        guarantee_deposit_unit TEXT NOT NULL DEFAULT 'Months',
        reikin TEXT,
        reikin_unit TEXT NOT NULL DEFAULT 'Months',
        rights_money TEXT,
        rights_money_unit TEXT NOT NULL DEFAULT 'Months',
        deposit_deduction TEXT,
        deposit_deduction_unit TEXT NOT NULL DEFAULT 'Months',
        renewal_fee TEXT,
        renewal_fee_unit TEXT NOT NULL DEFAULT 'Months',
        recontract_fee TEXT,
        recontract_fee_unit TEXT NOT NULL DEFAULT 'Yen',
        contract_type TEXT NOT NULL DEFAULT 'Unspecified',
        contract_period_years TEXT,
        guarantor_company TEXT NOT NULL DEFAULT '',
        insurance TEXT NOT NULL DEFAULT '',
        other_fees TEXT NOT NULL DEFAULT '',
        contract_conditions TEXT NOT NULL DEFAULT '',
        contract_remarks TEXT NOT NULL DEFAULT '',
        handling_type TEXT NOT NULL DEFAULT 'Unspecified',
        transaction_type TEXT NOT NULL DEFAULT 'Unspecified',
        lessor_commission INTEGER,
        lessor_commission_unit TEXT NOT NULL DEFAULT 'Percent',
        lessee_commission INTEGER,
        lessee_commission_unit TEXT NOT NULL DEFAULT 'Percent',
        listing_broker_commission INTEGER,
        listing_broker_commission_unit TEXT NOT NULL DEFAULT 'Percent',
        tenant_broker_commission INTEGER,
        tenant_broker_commission_unit TEXT NOT NULL DEFAULT 'Percent',
        transaction_remarks TEXT NOT NULL DEFAULT '',
        air_conditioning INTEGER NOT NULL DEFAULT 0,
        private_toilet INTEGER NOT NULL DEFAULT 0,
        hot_water INTEGER NOT NULL DEFAULT 0,
        kitchen INTEGER NOT NULL DEFAULT 0,
        ventilation INTEGER NOT NULL DEFAULT 0,
        unit_internet INTEGER NOT NULL DEFAULT 0,
        equipment_details TEXT NOT NULL DEFAULT '',
        unit_condition TEXT NOT NULL DEFAULT 'Unspecified',
        fixture_transfer TEXT NOT NULL DEFAULT 'Unconfirmed',
        permits_heavy_food INTEGER NOT NULL DEFAULT 0,
        permits_light_food INTEGER NOT NULL DEFAULT 0,
        permits_retail INTEGER NOT NULL DEFAULT 0,
        permits_services INTEGER NOT NULL DEFAULT 0,
        permits_office INTEGER NOT NULL DEFAULT 0,
        permits_other INTEGER NOT NULL DEFAULT 0,
        permits_izakaya INTEGER NOT NULL DEFAULT 0,
        permits_japanese_restaurant INTEGER NOT NULL DEFAULT 0,
        permits_yakitori INTEGER NOT NULL DEFAULT 0,
        permits_yakiniku INTEGER NOT NULL DEFAULT 0,
        permits_chinese_restaurant INTEGER NOT NULL DEFAULT 0,
        permits_ramen INTEGER NOT NULL DEFAULT 0,
        permits_cafe INTEGER NOT NULL DEFAULT 0,
        permits_bar INTEGER NOT NULL DEFAULT 0,
        permits_takeout INTEGER NOT NULL DEFAULT 0,
        permits_beauty_salon INTEGER NOT NULL DEFAULT 0,
        permits_clinic INTEGER NOT NULL DEFAULT 0,
        permits_school INTEGER NOT NULL DEFAULT 0,
        permitted_business_details TEXT NOT NULL DEFAULT '',
        facilities_remarks TEXT NOT NULL DEFAULT '',
        is_street_front INTEGER NOT NULL DEFAULT 0,
        is_corner_space INTEGER NOT NULL DEFAULT 0,
        fixture_transfer_price_yen INTEGER,
        fixture_transfer_details TEXT NOT NULL DEFAULT '',
        air_conditioning_type TEXT NOT NULL DEFAULT 'Unspecified',
        has_24_hour_access INTEGER NOT NULL DEFAULT 0,
        has_separate_restrooms INTEGER NOT NULL DEFAULT 0,
        has_washlet INTEGER NOT NULL DEFAULT 0,
        is_single_tenant_floor INTEGER NOT NULL DEFAULT 0,
        parking_arrangement TEXT NOT NULL DEFAULT 'Unspecified',
        parking_monthly_fee_yen INTEGER,
        parking_vehicle_restrictions TEXT NOT NULL DEFAULT '',
        floor_ground TEXT NOT NULL DEFAULT 'AboveGround',
        floor_number INTEGER,
        floor_area INTEGER,
        usage TEXT NOT NULL DEFAULT 'Unspecified',
        use_details TEXT NOT NULL DEFAULT '',
        availability_status TEXT NOT NULL DEFAULT 'Unspecified',
        is_available_for_rent INTEGER NOT NULL DEFAULT 0,
        current_status_checked_at TEXT NOT NULL DEFAULT '',
        availability_month TEXT NOT NULL DEFAULT 'Unspecified',
        availability_period TEXT NOT NULL DEFAULT 'Unspecified',
        is_available_immediately INTEGER NOT NULL DEFAULT 0,
        business_hours TEXT NOT NULL DEFAULT '',
        other_conditions TEXT NOT NULL DEFAULT '',
        remarks TEXT NOT NULL DEFAULT '',
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        UNIQUE (property_id, listing_id),
        FOREIGN KEY (property_id)
            REFERENCES rent_commercials(property_id)
            ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS
        ix_rent_commercial_units_property_id
        ON rent_commercial_units(property_id);

    CREATE TABLE IF NOT EXISTS rent_commercial_listing_additional_charges (
        additional_charge_id TEXT NOT NULL PRIMARY KEY,
        listing_id TEXT NOT NULL,
        property_id TEXT NOT NULL,
        name TEXT NOT NULL,
        amount_yen INTEGER,
        frequency TEXT NOT NULL,
        sort_order INTEGER NOT NULL DEFAULT 0,
        FOREIGN KEY (property_id, listing_id) REFERENCES rent_commercial_units(property_id, listing_id) ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS ix_rent_commercial_listing_charges_listing_id
        ON rent_commercial_listing_additional_charges(property_id, listing_id, sort_order);

    CREATE TABLE IF NOT EXISTS rent_commercial_listing_pictures (
        picture_id TEXT NOT NULL PRIMARY KEY,
        listing_id TEXT NOT NULL,
        property_id TEXT NOT NULL,
        filename TEXT NOT NULL,
        type TEXT NOT NULL,
        description TEXT NOT NULL,
        is_main INTEGER NOT NULL DEFAULT 0,
        FOREIGN KEY (listing_id) REFERENCES rent_commercial_units(listing_id) ON DELETE CASCADE,
        FOREIGN KEY (property_id) REFERENCES rent_commercials(property_id) ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS ix_rent_commercial_listing_pictures_listing_id
        ON rent_commercial_listing_pictures(listing_id);

    CREATE TABLE IF NOT EXISTS rent_commercial_listing_pdfs (
        pdf_id TEXT NOT NULL PRIMARY KEY,
        listing_id TEXT NOT NULL,
        property_id TEXT NOT NULL,
        filename TEXT NOT NULL,
        thumbnail_filename TEXT NOT NULL,
        type TEXT NOT NULL,
        description TEXT NOT NULL,
        is_main INTEGER NOT NULL DEFAULT 0,
        FOREIGN KEY (listing_id) REFERENCES rent_commercial_units(listing_id) ON DELETE CASCADE,
        FOREIGN KEY (property_id) REFERENCES rent_commercials(property_id) ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS ix_rent_commercial_listing_pdfs_listing_id
        ON rent_commercial_listing_pdfs(listing_id);

    CREATE TABLE IF NOT EXISTS rent_commercial_pictures (
        picture_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL,
        filename TEXT NOT NULL,
        type TEXT NOT NULL,
        description TEXT NOT NULL,
        is_main INTEGER NOT NULL DEFAULT 0,
        FOREIGN KEY (property_id) REFERENCES rent_commercials(property_id) ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS rent_commercial_pdfs (
        pdf_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL,
        filename TEXT NOT NULL,
        thumbnail_filename TEXT NOT NULL,
        type TEXT NOT NULL,
        description TEXT NOT NULL,
        is_main INTEGER NOT NULL DEFAULT 0,
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id) REFERENCES rent_commercials(property_id) ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS ix_rent_commercial_pictures_property_id
        ON rent_commercial_pictures(property_id);

    CREATE INDEX IF NOT EXISTS ix_rent_commercial_pdfs_property_id
        ON rent_commercial_pdfs(property_id);
    """;

                tableCmd.ExecuteNonQuery();

                #endregion

                #region == Rent Lessor ==

                tableCmd.CommandText = "CREATE TABLE IF NOT EXISTS rent_lessors (" +
                    "lessor_id TEXT NOT NULL PRIMARY KEY," +
                    "name TEXT NOT NULL DEFAULT ''," +
                    "person_kind TEXT NOT NULL DEFAULT ''," +
                    "name_last TEXT NOT NULL DEFAULT ''," +
                    "name_first TEXT NOT NULL DEFAULT ''," +
                    "name_company TEXT NOT NULL DEFAULT ''," +
                    "name_company_type TEXT NOT NULL DEFAULT ''," +
                    "name_company_type_position INTEGER NOT NULL DEFAULT 0," +

                    "phone_number TEXT NOT NULL DEFAULT ''," +
                    "mobile_phone_number TEXT NOT NULL DEFAULT ''," +
                    "contact_name TEXT NOT NULL DEFAULT ''," +
                    "location_postal_code TEXT NOT NULL DEFAULT ''," +
                    "location_full TEXT NOT NULL DEFAULT ''," +
                    "location_machiaza_id TEXT NOT NULL DEFAULT ''," +
                    "location_prefecture TEXT NOT NULL DEFAULT ''," +
                    "location_county TEXT NOT NULL DEFAULT ''," +
                    "location_city TEXT NOT NULL DEFAULT ''," +
                    "location_ward TEXT NOT NULL DEFAULT ''," +
                    "location_oaza TEXT NOT NULL DEFAULT ''," +
                    "location_choume TEXT NOT NULL DEFAULT ''," +
                    "location_edaban TEXT NOT NULL DEFAULT ''," +
                    "remarks TEXT NOT NULL DEFAULT ''," +

                    "updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))," +
                    "created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))" + // Last column, no comma
                    ")";
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = """
                    CREATE TABLE IF NOT EXISTS rent_lessors_properties (
                        lessor_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        PRIMARY KEY (lessor_id, property_id),
                        FOREIGN KEY (lessor_id) REFERENCES rent_lessors(lessor_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_rent_lessors_properties_property_id
                        ON rent_lessors_properties(property_id);

                    CREATE TABLE IF NOT EXISTS rent_lessors_residential_listings (
                        lessor_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (lessor_id, property_id, listing_id),
                        FOREIGN KEY (lessor_id) REFERENCES rent_lessors(lessor_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_residential_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_rent_lessors_residential_listings_property_id
                        ON rent_lessors_residential_listings(property_id);

                    CREATE TABLE IF NOT EXISTS rent_lessors_commercial_listings (
                        lessor_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (lessor_id, property_id, listing_id),
                        FOREIGN KEY (lessor_id) REFERENCES rent_lessors(lessor_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_commercial_units(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_rent_lessors_commercial_listings_property_id
                        ON rent_lessors_commercial_listings(property_id);

                    CREATE TABLE IF NOT EXISTS rent_lessors_parking_listings (
                        lessor_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (lessor_id, property_id, listing_id),
                        FOREIGN KEY (lessor_id) REFERENCES rent_lessors(lessor_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_parking_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_rent_lessors_parking_listings_property_id
                        ON rent_lessors_parking_listings(property_id);
                    """;
                tableCmd.ExecuteNonQuery();

                #endregion

                #region == Sale Residentials ==

                // Sale tables
                tableCmd.CommandText = """
    CREATE TABLE IF NOT EXISTS sale_residentials (
        property_id TEXT NOT NULL PRIMARY KEY,
        property_kind TEXT NOT NULL DEFAULT '',
        is_unit_ownership INTEGER NOT NULL DEFAULT 0,
        property_structure TEXT NOT NULL DEFAULT '',
        floor_count_above_ground INTEGER NOT NULL DEFAULT 0,
        floor_count_basement INTEGER NOT NULL DEFAULT 0,
        total_unit_count INTEGER NOT NULL DEFAULT 0,
        built_year_month TEXT NOT NULL,
        fudousan_id TEXT NOT NULL,
        fudousan_id_additional_code TEXT NOT NULL,
        remarks TEXT NOT NULL DEFAULT '',
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id)
            REFERENCES properties(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS sale_residential_pictures (
        picture_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL DEFAULT '',
        filename TEXT NOT NULL DEFAULT '',
        type TEXT NOT NULL DEFAULT '',
        description TEXT NOT NULL DEFAULT '',
        is_main INTEGER NOT NULL DEFAULT 0,
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id)
            REFERENCES sale_residentials(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS sale_residential_pdfs (
        pdf_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL DEFAULT '',
        filename TEXT NOT NULL DEFAULT '',
        thumbnail_filename TEXT NOT NULL DEFAULT '',
        type TEXT NOT NULL DEFAULT '',
        description TEXT NOT NULL DEFAULT '',
        is_main INTEGER NOT NULL DEFAULT 0,
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id)
            REFERENCES sale_residentials(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS sale_residential_units (
        listing_id TEXT NOT NULL PRIMARY KEY,
        property_id TEXT NOT NULL DEFAULT '',
        is_property_unit_ownership INTEGER NOT NULL DEFAULT 0,
        name TEXT NOT NULL DEFAULT '',
        sale_price NUMERIC NOT NULL DEFAULT 0,
        management_fee NUMERIC NOT NULL DEFAULT 0,
        repair_reserve_fund NUMERIC NOT NULL DEFAULT 0,
        ownership_type TEXT NOT NULL DEFAULT '',
        occupancy_status TEXT NOT NULL DEFAULT '',
        delivery_timing TEXT NOT NULL DEFAULT '',
        remarks TEXT NOT NULL DEFAULT '',
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (property_id)
            REFERENCES sale_residentials(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS sale_residential_unit_pictures (
        picture_id TEXT NOT NULL PRIMARY KEY,
        listing_id TEXT NOT NULL DEFAULT '',
        property_id TEXT NOT NULL DEFAULT '',
        filename TEXT NOT NULL DEFAULT '',
        type TEXT NOT NULL DEFAULT '',
        description TEXT NOT NULL DEFAULT '',
        is_main INTEGER NOT NULL DEFAULT 0,
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (listing_id)
            REFERENCES sale_residential_units(listing_id)
            ON DELETE CASCADE,
        FOREIGN KEY (property_id)
            REFERENCES sale_residentials(property_id)
            ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS sale_residential_unit_pdfs (
        pdf_id TEXT NOT NULL PRIMARY KEY,
        listing_id TEXT NOT NULL DEFAULT '',
        property_id TEXT NOT NULL DEFAULT '',
        filename TEXT NOT NULL DEFAULT '',
        thumbnail_filename TEXT NOT NULL DEFAULT '',
        type TEXT NOT NULL DEFAULT '',
        description TEXT NOT NULL DEFAULT '',
        is_main INTEGER NOT NULL DEFAULT 0,
        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
        FOREIGN KEY (listing_id)
            REFERENCES sale_residential_units(listing_id)
            ON DELETE CASCADE,
        FOREIGN KEY (property_id)
            REFERENCES sale_residentials(property_id)
            ON DELETE CASCADE
    );

    CREATE INDEX IF NOT EXISTS ix_sale_residential_units_property_id
        ON sale_residential_units(property_id);

    CREATE INDEX IF NOT EXISTS ix_sale_residential_pictures_property_id
        ON sale_residential_pictures(property_id);

    CREATE INDEX IF NOT EXISTS ix_sale_residential_pdfs_property_id
        ON sale_residential_pdfs(property_id);
    """;

                tableCmd.ExecuteNonQuery();

                #endregion

                #region == Broker ==

                tableCmd.CommandText = """
                    CREATE TABLE IF NOT EXISTS brokers (
                        broker_id TEXT NOT NULL PRIMARY KEY,
                        name TEXT NOT NULL DEFAULT '',
                        person_kind TEXT NOT NULL,
                        name_last TEXT NOT NULL DEFAULT '',
                        name_first TEXT NOT NULL DEFAULT '',
                        name_company TEXT NOT NULL DEFAULT '',
                        name_company_type TEXT NOT NULL DEFAULT '',
                        name_company_type_position INTEGER NOT NULL DEFAULT 0,
                        phone_number TEXT NOT NULL DEFAULT '',
                        mobile_phone_number TEXT NOT NULL DEFAULT '',
                        contact_name TEXT NOT NULL DEFAULT '',
                        location_postal_code TEXT NOT NULL DEFAULT '',
                        location_full TEXT NOT NULL DEFAULT '',
                        location_machiaza_id TEXT NOT NULL DEFAULT '',
                        location_prefecture TEXT NOT NULL DEFAULT '',
                        location_county TEXT NOT NULL DEFAULT '',
                        location_city TEXT NOT NULL DEFAULT '',
                        location_ward TEXT NOT NULL DEFAULT '',
                        location_oaza TEXT NOT NULL DEFAULT '',
                        location_choume TEXT NOT NULL DEFAULT '',
                        location_edaban TEXT NOT NULL DEFAULT '',
                        remarks TEXT NOT NULL DEFAULT '',
                        updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc')),
                        created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'))
                    );
                    """;
                tableCmd.ExecuteNonQuery();

                tableCmd.CommandText = """
                    CREATE TABLE IF NOT EXISTS brokers_properties (
                        broker_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        PRIMARY KEY (broker_id, property_id),
                        FOREIGN KEY (broker_id) REFERENCES brokers(broker_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id) REFERENCES properties(property_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_brokers_properties_property_id
                        ON brokers_properties(property_id);

                    CREATE TABLE IF NOT EXISTS brokers_residential_listings (
                        broker_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (broker_id, property_id, listing_id),
                        FOREIGN KEY (broker_id) REFERENCES brokers(broker_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_residential_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_brokers_residential_listings_property_id
                        ON brokers_residential_listings(property_id);

                    CREATE TABLE IF NOT EXISTS brokers_commercial_listings (
                        broker_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (broker_id, property_id, listing_id),
                        FOREIGN KEY (broker_id) REFERENCES brokers(broker_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_commercial_units(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_brokers_commercial_listings_property_id
                        ON brokers_commercial_listings(property_id);

                    CREATE TABLE IF NOT EXISTS brokers_parking_listings (
                        broker_id TEXT NOT NULL,
                        property_id TEXT NOT NULL,
                        property_context_type TEXT NOT NULL DEFAULT '',
                        listing_id TEXT NOT NULL,
                        PRIMARY KEY (broker_id, property_id, listing_id),
                        FOREIGN KEY (broker_id) REFERENCES brokers(broker_id) ON DELETE CASCADE,
                        FOREIGN KEY (property_id, listing_id)
                            REFERENCES rent_parking_listings(property_id, listing_id) ON DELETE CASCADE
                    );

                    CREATE INDEX IF NOT EXISTS ix_brokers_parking_listings_property_id
                        ON brokers_parking_listings(property_id);
                    """;

                tableCmd.ExecuteNonQuery();

                #endregion


                // 
                AddColumnsIfNotExist(connection);

                tableCmd.Transaction.Commit();
            }

            catch (Exception ex)
            {
                tableCmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "transaction.Commit", "Failed to initialize database tables. Transaction.Rollback()", nameof(InitializeDatabase));
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open", "Failed to Connect to a SQLite database file", nameof(InitializeDatabase));
        }

        return res;
    }

    private static void AddColumnsIfNotExist(SqliteConnection conn)
    {
        _ = conn; // Just to avoid the warning. The code below is commented out for now, but it may be useful in the future if we need to add columns to existing tables.
        //var cmd = conn.CreateCommand();
        //bool exists = false;

        #region == add to properties ==
        /*
        cmd.CommandText = "PRAGMA table_info(properties);";
        
        using (var reader = cmd.ExecuteReader())
        {
            // created_at
            while (reader.Read())
            {
                if (reader.GetString(1) == "created_at")
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE properties ADD COLUMN created_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'));";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN created_at @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }

        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "updated_at")
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE properties ADD COLUMN updated_at TEXT NOT NULL DEFAULT (DATETIME('now', 'utc'));";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN updated_at @InitializeDatabase: " + ex.Message);
                }
            }
            reader.Close();
        }
        */
        #endregion

        #region == add to rent_residentials ==
        /*
        cmd.CommandText = "PRAGMA table_info(rent_residentials);";
        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "updated_at")
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residentials ADD COLUMN updated_at TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN updated_at @InitializeDatabase: " + ex.Message);
                }
            }
            reader.Close();
        }
        */
        #endregion

        #region == add to rent_residential_listings ==
        /*
        cmd.CommandText = "PRAGMA table_info(rent_residential_listings);";
        
        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "chinryou")
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_listings ADD COLUMN chinryou INTEGER NOT NULL DEFAULT 0;";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN chinryou @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }

        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "created_at")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_listings ADD COLUMN created_at TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN created_at @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }

        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "updated_at")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_listings ADD COLUMN updated_at TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN updated_at @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }
        */
        #endregion

        #region == add to rent_residential_pdfs ==
        /*
        cmd.CommandText = "PRAGMA table_info(rent_residential_pdfs);";
        using (var reader = cmd.ExecuteReader())
        {
            exists = false;

            while (reader.Read())
            {
                if (reader.GetString(1) == "created_at")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_pdfs ADD COLUMN created_at TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN created_at @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }

        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "updated_at")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_pdfs ADD COLUMN updated_at TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN updated_at @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }

        using (var reader = cmd.ExecuteReader())
        {
            exists = false;
            while (reader.Read())
            {
                if (reader.GetString(1) == "type")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_pdfs ADD COLUMN type TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN type @InitializeDatabase: " + ex.Message);
                }
            }

            reader.Close();
        }
        */
        #endregion

        #region == add to rent_residential_listing_pictures ==
        /*
        cmd.CommandText = "PRAGMA table_info(rent_residential_listing_pictures);";
        exists = false;
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                if (reader.GetString(1) == "listing_id")
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                var altcmd = conn.CreateCommand();

                try
                {
                    altcmd.CommandText = "ALTER TABLE rent_residential_listing_pictures ADD COLUMN listing_id TEXT NOT NULL DEFAULT '';";
                    altcmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    Debug.WriteLine("SqliteException on ADD COLUMN listing_id @InitializeDatabase: " + ex.Message);
                }
            }
            reader.Close();
        }
        */
        #endregion
    }

    #endregion

}
