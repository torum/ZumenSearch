using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.ValueObjects;
using CommissionUnit = ZumenSearch.Domain.Entities.Rent.Commercials.ListingCommissionUnitType;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Rent Commercial Listing ==

    ResultWrapper IRentCommercialListingRepository.Upsert(string propertyId, ZumenSearch.Domain.Entities.Rent.Commercials.Listing listing) => UpsertRentCommercialListing(propertyId, listing);

    ListingSearchResultWrapper IRentCommercialListingRepository.Search(RentCommercialListingSearchCriteria criteria) => SelectRentCommercialListings(criteria);

    RentCommercialListingResultWrapper IRentCommercialListingRepository.SelectById(string propertyId, string listingId, bool duplicate) => SelectRentCommercialListingById(propertyId, listingId, duplicate);

    ResultWrapper IRentCommercialListingRepository.Delete(string listingId) => DeleteRentCommercialListing(listingId);

    private static int DoUpsertRentCommercialListing(SqliteCommand cmd, string propertyId, ZumenSearch.Domain.Entities.Rent.Commercials.Listing listing)
    {
        if (string.IsNullOrWhiteSpace(propertyId) || string.IsNullOrWhiteSpace(listing.Id) || !string.Equals(listing.PropertyId, propertyId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Commercial listing property ID does not match the supplied property ID.");
        }

        cmd.CommandText = """
            INSERT INTO rent_commercial_units (
                listing_id, property_id, is_property_unit_ownership, name, fudousan_id_additional_code,
                floor_area, floor_ground, floor_number, usage, use_details, availability_status,
                is_available_for_rent, availability_month, availability_period,
                is_available_immediately, current_status_checked_at, remarks, chinryou, rent_tax,
                kyoueki_fee, management_fee_tax, shikikin, shikikin_unit, guarantee_deposit, guarantee_deposit_unit,
                reikin, reikin_unit, rights_money, rights_money_unit, deposit_deduction, deposit_deduction_unit,
                contract_type, contract_period_years, renewal_fee, renewal_fee_unit, recontract_fee, recontract_fee_unit,
                guarantor_company, insurance, other_fees, contract_conditions, contract_remarks,
                handling_type, transaction_type, lessor_commission, lessor_commission_unit,
                lessee_commission, lessee_commission_unit, listing_broker_commission, listing_broker_commission_unit,
                tenant_broker_commission, tenant_broker_commission_unit, transaction_remarks,
                air_conditioning, private_toilet, hot_water, kitchen, ventilation, unit_internet, equipment_details,
                unit_condition, fixture_transfer, business_hours, other_conditions,
                permits_heavy_food, permits_light_food, permits_retail, permits_services, permits_office, permits_other,
                permits_izakaya, permits_japanese_restaurant, permits_yakitori, permits_yakiniku, permits_chinese_restaurant,
                permits_ramen, permits_cafe, permits_bar, permits_takeout, permits_beauty_salon, permits_clinic, permits_school,
                permitted_business_details, facilities_remarks, is_street_front, is_corner_space, fixture_transfer_price_yen,
                fixture_transfer_details, air_conditioning_type, has_24_hour_access, has_separate_restrooms, has_washlet,
                is_single_tenant_floor, parking_arrangement, parking_monthly_fee_yen, parking_vehicle_restrictions, updated_at)
            VALUES (
                @listingId, @propertyId, @isUnitOwnership, @name, @fudousanIdAdditionalCode,
                @floorArea, @floorGround, @floorNumber, @usage, @useDetails, @availabilityStatus,
                @isAvailableForRent, @availabilityMonth, @availabilityPeriod,
                @isAvailableImmediately, @currentStatusCheckedAt, @remarks, @chinryou, @rentTax,
                @managementFee, @managementFeeTax, @securityDeposit, @securityDepositUnit, @guaranteeDeposit, @guaranteeDepositUnit,
                @keyMoney, @keyMoneyUnit, @rightsMoney, @rightsMoneyUnit, @depositDeduction, @depositDeductionUnit,
                @contractType, @contractPeriodYears, @renewalFee, @renewalFeeUnit, @recontractFee, @recontractFeeUnit,
                @guarantorCompany, @insurance, @otherFees, @contractConditions, @contractRemarks,
                @handlingType, @transactionType, @lessorCommission, @lessorCommissionUnit,
                @lesseeCommission, @lesseeCommissionUnit, @listingBrokerCommission, @listingBrokerCommissionUnit,
                @tenantBrokerCommission, @tenantBrokerCommissionUnit, @transactionRemarks,
                @airConditioning, @privateToilet, @hotWater, @kitchen, @ventilation, @unitInternet, @equipmentDetails,
                @unitCondition, @fixtureTransfer, @businessHoursRestrictions, @useConditions,
                @permitsHeavyFood, @permitsLightFood, @permitsRetail, @permitsServices, @permitsOffice, @permitsOther,
                @permitsIzakaya, @permitsJapaneseRestaurant, @permitsYakitori, @permitsYakiniku, @permitsChineseRestaurant,
                @permitsRamen, @permitsCafe, @permitsBar, @permitsTakeout, @permitsBeautySalon, @permitsClinic, @permitsSchool,
                @permittedBusinessDetails, @facilitiesRemarks, @isStreetFront, @isCornerSpace, @fixtureTransferPriceYen,
                @fixtureTransferDetails, @airConditioningType, @has24HourAccess, @hasSeparateRestrooms, @hasWashlet,
                @isSingleTenantFloor, @parkingArrangement, @parkingMonthlyFeeYen, @parkingVehicleRestrictions, @updatedAt)
            ON CONFLICT(listing_id) DO UPDATE SET
                is_property_unit_ownership = @isUnitOwnership,
                name = @name,
                fudousan_id_additional_code = @fudousanIdAdditionalCode,
                floor_area = @floorArea,
                floor_ground = @floorGround,
                floor_number = @floorNumber,
                usage = @usage,
                use_details = @useDetails,
                availability_status = @availabilityStatus,
                is_available_for_rent = @isAvailableForRent,
                availability_month = @availabilityMonth,
                availability_period = @availabilityPeriod,
                is_available_immediately = @isAvailableImmediately,
                current_status_checked_at = @currentStatusCheckedAt,
                remarks = @remarks,
                chinryou = @chinryou,
                rent_tax = @rentTax,
                kyoueki_fee = @managementFee,
                management_fee_tax = @managementFeeTax,
                shikikin = @securityDeposit,
                shikikin_unit = @securityDepositUnit,
                guarantee_deposit = @guaranteeDeposit,
                guarantee_deposit_unit = @guaranteeDepositUnit,
                reikin = @keyMoney,
                reikin_unit = @keyMoneyUnit,
                rights_money = @rightsMoney,
                rights_money_unit = @rightsMoneyUnit,
                deposit_deduction = @depositDeduction,
                deposit_deduction_unit = @depositDeductionUnit,
                contract_type = @contractType,
                contract_period_years = @contractPeriodYears,
                renewal_fee = @renewalFee,
                renewal_fee_unit = @renewalFeeUnit,
                recontract_fee = @recontractFee,
                recontract_fee_unit = @recontractFeeUnit,
                guarantor_company = @guarantorCompany,
                insurance = @insurance,
                other_fees = @otherFees,
                contract_conditions = @contractConditions,
                contract_remarks = @contractRemarks,
                handling_type = @handlingType,
                transaction_type = @transactionType,
                lessor_commission = @lessorCommission,
                lessor_commission_unit = @lessorCommissionUnit,
                lessee_commission = @lesseeCommission,
                lessee_commission_unit = @lesseeCommissionUnit,
                listing_broker_commission = @listingBrokerCommission,
                listing_broker_commission_unit = @listingBrokerCommissionUnit,
                tenant_broker_commission = @tenantBrokerCommission,
                tenant_broker_commission_unit = @tenantBrokerCommissionUnit,
                transaction_remarks = @transactionRemarks,
                air_conditioning = @airConditioning,
                private_toilet = @privateToilet,
                hot_water = @hotWater,
                kitchen = @kitchen,
                ventilation = @ventilation,
                unit_internet = @unitInternet,
                equipment_details = @equipmentDetails,
                unit_condition = @unitCondition,
                fixture_transfer = @fixtureTransfer,
                business_hours = @businessHoursRestrictions,
                other_conditions = @useConditions,
                permits_heavy_food = @permitsHeavyFood,
                permits_light_food = @permitsLightFood,
                permits_retail = @permitsRetail,
                permits_services = @permitsServices,
                permits_office = @permitsOffice,
                permits_other = @permitsOther,
                permits_izakaya = @permitsIzakaya,
                permits_japanese_restaurant = @permitsJapaneseRestaurant,
                permits_yakitori = @permitsYakitori,
                permits_yakiniku = @permitsYakiniku,
                permits_chinese_restaurant = @permitsChineseRestaurant,
                permits_ramen = @permitsRamen,
                permits_cafe = @permitsCafe,
                permits_bar = @permitsBar,
                permits_takeout = @permitsTakeout,
                permits_beauty_salon = @permitsBeautySalon,
                permits_clinic = @permitsClinic,
                permits_school = @permitsSchool,
                permitted_business_details = @permittedBusinessDetails,
                facilities_remarks = @facilitiesRemarks,
                is_street_front = @isStreetFront,
                is_corner_space = @isCornerSpace,
                fixture_transfer_price_yen = @fixtureTransferPriceYen,
                fixture_transfer_details = @fixtureTransferDetails,
                air_conditioning_type = @airConditioningType,
                has_24_hour_access = @has24HourAccess,
                has_separate_restrooms = @hasSeparateRestrooms,
                has_washlet = @hasWashlet,
                is_single_tenant_floor = @isSingleTenantFloor,
                parking_arrangement = @parkingArrangement,
                parking_monthly_fee_yen = @parkingMonthlyFeeYen,
                parking_vehicle_restrictions = @parkingVehicleRestrictions,
                updated_at = @updatedAt
            WHERE property_id = excluded.property_id;
            """;

        // Clear parameters before setting new ones because this method can be called multiple times in a loop.
        cmd.Parameters.Clear();

        cmd.Parameters.AddWithValue("@listingId", listing.Id);
        cmd.Parameters.AddWithValue("@propertyId", propertyId);
        cmd.Parameters.AddWithValue("@isUnitOwnership", listing.IsPropertyUnitOwnership ? 1 : 0); // bool to int
        cmd.Parameters.AddWithValue("@name", listing.Name);

        cmd.Parameters.AddWithValue("@floorGround", listing.FloorGround.ToString());
        cmd.Parameters.AddWithValue("@floorArea", ListingNumericValue.ToDatabase(listing.FloorArea, ListingNumericValue.MaximumArea, 2, "専有面積"));
        cmd.Parameters.AddWithValue("@floorNumber", (object?)listing.FloorNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@usage", listing.Use.ToString());
        cmd.Parameters.AddWithValue("@useDetails", listing.UseDetails);
        cmd.Parameters.AddWithValue("@availabilityStatus", listing.CurrentStatus.ToString());
        cmd.Parameters.AddWithValue("@isAvailableForRent", listing.IsAvailableForRentNow ? 1 : 0);
        cmd.Parameters.AddWithValue("@availabilityMonth", listing.AvailabilityMonth.ToString());
        cmd.Parameters.AddWithValue("@availabilityPeriod", listing.AvailabilityPeriod.ToString());
        cmd.Parameters.AddWithValue("@isAvailableImmediately", listing.IsAvailableForImmediateMoveIn ? 1 : 0);
        cmd.Parameters.AddWithValue("@currentStatusCheckedAt", listing.OccupancyStatusCheckedAt?.ToString("O", CultureInfo.InvariantCulture) ?? string.Empty);

        cmd.Parameters.AddWithValue("@fudousanIdAdditionalCode", listing.FudousanIdAdditionalCode);
        cmd.Parameters.AddWithValue("@remarks", listing.Remarks);

        cmd.Parameters.AddWithValue("@chinryou", listing.Chinryou is { } rent ? ListingNumericValue.Scale(rent, ListingNumericValue.MaximumYen, 0, "賃料") : DBNull.Value);

        cmd.Parameters.AddWithValue("@rentTax", listing.RentTax.ToString());
        cmd.Parameters.AddWithValue("@managementFee", listing.ManagementFee is { } fee ? ListingNumericValue.Scale(fee, ListingNumericValue.MaximumYen, 0, "管理費") : DBNull.Value);
        cmd.Parameters.AddWithValue("@managementFeeTax", listing.ManagementFeeTax.ToString());
        cmd.Parameters.AddWithValue("@securityDeposit", (object?)listing.SecurityDeposit?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@securityDepositUnit", listing.SecurityDepositUnit.ToString());
        cmd.Parameters.AddWithValue("@guaranteeDeposit", (object?)listing.GuaranteeDeposit?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@guaranteeDepositUnit", listing.GuaranteeDepositUnit.ToString());
        cmd.Parameters.AddWithValue("@keyMoney", (object?)listing.KeyMoney?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@keyMoneyUnit", listing.KeyMoneyUnit.ToString());
        cmd.Parameters.AddWithValue("@rightsMoney", (object?)listing.RightsMoney?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@rightsMoneyUnit", listing.RightsMoneyUnit.ToString());
        cmd.Parameters.AddWithValue("@depositDeduction", (object?)listing.DepositDeduction?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@depositDeductionUnit", listing.DepositDeductionUnit.ToString());
        cmd.Parameters.AddWithValue("@contractType", listing.ContractType.ToString());
        cmd.Parameters.AddWithValue("@contractPeriodYears", (object?)listing.ContractPeriodYears?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@renewalFee", (object?)listing.RenewalFee?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@renewalFeeUnit", listing.RenewalFeeUnit.ToString());
        cmd.Parameters.AddWithValue("@recontractFee", (object?)listing.RecontractFee?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@recontractFeeUnit", listing.RecontractFeeUnit.ToString());
        cmd.Parameters.AddWithValue("@guarantorCompany", listing.GuarantorCompany);
        cmd.Parameters.AddWithValue("@insurance", listing.Insurance);
        cmd.Parameters.AddWithValue("@otherFees", listing.OtherFees);
        cmd.Parameters.AddWithValue("@contractConditions", listing.ContractConditions);
        cmd.Parameters.AddWithValue("@contractRemarks", listing.ContractRemarks);
        cmd.Parameters.AddWithValue("@handlingType", listing.HandlingType.ToString());
        cmd.Parameters.AddWithValue("@transactionType", listing.TransactionType.ToString());
        cmd.Parameters.AddWithValue("@lessorCommission", ListingNumericValue.CommissionToDatabase(listing.LessorCommission, listing.LessorCommissionUnit == CommissionUnit.Percent, "貸主手数料"));
        cmd.Parameters.AddWithValue("@lessorCommissionUnit", listing.LessorCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@lesseeCommission", ListingNumericValue.CommissionToDatabase(listing.LesseeCommission, listing.LesseeCommissionUnit == CommissionUnit.Percent, "借主手数料"));
        cmd.Parameters.AddWithValue("@lesseeCommissionUnit", listing.LesseeCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@listingBrokerCommission", ListingNumericValue.CommissionToDatabase(listing.ListingBrokerCommission, listing.ListingBrokerCommissionUnit == CommissionUnit.Percent, "元付手数料"));
        cmd.Parameters.AddWithValue("@listingBrokerCommissionUnit", listing.ListingBrokerCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@tenantBrokerCommission", ListingNumericValue.CommissionToDatabase(listing.TenantBrokerCommission, listing.TenantBrokerCommissionUnit == CommissionUnit.Percent, "客付け手数料"));
        cmd.Parameters.AddWithValue("@tenantBrokerCommissionUnit", listing.TenantBrokerCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@transactionRemarks", listing.TransactionRemarks);
        cmd.Parameters.AddWithValue("@airConditioning", listing.HasAirConditioning ? 1 : 0);
        cmd.Parameters.AddWithValue("@privateToilet", listing.HasPrivateToilet ? 1 : 0);
        cmd.Parameters.AddWithValue("@hotWater", listing.HasHotWater ? 1 : 0);
        cmd.Parameters.AddWithValue("@kitchen", listing.HasKitchen ? 1 : 0);
        cmd.Parameters.AddWithValue("@ventilation", listing.HasVentilation ? 1 : 0);
        cmd.Parameters.AddWithValue("@unitInternet", listing.HasInternet ? 1 : 0);
        cmd.Parameters.AddWithValue("@equipmentDetails", listing.EquipmentDetails);
        cmd.Parameters.AddWithValue("@unitCondition", listing.UnitCondition.ToString());
        cmd.Parameters.AddWithValue("@fixtureTransfer", listing.FixtureTransfer.ToString());
        cmd.Parameters.AddWithValue("@businessHoursRestrictions", listing.BusinessHoursRestrictions);
        cmd.Parameters.AddWithValue("@useConditions", listing.UseConditions);
        cmd.Parameters.AddWithValue("@permitsHeavyFood", listing.PermitsHeavyFoodService ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsLightFood", listing.PermitsLightFoodService ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsRetail", listing.PermitsRetail ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsServices", listing.PermitsServices ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsOffice", listing.PermitsOffice ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsOther", listing.PermitsOther ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsIzakaya", listing.PermitsIzakaya ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsJapaneseRestaurant", listing.PermitsJapaneseRestaurant ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsYakitori", listing.PermitsYakitori ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsYakiniku", listing.PermitsYakiniku ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsChineseRestaurant", listing.PermitsChineseRestaurant ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsRamen", listing.PermitsRamen ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsCafe", listing.PermitsCafe ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsBar", listing.PermitsBar ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsTakeout", listing.PermitsTakeout ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsBeautySalon", listing.PermitsBeautySalon ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsClinic", listing.PermitsClinic ? 1 : 0);
        cmd.Parameters.AddWithValue("@permitsSchool", listing.PermitsSchool ? 1 : 0);
        cmd.Parameters.AddWithValue("@permittedBusinessDetails", listing.PermittedBusinessDetails);
        cmd.Parameters.AddWithValue("@facilitiesRemarks", listing.FacilitiesRemarks);
        cmd.Parameters.AddWithValue("@isStreetFront", listing.IsStreetFront ? 1 : 0);
        cmd.Parameters.AddWithValue("@isCornerSpace", listing.IsCornerSpace ? 1 : 0);
        cmd.Parameters.AddWithValue("@fixtureTransferPriceYen", (object?)listing.FixtureTransferPriceYen ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@fixtureTransferDetails", listing.FixtureTransferDetails);
        cmd.Parameters.AddWithValue("@airConditioningType", listing.AirConditioningType.ToString());
        cmd.Parameters.AddWithValue("@has24HourAccess", listing.Has24HourAccess ? 1 : 0);
        cmd.Parameters.AddWithValue("@hasSeparateRestrooms", listing.HasSeparateRestrooms ? 1 : 0);
        cmd.Parameters.AddWithValue("@hasWashlet", listing.HasWashlet ? 1 : 0);
        cmd.Parameters.AddWithValue("@isSingleTenantFloor", listing.IsSingleTenantFloor ? 1 : 0);
        cmd.Parameters.AddWithValue("@parkingArrangement", listing.ParkingArrangement.ToString());
        cmd.Parameters.AddWithValue("@parkingMonthlyFeeYen", (object?)listing.ParkingMonthlyFeeYen ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@parkingVehicleRestrictions", listing.ParkingVehicleRestrictions);

        cmd.Parameters.AddWithValue("@updatedAt", DateTimeOffset.UtcNow.ToString("s"));

        var result = cmd.ExecuteNonQuery();
        if (result != 1)
        {
            throw new InvalidOperationException("Commercial listing ID is already associated with a different property.");
        }

        cmd.Parameters.Clear();

        // 募集物件写真 rent_commercial_listing_pictures table - Insert or Update
        if (listing.Pictures.Count > 0)
        {
            foreach (var pic in listing.Pictures)
            {
                // Upsert
                var sqlUpsertListing = "INSERT INTO rent_commercial_listing_pictures (picture_id, listing_id, property_id, filename, type, description, is_main) VALUES (@picture_id, @listing_id, @property_id, @filename, @type, @description, @is_main) ";
                sqlUpsertListing += "ON CONFLICT(picture_id) ";
                sqlUpsertListing += "DO UPDATE SET filename = @filename, type = @type, description = @description, is_main = @is_main WHERE listing_id = @listing_id AND property_id = @property_id";
                var exec = true;

                cmd.CommandText = sqlUpsertListing;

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
                    /*
                    var paramIsMain = new SqliteParameter("@is_main", System.Data.DbType.Int32);
                    if (pic.IsMain)
                    {
                        paramIsMain.Value = 1;
                    }
                    else
                    {
                        paramIsMain.Value = 0;
                    }
                    cmd.Parameters.Add(paramIsMain);
                    */
                    cmd.Parameters.AddWithValue("@is_main", pic.IsMain ? 1 : 0); // bool to int

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Commercial listing picture ID belongs to another listing.");
                }

            }
        }

        // 募集物件写真の削除リストを処理
        if (listing.PicturesToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PicturesToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_commercial_listing_pictures WHERE picture_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
            //listing.UnitPicturesToBeDeleted.Clear();
        }

        // 募集物件図面 rent_commercial_listing_pdfs table - Insert or Update
        if (listing.Pdfs.Count > 0)
        {
            foreach (var pdf in listing.Pdfs)
            {
                // Upsert
                var sqlUpsertListing = "INSERT INTO rent_commercial_listing_pdfs (pdf_id, listing_id, property_id, filename, thumbnail_filename, type, description, is_main) VALUES (@pdf_id, @listing_id, @property_id, @filename, @thumbnail_filename, @type, @description, @is_main) ";
                sqlUpsertListing += "ON CONFLICT(pdf_id) ";
                sqlUpsertListing += "DO UPDATE SET filename = @filename, thumbnail_filename = @thumbnail_filename, type = @type, description = @description, is_main = @is_main WHERE listing_id = @listing_id AND property_id = @property_id";
                var exec = true;

                cmd.CommandText = sqlUpsertListing;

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

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Commercial listing PDF ID belongs to another listing.");
                }

            }
        }

        // 募集物件図面の削除リストを処理
        if (listing.PdfsToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PdfsToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_commercial_listing_pdfs WHERE pdf_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
            //listing.UnitPicturesToBeDeleted.Clear();
        }

        // 募集物件貸主 rent_lessors_commercial_listings - Insert or Update
        if (listing.Lessors.Count > 0)
        {
            foreach (var psn in listing.Lessors)
            {
                var sqlUpsert = "INSERT INTO rent_lessors_commercial_listings (lessor_id, property_id, property_context_type, listing_id) VALUES (@lessor_id, @property_id, @property_context_type, @listing_id) ";
                sqlUpsert += "ON CONFLICT(lessor_id, property_id, listing_id) DO NOTHING";
                cmd.CommandText = sqlUpsert;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@lessor_id", psn.Id);
                cmd.Parameters.AddWithValue("@property_id", propertyId);
                cmd.Parameters.AddWithValue("@property_context_type", PropertyContextType.RentCommercial.ToString());
                cmd.Parameters.AddWithValue("@listing_id", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 募集物件貸主の削除リストを処理
        if (listing.LessorsToBeDeleted.Count > 0)
        {
            foreach (var psn in listing.LessorsToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_lessors_commercial_listings WHERE lessor_id = @id AND property_id = @propertyId AND listing_id = @listingId";
                cmd.Parameters.AddWithValue("@id", psn.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 募集物件宅建業者 brokers_commercial_listings - Insert or Update
        if (listing.Brokers.Count > 0)
        {
            foreach (var broker in listing.Brokers)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = """
                    INSERT INTO brokers_commercial_listings
                        (broker_id, property_id, property_context_type, listing_id)
                    VALUES
                        (@brokerId, @propertyId, @propertyContextType, @listingId)
                    ON CONFLICT (broker_id, property_id, listing_id) DO NOTHING;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@propertyContextType", PropertyContextType.RentCommercial.ToString());
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 募集物件宅建業者の削除リストを処理
        if (listing.BrokersToBeDeleted.Count > 0)
        {
            foreach (var broker in listing.BrokersToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = """
                    DELETE FROM brokers_commercial_listings
                    WHERE broker_id = @brokerId AND property_id = @propertyId AND listing_id = @listingId;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        cmd.Parameters.Clear();
        cmd.CommandText = "DELETE FROM rent_commercial_listing_additional_charges WHERE property_id = @propertyId AND listing_id = @listingId";
        cmd.Parameters.AddWithValue("@propertyId", propertyId);
        cmd.Parameters.AddWithValue("@listingId", listing.Id);
        cmd.ExecuteNonQuery();

        for (var index = 0; index < listing.AdditionalCharges.Count; index++)
        {
            var charge = listing.AdditionalCharges[index];
            cmd.Parameters.Clear();
            cmd.CommandText = """
                INSERT INTO rent_commercial_listing_additional_charges
                    (additional_charge_id, listing_id, property_id, name, amount_yen, frequency, sort_order)
                VALUES
                    (@id, @listingId, @propertyId, @name, @amountYen, @frequency, @sortOrder);
                """;
            cmd.Parameters.AddWithValue("@id", charge.Id);
            cmd.Parameters.AddWithValue("@listingId", listing.Id);
            cmd.Parameters.AddWithValue("@propertyId", propertyId);
            cmd.Parameters.AddWithValue("@name", charge.Name);
            cmd.Parameters.AddWithValue("@amountYen", (object?)charge.AmountYen ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@frequency", charge.Frequency.ToString());
            cmd.Parameters.AddWithValue("@sortOrder", index);
            cmd.ExecuteNonQuery();
        }

        return result;
    }

    private static void MarkRentCommercialListingSaved(ZumenSearch.Domain.Entities.Rent.Commercials.Listing listing)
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

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentCommercialListing(string propertyId, ZumenSearch.Domain.Entities.Rent.Commercials.Listing listing)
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
                res.AffectedCount = DoUpsertRentCommercialListing(cmd, propertyId, listing);

                // Commit
                cmd.Transaction.Commit();
                MarkRentCommercialListingSaved(listing);

                // Clear deletion queues only after the commit succeeds.
                listing.LessorsToBeDeleted.Clear();
                listing.BrokersToBeDeleted.Clear();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentCommercialListing));

                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open", "Failed to Connect to a SQLite database file", nameof(UpsertRentCommercialListing));
            return res;
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        //Debug.WriteLine(string.Format("{0} Entries Inserted to DB", res.AffectedCount.ToString()));

        return res;
    }

    public ZumenSearch.Application.Results.ListingSearchResultWrapper SelectRentCommercialListings(RentCommercialListingSearchCriteria criteria)
    {
        var res = new ListingSearchResultWrapper();

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            var conditions = new List<string> { "p.property_context_type = @propertyContextType" };
            cmd.Parameters.AddWithValue("@propertyContextType", PropertyContextType.RentCommercial.ToString());

            // Text search
            AddTextFilter(criteria.PropertyName, "p.name LIKE @propertyName ESCAPE '\\'", "propertyName");
            AddTextFilter(criteria.Address, "p.location_full LIKE @address ESCAPE '\\'", "address");
            AddTextFilter(
                criteria.LessorName,
                "((r.is_unit_ownership = 0 AND EXISTS (SELECT 1 FROM rent_lessors_properties AS relation INNER JOIN rent_lessors AS lessor ON lessor.lessor_id = relation.lessor_id WHERE relation.property_id = p.property_id AND relation.property_context_type = @propertyContextType AND lessor.name LIKE @lessorName ESCAPE '\\')) " +
                "OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_commercial_listings AS relation INNER JOIN rent_lessors AS lessor ON lessor.lessor_id = relation.lessor_id WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND relation.property_context_type = @propertyContextType AND lessor.name LIKE @lessorName ESCAPE '\\')))",
                "lessorName");
            AddTextFilter(criteria.FudousanId, "p.fudousan_id LIKE @fudousanId ESCAPE '\\'", "fudousanId");

            if (!string.IsNullOrWhiteSpace(criteria.Keyword) && criteria.Keyword.Trim() != "*")
            {
                AddTextFilter(criteria.Keyword, "(p.name LIKE @keyword ESCAPE '\\' OR l.name LIKE @keyword ESCAPE '\\' OR p.location_full LIKE @keyword ESCAPE '\\' OR p.fudousan_id LIKE @keyword ESCAPE '\\' OR " +
                    "p.train1_station_name LIKE @keyword ESCAPE '\\' OR p.train2_station_name LIKE @keyword ESCAPE '\\' OR p.train3_station_name LIKE @keyword ESCAPE '\\' OR p.train4_station_name LIKE @keyword ESCAPE '\\' OR " +
                    "EXISTS (SELECT 1 FROM rent_lessors AS lessor WHERE lessor.name LIKE @keyword ESCAPE '\\' AND ((r.is_unit_ownership = 0 AND EXISTS (SELECT 1 FROM rent_lessors_properties AS relation WHERE relation.property_id = p.property_id AND relation.property_context_type = @propertyContextType AND relation.lessor_id = lessor.lessor_id)) OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_commercial_listings AS relation WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND relation.property_context_type = @propertyContextType AND relation.lessor_id = lessor.lessor_id)))))", "keyword");
            }

            // Rent and other numeric limits
            AddExactNumberFilter(criteria.MinimumRent, "l.chinryou", "minimumRent", ">=", ListingNumericValue.MaximumYen, 0, "賃料下限");
            AddExactNumberFilter(criteria.MaximumRent, "l.chinryou", "maximumRent", "<=", ListingNumericValue.MaximumYen, 0, "賃料上限");
            AddExactNumberFilter(criteria.MaximumManagementFee, "l.kyoueki_fee", "maximumManagementFee", "<=", ListingNumericValue.MaximumYen, 0, "管理費上限");

            if (criteria.NoSecurityDeposit)
            {
                conditions.Add("CAST(l.shikikin AS NUMERIC) = 0");
            }

            if (criteria.NoGuaranteeDeposit)
            {
                conditions.Add("CAST(l.guarantee_deposit AS NUMERIC) = 0");
            }

            if (criteria.NoKeyMoney)
            {
                conditions.Add("CAST(l.reikin AS NUMERIC) = 0");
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

            // Property and listing types, building age, and floor area
            AddEnumFilter("r.commercial_kind", criteria.PropertyKinds.Select(value => value.ToString()), "propertyKind");
            AddEnumFilter("r.property_structure", criteria.PropertyStructures.Select(value => value.ToString()), "propertyStructure");
            AddBuildingAgeFilter(conditions, cmd, criteria.MaximumBuildingAgeYears);
            AddExactNumberFilter(criteria.MinimumFloorArea, "l.floor_area", "minimumFloorArea", ">=", ListingNumericValue.MaximumArea, 2, "専有面積下限");
            AddExactNumberFilter(criteria.MaximumFloorArea, "l.floor_area", "maximumFloorArea", "<=", ListingNumericValue.MaximumArea, 2, "専有面積上限");

            if (criteria.Use is { } use)
            {
                conditions.Add("l.usage = @use");
                cmd.Parameters.AddWithValue("@use", use.ToString());
            }

            if (criteria.CurrentStatus is { } currentStatus)
            {
                conditions.Add("l.availability_status = @currentStatus");
                cmd.Parameters.AddWithValue("@currentStatus", currentStatus.ToString());
            }

            if (criteria.HandlingType is { } handlingType)
            {
                conditions.Add("l.handling_type = @handlingType");
                cmd.Parameters.AddWithValue("@handlingType", handlingType.ToString());
            }

            if (criteria.TransactionType is { } transactionType)
            {
                conditions.Add("l.transaction_type = @transactionType");
                cmd.Parameters.AddWithValue("@transactionType", transactionType.ToString());
            }

            // Commission limits and units
            AddCommissionFilter(criteria.MaximumLessorCommission, criteria.LessorCommissionUnit, "l.lessor_commission", "l.lessor_commission_unit", "lessorCommission", "貸主手数料");
            AddCommissionFilter(criteria.MaximumLesseeCommission, criteria.LesseeCommissionUnit, "l.lessee_commission", "l.lessee_commission_unit", "lesseeCommission", "借主手数料");
            AddCommissionFilter(criteria.MaximumListingBrokerCommission, criteria.ListingBrokerCommissionUnit, "l.listing_broker_commission", "l.listing_broker_commission_unit", "listingBrokerCommission", "元付手数料");
            AddCommissionFilter(criteria.MaximumTenantBrokerCommission, criteria.TenantBrokerCommissionUnit, "l.tenant_broker_commission", "l.tenant_broker_commission_unit", "tenantBrokerCommission", "客付け手数料");

            // Listing and property features
            AddFlag(criteria.IsAvailableForRent, "l.is_available_for_rent");
            AddFlag(criteria.ImmediateOccupancy, "l.is_available_immediately");
            AddFlag(criteria.HasAutolock, "r.security_autolock");
            AddFlag(criteria.HasElevator, "r.passenger_elevator_availability");
            AddFlag(criteria.HasAirConditioner, "l.air_conditioning");
            AddFlag(criteria.HasParking, "r.parking_availability");
            AddFlag(criteria.PermitsHeavyFoodService, "l.permits_heavy_food");
            AddFlag(criteria.PermitsLightFoodService, "l.permits_light_food");
            AddFlag(criteria.PermitsRetail, "l.permits_retail");
            AddFlag(criteria.PermitsServices, "l.permits_services");
            AddFlag(criteria.PermitsOffice, "l.permits_office");
            AddFlag(criteria.PermitsOther, "l.permits_other");
            AddFlag(criteria.PermitsIzakaya, "l.permits_izakaya");
            AddFlag(criteria.PermitsJapaneseRestaurant, "l.permits_japanese_restaurant");
            AddFlag(criteria.PermitsYakitori, "l.permits_yakitori");
            AddFlag(criteria.PermitsYakiniku, "l.permits_yakiniku");
            AddFlag(criteria.PermitsChineseRestaurant, "l.permits_chinese_restaurant");
            AddFlag(criteria.PermitsRamen, "l.permits_ramen");
            AddFlag(criteria.PermitsCafe, "l.permits_cafe");
            AddFlag(criteria.PermitsBar, "l.permits_bar");
            AddFlag(criteria.PermitsTakeout, "l.permits_takeout");
            AddFlag(criteria.PermitsBeautySalon, "l.permits_beauty_salon");
            AddFlag(criteria.PermitsClinic, "l.permits_clinic");
            AddFlag(criteria.PermitsSchool, "l.permits_school");
            AddFlag(criteria.IsStreetFront, "l.is_street_front");
            AddFlag(criteria.IsCornerSpace, "l.is_corner_space");
            AddFlag(criteria.Has24HourAccess, "l.has_24_hour_access");
            AddFlag(criteria.HasSeparateRestrooms, "l.has_separate_restrooms");
            AddFlag(criteria.HasWashlet, "l.has_washlet");
            AddFlag(criteria.IsSingleTenantFloor, "l.is_single_tenant_floor");
            if (criteria.HasFixtureTransfer)
            {
                conditions.Add("l.fixture_transfer = @fixtureTransferSearch");
                cmd.Parameters.AddWithValue("@fixtureTransferSearch", "Negotiable");
            }
            if (criteria.HasUnitParking)
            {
                conditions.Add("l.parking_arrangement IN ('Onsite', 'Nearby')");
            }

            // Build and execute the search query
            var whereClause = conditions.Count == 0
                ? string.Empty
                : " WHERE " + string.Join(" AND ", conditions);

            cmd.CommandText =
                "SELECT p.name AS propertyName, l.name AS listingName, " +
                "l.listing_id AS listingId, l.property_id AS propertyId, p.fudousan_id " +
                "FROM rent_commercial_units AS l " +
                "INNER JOIN properties AS p USING (property_id) " +
                "INNER JOIN rent_commercials AS r USING (property_id)" +
                whereClause +
                " ORDER BY p.name, l.name";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var propertyId = Convert.ToString(reader["propertyId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(propertyId))
                {
                    Debug.WriteLine("DataAccess::SelectRentCommercialListings: propertyId is null or empty for a rent commercial.");
                    continue;
                }

                var listingId = Convert.ToString(reader["listingId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(listingId))
                {
                    Debug.WriteLine("DataAccess::SelectRentCommercialListings: listingId is null or empty for a rent commercial listing.");
                    continue;
                }

                var resultItem = new ZumenSearch.Application.SearchResults.ListingSearchResultItem(
                    listingId,
                    propertyId,
                    PropertyContextType.RentCommercial,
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

            void AddEnumFilter(string column, IEnumerable<string> values, string parameterName)
            {
                var selectedValues = values.ToArray();
                if (selectedValues.Length == 0)
                {
                    return;
                }

                var parameterNames = selectedValues
                    .Select((_, index) => "@" + parameterName + index.ToString(CultureInfo.InvariantCulture))
                    .ToArray();

                conditions.Add(column + " IN (" + string.Join(", ", parameterNames) + ")");

                for (var index = 0; index < selectedValues.Length; index++)
                {
                    cmd.Parameters.AddWithValue(parameterNames[index], selectedValues[index]);
                }
            }

            void AddFlag(bool selected, string column)
            {
                if (selected)
                {
                    conditions.Add(column + " = 1");
                }
            }

            void AddCommissionFilter(decimal? maximum, CommissionUnit? unit, string amountColumn, string unitColumn, string parameterName, string label)
            {
                if (maximum is { } amount)
                {
                    if (unit is not { } commissionUnit || !Enum.IsDefined(commissionUnit))
                    {
                        throw new ArgumentException($"{label}の上限を指定する場合は、単位（％・円）を選択してください。");
                    }

                    var isPercent = commissionUnit == CommissionUnit.Percent;
                    ListingNumericValue.Scale(amount, isPercent ? ListingNumericValue.MaximumPercent : ListingNumericValue.MaximumYen, isPercent ? 2 : 0, label);
                    conditions.Add(unitColumn + " = @" + parameterName + "Unit");
                    cmd.Parameters.AddWithValue("@" + parameterName + "Unit", commissionUnit.ToString());
                    conditions.Add(amountColumn + " <= @" + parameterName);
                    cmd.Parameters.AddWithValue("@" + parameterName, ListingNumericValue.Scale(amount, isPercent ? ListingNumericValue.MaximumPercent : ListingNumericValue.MaximumYen, 2, label));
                }
            }
        }
        catch (ArgumentException ex)
        {
            SetSearchInputError(res, ex, nameof(SelectRentCommercialListings));
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentCommercialListings));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public RentCommercialListingResultWrapper SelectRentCommercialListingById(string propertyId, string listingId, bool duplicate = false)
    {
        var res = new RentCommercialListingResultWrapper();

        if (string.IsNullOrEmpty(listingId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentCommercialListingById: listingId is null or empty.");
            // TODO:
            return res;
        }

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentCommercialListingById: propertyId is null or empty.");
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

            cmd.CommandText = "SELECT p.name, p.fudousan_id, r.is_unit_ownership FROM properties AS p INNER JOIN rent_commercials AS r ON r.property_id = p.property_id WHERE p.property_id = @propertyId";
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
                cmd.CommandText = "SELECT * FROM rent_commercial_units WHERE listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        res.PropertyName = propertyName;
                        res.Listing = GetRentCommercialListing(reader, propertyId, propertyName, isUnitOwnership, fudousanId, duplicate);
                    }
                }

                if (res.Listing is not null)
                {
                    SetRentCommercialListingChildValues(cmd, res.Listing, listingId, duplicate);
                }
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentCommercialListingById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    private static ZumenSearch.Domain.Entities.Rent.Commercials.Listing? GetRentCommercialListing(SqliteDataReader reader, string propertyId, string propertyName, bool isUnitOwnership, string fudousanId, bool duplicate)
    {
        var listingId = reader.GetString(reader.GetOrdinal("listing_id")) ?? string.Empty;
        if (string.IsNullOrEmpty(listingId))
        {
            Debug.WriteLine("DataAccess::GetRentCommercialListing: listing_id is null or empty.");
            return null;
        }

        var pId = reader.GetString(reader.GetOrdinal("property_id")) ?? string.Empty;
        if (!propertyId.Equals(pId, StringComparison.Ordinal))
        {
            Debug.WriteLine("DataAccess::GetRentCommercialListing: property_id is not Equals to given param.");
            return null;
        }

        // If duplicate is true, generate a new listing ID; otherwise, use the existing one.
        string id = duplicate ? Guid.CreateVersion7().ToString("N") : listingId;
        // Set the status based on whether it's a duplicate or not.
        EntityStatus status = duplicate ? EntityStatus.New : EntityStatus.Saved;

        // Create listing.
        var listing = new ZumenSearch.Domain.Entities.Rent.Commercials.Listing(id, status, propertyId, EntityStatus.Saved, isUnitOwnership, propertyName, fudousanId);

        // try?
        listing.SetName(reader.GetString(reader.GetOrdinal("name")) ?? string.Empty);
        listing.SetFloorGroundTypeLabelFromString(Convert.ToString(reader["floor_ground"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetFloorArea(ListingNumericValue.FromDatabase(reader["floor_area"], 2));
        listing.SetFloorNumber(reader["floor_number"] is DBNull ? null : Convert.ToInt32(reader["floor_number"], CultureInfo.InvariantCulture));
        listing.SetUseTypeLabelFromString(Convert.ToString(reader["usage"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetUseDetails(Convert.ToString(reader["use_details"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetCurrentStatusTypeLabelFromString(Convert.ToString(reader["availability_status"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetIsAvailableForRentNow(Convert.ToInt32(reader["is_available_for_rent"], CultureInfo.InvariantCulture) != 0);
        listing.SetAvailabilityMonthTypeLabelFromString(Convert.ToString(reader["availability_month"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetAvailabilityPeriodTypeLabelFromString(Convert.ToString(reader["availability_period"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetIsAvailableForImmediateMoveIn(Convert.ToInt32(reader["is_available_immediately"], CultureInfo.InvariantCulture) != 0);
        var statusCheckedAt = reader.GetString(reader.GetOrdinal("current_status_checked_at"));
        listing.SetOccupancyStatusCheckedAt(string.IsNullOrEmpty(statusCheckedAt) ? null : DateTimeOffset.Parse(statusCheckedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind));

        listing.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousan_id_additional_code"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetRemarks(Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
        listing.SetChinryou(reader["chinryou"] is DBNull ? null : Convert.ToDecimal(reader["chinryou"], CultureInfo.InvariantCulture));

        listing.SetRentTaxTypeLabelFromString(reader.GetString(reader.GetOrdinal("rent_tax")));
        listing.SetManagementFee(reader["kyoueki_fee"] is DBNull ? null : Convert.ToDecimal(reader["kyoueki_fee"], CultureInfo.InvariantCulture));
        listing.SetManagementFeeTaxTypeLabelFromString(reader.GetString(reader.GetOrdinal("management_fee_tax")));
        listing.SetSecurityDeposit(reader["shikikin"] is DBNull ? null : Convert.ToDecimal(reader["shikikin"], CultureInfo.InvariantCulture));
        listing.SetSecurityDepositUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("shikikin_unit")));
        listing.SetGuaranteeDeposit(reader["guarantee_deposit"] is DBNull ? null : Convert.ToDecimal(reader["guarantee_deposit"], CultureInfo.InvariantCulture));
        listing.SetGuaranteeDepositUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("guarantee_deposit_unit")));
        listing.SetKeyMoney(reader["reikin"] is DBNull ? null : Convert.ToDecimal(reader["reikin"], CultureInfo.InvariantCulture));
        listing.SetKeyMoneyUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("reikin_unit")));
        listing.SetRightsMoney(reader["rights_money"] is DBNull ? null : Convert.ToDecimal(reader["rights_money"], CultureInfo.InvariantCulture));
        listing.SetRightsMoneyUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("rights_money_unit")));
        listing.SetDepositDeduction(reader["deposit_deduction"] is DBNull ? null : Convert.ToDecimal(reader["deposit_deduction"], CultureInfo.InvariantCulture));
        listing.SetDepositDeductionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("deposit_deduction_unit")));
        listing.SetContractTypeLabelFromString(reader.GetString(reader.GetOrdinal("contract_type")));
        listing.SetContractPeriodYears(reader["contract_period_years"] is DBNull ? null : Convert.ToDecimal(reader["contract_period_years"], CultureInfo.InvariantCulture));
        listing.SetRenewalFee(reader["renewal_fee"] is DBNull ? null : Convert.ToDecimal(reader["renewal_fee"], CultureInfo.InvariantCulture));
        listing.SetRenewalFeeUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("renewal_fee_unit")));
        listing.SetRecontractFee(reader["recontract_fee"] is DBNull ? null : Convert.ToDecimal(reader["recontract_fee"], CultureInfo.InvariantCulture));
        listing.SetRecontractFeeUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("recontract_fee_unit")));
        listing.SetGuarantorCompany(reader.GetString(reader.GetOrdinal("guarantor_company")));
        listing.SetInsurance(reader.GetString(reader.GetOrdinal("insurance")));
        listing.SetOtherFees(reader.GetString(reader.GetOrdinal("other_fees")));
        listing.SetContractConditions(reader.GetString(reader.GetOrdinal("contract_conditions")));
        listing.SetContractRemarks(reader.GetString(reader.GetOrdinal("contract_remarks")));

        listing.SetHandlingTypeLabelFromString(reader.GetString(reader.GetOrdinal("handling_type")));
        listing.SetTransactionTypeLabelFromString(reader.GetString(reader.GetOrdinal("transaction_type")));
        listing.SetLessorCommission(ListingNumericValue.FromDatabase(reader["lessor_commission"], 2));
        listing.SetLessorCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("lessor_commission_unit")));
        listing.SetLesseeCommission(ListingNumericValue.FromDatabase(reader["lessee_commission"], 2));
        listing.SetLesseeCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("lessee_commission_unit")));
        listing.SetListingBrokerCommission(ListingNumericValue.FromDatabase(reader["listing_broker_commission"], 2));
        listing.SetListingBrokerCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("listing_broker_commission_unit")));
        listing.SetTenantBrokerCommission(ListingNumericValue.FromDatabase(reader["tenant_broker_commission"], 2));
        listing.SetTenantBrokerCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("tenant_broker_commission_unit")));
        listing.SetTransactionRemarks(reader.GetString(reader.GetOrdinal("transaction_remarks")));

        listing.SetHasAirConditioning(Convert.ToInt32(reader["air_conditioning"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasPrivateToilet(Convert.ToInt32(reader["private_toilet"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasHotWater(Convert.ToInt32(reader["hot_water"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasKitchen(Convert.ToInt32(reader["kitchen"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasVentilation(Convert.ToInt32(reader["ventilation"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasInternet(Convert.ToInt32(reader["unit_internet"], CultureInfo.InvariantCulture) != 0);
        listing.SetEquipmentDetails(reader.GetString(reader.GetOrdinal("equipment_details")));
        listing.SetUnitConditionTypeLabelFromString(reader.GetString(reader.GetOrdinal("unit_condition")));
        listing.SetFixtureTransferTypeLabelFromString(reader.GetString(reader.GetOrdinal("fixture_transfer")));
        listing.SetBusinessHoursRestrictions(reader.GetString(reader.GetOrdinal("business_hours")));
        listing.SetUseConditions(reader.GetString(reader.GetOrdinal("other_conditions")));
        listing.SetPermitsHeavyFoodService(Convert.ToInt32(reader["permits_heavy_food"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsLightFoodService(Convert.ToInt32(reader["permits_light_food"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsRetail(Convert.ToInt32(reader["permits_retail"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsServices(Convert.ToInt32(reader["permits_services"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsOffice(Convert.ToInt32(reader["permits_office"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsOther(Convert.ToInt32(reader["permits_other"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsIzakaya(Convert.ToInt32(reader["permits_izakaya"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsJapaneseRestaurant(Convert.ToInt32(reader["permits_japanese_restaurant"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsYakitori(Convert.ToInt32(reader["permits_yakitori"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsYakiniku(Convert.ToInt32(reader["permits_yakiniku"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsChineseRestaurant(Convert.ToInt32(reader["permits_chinese_restaurant"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsRamen(Convert.ToInt32(reader["permits_ramen"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsCafe(Convert.ToInt32(reader["permits_cafe"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsBar(Convert.ToInt32(reader["permits_bar"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsTakeout(Convert.ToInt32(reader["permits_takeout"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsBeautySalon(Convert.ToInt32(reader["permits_beauty_salon"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsClinic(Convert.ToInt32(reader["permits_clinic"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermitsSchool(Convert.ToInt32(reader["permits_school"], CultureInfo.InvariantCulture) != 0);
        listing.SetPermittedBusinessDetails(reader.GetString(reader.GetOrdinal("permitted_business_details")));
        listing.SetFacilitiesRemarks(reader.GetString(reader.GetOrdinal("facilities_remarks")));
        listing.SetIsStreetFront(Convert.ToInt32(reader["is_street_front"], CultureInfo.InvariantCulture) != 0);
        listing.SetIsCornerSpace(Convert.ToInt32(reader["is_corner_space"], CultureInfo.InvariantCulture) != 0);
        listing.SetFixtureTransferPriceYen(reader["fixture_transfer_price_yen"] is DBNull ? null : Convert.ToInt64(reader["fixture_transfer_price_yen"], CultureInfo.InvariantCulture));
        listing.SetFixtureTransferDetails(reader.GetString(reader.GetOrdinal("fixture_transfer_details")));
        listing.SetAirConditioningTypeFromString(reader.GetString(reader.GetOrdinal("air_conditioning_type")));
        listing.SetHas24HourAccess(Convert.ToInt32(reader["has_24_hour_access"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasSeparateRestrooms(Convert.ToInt32(reader["has_separate_restrooms"], CultureInfo.InvariantCulture) != 0);
        listing.SetHasWashlet(Convert.ToInt32(reader["has_washlet"], CultureInfo.InvariantCulture) != 0);
        listing.SetIsSingleTenantFloor(Convert.ToInt32(reader["is_single_tenant_floor"], CultureInfo.InvariantCulture) != 0);
        listing.SetParkingArrangementFromString(reader.GetString(reader.GetOrdinal("parking_arrangement")));
        listing.SetParkingMonthlyFeeYen(reader["parking_monthly_fee_yen"] is DBNull ? null : Convert.ToInt64(reader["parking_monthly_fee_yen"], CultureInfo.InvariantCulture));
        listing.SetParkingVehicleRestrictions(reader.GetString(reader.GetOrdinal("parking_vehicle_restrictions")));

        // If duplicate is true, mark the listing as modified to indicate that it has unsaved changes.
        listing.SetIsModified(duplicate);

        return listing;
    }

    private static void SetRentCommercialListingChildValues(SqliteCommand cmd, ZumenSearch.Domain.Entities.Rent.Commercials.Listing listing, string listingId, bool duplicate)
    {
        // Use listingId, not listing.Id, because listing.Id may be a new ID if duplicate is true.

        cmd.CommandText = "SELECT additional_charge_id, name, amount_yen, frequency FROM rent_commercial_listing_additional_charges WHERE property_id = @propertyId AND listing_id = @listingId ORDER BY sort_order, additional_charge_id";
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@propertyId", listing.PropertyId);
        cmd.Parameters.AddWithValue("@listingId", listingId);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var chargeId = Convert.ToString(reader["additional_charge_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                chargeId = duplicate ? Guid.CreateVersion7().ToString("N") : chargeId;
                if (string.IsNullOrWhiteSpace(chargeId)) throw new InvalidDataException("Commercial listing charge has an empty ID.");

                var frequencyText = Convert.ToString(reader["frequency"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!Enum.TryParse<ZumenSearch.Domain.Entities.Rent.ListingChargeFrequencyType>(frequencyText, out var frequency) || !Enum.IsDefined(frequency))
                {
                    throw new InvalidDataException($"Invalid commercial listing charge frequency: {frequencyText}");
                }

                long? amountYen = reader["amount_yen"] is DBNull ? null : Convert.ToInt64(reader["amount_yen"], CultureInfo.InvariantCulture);
                listing.AdditionalCharges.Add(new ZumenSearch.Domain.Entities.Rent.ListingAdditionalCharge(chargeId, Convert.ToString(reader["name"], CultureInfo.InvariantCulture) ?? string.Empty, amountYen, frequency));
            }
        }

        // 募集物件写真
        cmd.CommandText = "SELECT * FROM rent_commercial_listing_pictures WHERE listing_id = @listingId";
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
                    var rlpic = new ZumenSearch.Domain.Entities.Rent.Commercials.ListingPicture(picid, picpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Commercials.ListingPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                    {
                        Debug.WriteLine($"Invalid commercial listing picture type: {strType}. Defaulting to Unspecified.");
                        pictureType = ZumenSearch.Domain.Enums.Rent.Commercials.ListingPictureType.Unspecified;
                    }
                    rlpic.PictureType = pictureType;
                    rlpic.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpic.SetIsModified(false);

                    listing.Pictures.Add(rlpic);
                }
                else
                {
                    Debug.WriteLine("Commercial listing picture has an empty ID or filename.");
                }
            }
        }

        // 募集物件PDF
        cmd.CommandText = "SELECT * FROM rent_commercial_listing_pdfs WHERE listing_id = @listingId";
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
                    var rlpdf = new ZumenSearch.Domain.Entities.Rent.Commercials.ListingPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Commercials.ListingPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                    {
                        Debug.WriteLine($"Invalid commercial listing PDF type: {strType}. Defaulting to Unspecified.");
                        pdfType = ZumenSearch.Domain.Enums.Rent.Commercials.ListingPdfType.Unspecified;
                    }
                    rlpdf.PdfType = pdfType;
                    rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpdf.SetIsModified(false);

                    listing.Pdfs.Add(rlpdf);
                }
                else
                {
                    //throw new InvalidDataException("Commercial listing PDF has an empty ID, filename or thumbnail filename.");
                    Debug.WriteLine("Commercial listing PDF has an empty ID, filename or thumbnail filename.");
                }
            }
        }

        // 募集物件貸主
        var lessorIds = new List<string>();
        cmd.CommandText = "SELECT * FROM rent_lessors_commercial_listings WHERE property_id = @propertyId AND listing_id = @listingId";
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

        // 宅建業者（募集物件）
        cmd.CommandText = """
            SELECT b.broker_id, b.name, b.person_kind, b.name_last, b.name_first, b.name_company, b.name_company_type, b.name_company_type_position, b.phone_number, b.mobile_phone_number, b.contact_name, b.location_postal_code, b.location_full, b.location_machiaza_id, b.location_prefecture, b.location_county, b.location_city, b.location_ward, b.location_oaza, b.location_choume, b.location_edaban, b.remarks
            FROM brokers_commercial_listings AS association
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

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentCommercialListing(string listingId)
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
                cmd.CommandText = "DELETE FROM rent_commercial_units WHERE listing_id = @listingId;";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database record. Transaction.Rollback()", nameof(DeleteRentCommercialListing));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to a SQLite database file", nameof(DeleteRentCommercialListing));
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
