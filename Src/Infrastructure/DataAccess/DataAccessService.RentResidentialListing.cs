using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.ValueObjects;
using CommissionUnit = ZumenSearch.Domain.Entities.Rent.Residentials.ListingCommissionUnitType;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Rent Residential Listing ==

    ResultWrapper IRentResidentialListingRepository.Upsert(string propertyId, ZumenSearch.Domain.Entities.Rent.Residentials.Listing listing) => UpsertRentResidentialListing(propertyId, listing);

    ZumenSearch.Application.Results.ListingSearchResultWrapper IRentResidentialListingRepository.Search(ZumenSearch.Application.SearchResults.RentResidentialListingSearchCriteria criteria) => SelectRentResidentialListings(criteria);

    ResultWrapper IRentResidentialListingRepository.Delete(string listingId) => DeleteRentResidentialListing(listingId);

    RentResidentialListingResultWrapper IRentResidentialListingRepository.SelectById(string propertyId, string listingId, bool duplicate) => SelectRentResidentialListingById(propertyId, listingId, duplicate);

    private static int DoUpsertRentResidentialListing(SqliteCommand cmd, string propertyId, ZumenSearch.Domain.Entities.Rent.Residentials.Listing listing)
    {
        if (string.IsNullOrWhiteSpace(propertyId) || string.IsNullOrWhiteSpace(listing.Id) || !string.Equals(listing.PropertyId, propertyId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Residential listing property ID does not match the supplied property ID.");
        }

        cmd.CommandText = """
            INSERT INTO rent_residential_listings (
                listing_id, property_id, is_property_unit_ownership, name, fudousan_id_additional_code,
                floor_plan_type, floor_plan_extra_type, floor_area, floor_type, floor_number,
                is_corner_room, main_exposure_direction, current_status,
                is_available_for_rent, available_from_month, available_from_period,
                is_immediate_occupancy, current_status_checked_at, remarks, chinryou,
                management_fee, security_deposit, security_deposit_unit,
                guarantee_deposit, guarantee_deposit_unit, deposit_deduction, deposit_deduction_unit,
                key_money, key_money_unit, contract_type, contract_period_years,
                renewal_fee, renewal_fee_unit, recontract_fee, recontract_fee_unit,
                guarantor_company, housing_insurance, other_fees, pet_friendly,
                two_person_occupancy, no_guarantor_needed, office_use_allowed, other_conditions, contract_remarks,
                handling_type, transaction_type, lessor_commission, lessor_commission_unit,
                lessee_commission, lessee_commission_unit, listing_broker_commission, listing_broker_commission_unit,
                tenant_broker_commission, tenant_broker_commission_unit, transaction_remarks,
                has_air_conditioner, has_wood_flooring, has_balcony, has_storage, has_video_intercom, has_bath_reheating,
                has_gas_stove, has_induction_cooktop, has_multiple_burners, has_system_kitchen,
                has_loft, has_indoor_washing_machine_space, has_bathroom_dryer, has_separate_bath_and_toilet,
                has_separate_washbasin, has_warm_water_toilet_seat, appliance_remarks)
            VALUES (
                @listing_id, @property_id, @is_property_unit_ownership, @name, @fudousan_id_additional_code,
                @floor_plan_type, @floor_plan_extra_type, @floor_area, @floor_type, @floor_number,
                @is_corner_room, @main_exposure_direction, @current_status,
                @is_available_for_rent, @available_from_month, @available_from_period,
                @is_immediate_occupancy, @current_status_checked_at, @remarks, @chinryou,
                @management_fee, @security_deposit, @security_deposit_unit,
                @guarantee_deposit, @guarantee_deposit_unit, @deposit_deduction, @deposit_deduction_unit,
                @key_money, @key_money_unit, @contract_type, @contract_period_years,
                @renewal_fee, @renewal_fee_unit, @recontract_fee, @recontract_fee_unit,
                @guarantor_company, @housing_insurance, @other_fees, @pet_friendly,
                @two_person_occupancy, @no_guarantor_needed, @office_use_allowed, @other_conditions, @contract_remarks,
                @handling_type, @transaction_type, @lessor_commission, @lessor_commission_unit,
                @lessee_commission, @lessee_commission_unit, @listing_broker_commission, @listing_broker_commission_unit,
                @tenant_broker_commission, @tenant_broker_commission_unit, @transaction_remarks,
                @has_air_conditioner, @has_wood_flooring, @has_balcony, @has_storage, @has_video_intercom, @has_bath_reheating,
                @has_gas_stove, @has_induction_cooktop, @has_multiple_burners, @has_system_kitchen,
                @has_loft, @has_indoor_washing_machine_space, @has_bathroom_dryer, @has_separate_bath_and_toilet,
                @has_separate_washbasin, @has_warm_water_toilet_seat, @appliance_remarks)
            ON CONFLICT(listing_id) DO UPDATE SET
                is_property_unit_ownership = @is_property_unit_ownership,
                name = @name,
                fudousan_id_additional_code = @fudousan_id_additional_code,
                floor_plan_type = @floor_plan_type,
                floor_plan_extra_type = @floor_plan_extra_type,
                floor_area = @floor_area,
                floor_type = @floor_type,
                floor_number = @floor_number,
                is_corner_room = @is_corner_room,
                main_exposure_direction = @main_exposure_direction,
                current_status = @current_status,
                is_available_for_rent = @is_available_for_rent,
                available_from_month = @available_from_month,
                available_from_period = @available_from_period,
                is_immediate_occupancy = @is_immediate_occupancy,
                current_status_checked_at = @current_status_checked_at,
                remarks = @remarks,
                chinryou = @chinryou,
                management_fee = @management_fee,
                security_deposit = @security_deposit,
                security_deposit_unit = @security_deposit_unit,
                guarantee_deposit = @guarantee_deposit,
                guarantee_deposit_unit = @guarantee_deposit_unit,
                deposit_deduction = @deposit_deduction,
                deposit_deduction_unit = @deposit_deduction_unit,
                key_money = @key_money,
                key_money_unit = @key_money_unit,
                contract_type = @contract_type,
                contract_period_years = @contract_period_years,
                renewal_fee = @renewal_fee,
                renewal_fee_unit = @renewal_fee_unit,
                recontract_fee = @recontract_fee,
                recontract_fee_unit = @recontract_fee_unit,
                guarantor_company = @guarantor_company,
                housing_insurance = @housing_insurance,
                other_fees = @other_fees,
                pet_friendly = @pet_friendly,
                two_person_occupancy = @two_person_occupancy,
                no_guarantor_needed = @no_guarantor_needed,
                office_use_allowed = @office_use_allowed,
                other_conditions = @other_conditions,
                contract_remarks = @contract_remarks,
                handling_type = @handling_type,
                transaction_type = @transaction_type,
                lessor_commission = @lessor_commission,
                lessor_commission_unit = @lessor_commission_unit,
                lessee_commission = @lessee_commission,
                lessee_commission_unit = @lessee_commission_unit,
                listing_broker_commission = @listing_broker_commission,
                listing_broker_commission_unit = @listing_broker_commission_unit,
                tenant_broker_commission = @tenant_broker_commission,
                tenant_broker_commission_unit = @tenant_broker_commission_unit,
                transaction_remarks = @transaction_remarks,
                has_air_conditioner = @has_air_conditioner,
                has_wood_flooring = @has_wood_flooring,
                has_balcony = @has_balcony,
                has_storage = @has_storage,
                has_video_intercom = @has_video_intercom,
                has_bath_reheating = @has_bath_reheating,
                has_gas_stove = @has_gas_stove,
                has_induction_cooktop = @has_induction_cooktop,
                has_multiple_burners = @has_multiple_burners,
                has_system_kitchen = @has_system_kitchen,
                has_loft = @has_loft,
                has_indoor_washing_machine_space = @has_indoor_washing_machine_space,
                has_bathroom_dryer = @has_bathroom_dryer,
                has_separate_bath_and_toilet = @has_separate_bath_and_toilet,
                has_separate_washbasin = @has_separate_washbasin,
                has_warm_water_toilet_seat = @has_warm_water_toilet_seat,
                appliance_remarks = @appliance_remarks,
                updated_at = @updated_at
            WHERE property_id = excluded.property_id;
            """;

        // Clear parameters before setting new ones because this method can be called multiple times in a loop.
        cmd.Parameters.Clear();

        cmd.Parameters.AddWithValue("@listing_id", listing.Id);
        cmd.Parameters.AddWithValue("@property_id", propertyId);
        cmd.Parameters.AddWithValue("@is_property_unit_ownership", listing.IsPropertyUnitLevelOwnership ? 1 : 0); // bool to int
        cmd.Parameters.AddWithValue("@name", listing.Name);

        cmd.Parameters.AddWithValue("@floor_plan_type", listing.FloorPlan.ToString());
        cmd.Parameters.AddWithValue("@floor_plan_extra_type", listing.FloorPlanExtra.ToString());
        cmd.Parameters.AddWithValue("@floor_area", ListingNumericValue.ToDatabase(listing.FloorExclusiveAreaSqm, ListingNumericValue.MaximumArea, 2, "専有面積"));
        cmd.Parameters.AddWithValue("@floor_type", listing.FloorGround.ToString());
        cmd.Parameters.AddWithValue("@floor_number", listing.FloorNumber);
        cmd.Parameters.AddWithValue("@is_corner_room", listing.IsCornerRoom ? 1 : 0);
        cmd.Parameters.AddWithValue("@main_exposure_direction", listing.SelectedExposureDirectionType.ToString());
        cmd.Parameters.AddWithValue("@current_status", listing.SelectedCurrentStatusType.ToString());
        cmd.Parameters.AddWithValue("@is_available_for_rent", listing.IsAvailableForRentNow ? 1 : 0);
        cmd.Parameters.AddWithValue("@available_from_month", listing.SelectedAvailabilityMonthType.ToString());
        cmd.Parameters.AddWithValue("@available_from_period", listing.SelectedAvailabilityPeriodType.ToString());
        cmd.Parameters.AddWithValue("@is_immediate_occupancy", listing.IsAvailableForImmediateMoveIn ? 1 : 0);
        cmd.Parameters.AddWithValue("@current_status_checked_at", listing.OccupancyStatusCheckedAt?.ToString("O", CultureInfo.InvariantCulture) ?? "");

        cmd.Parameters.AddWithValue("@fudousan_id_additional_code", listing.FudousanIdAdditionalCode ?? string.Empty);
        cmd.Parameters.AddWithValue("@remarks", listing.Remarks ?? string.Empty);

        cmd.Parameters.AddWithValue("@chinryou", ListingNumericValue.Scale(listing.Chinryou, ListingNumericValue.MaximumYen, 0, "賃料"));

        cmd.Parameters.AddWithValue("@management_fee", ListingNumericValue.ToDatabase(listing.ManagementFee, ListingNumericValue.MaximumYen, 0, "管理費"));
        cmd.Parameters.AddWithValue("@security_deposit", listing.SecurityDeposit);
        cmd.Parameters.AddWithValue("@security_deposit_unit", listing.SecurityDepositUnit.ToString());
        cmd.Parameters.AddWithValue("@guarantee_deposit", listing.GuaranteeDeposit);
        cmd.Parameters.AddWithValue("@guarantee_deposit_unit", listing.GuaranteeDepositUnit.ToString());
        cmd.Parameters.AddWithValue("@deposit_deduction", listing.DepositDeduction);
        cmd.Parameters.AddWithValue("@deposit_deduction_unit", listing.DepositDeductionUnit.ToString());
        cmd.Parameters.AddWithValue("@key_money", listing.KeyMoney);
        cmd.Parameters.AddWithValue("@key_money_unit", listing.KeyMoneyUnit.ToString());
        cmd.Parameters.AddWithValue("@contract_type", listing.ContractType.ToString());
        cmd.Parameters.AddWithValue("@contract_period_years", listing.ContractPeriodYears);
        cmd.Parameters.AddWithValue("@renewal_fee", listing.RenewalFee);
        cmd.Parameters.AddWithValue("@renewal_fee_unit", listing.RenewalFeeUnit.ToString());
        cmd.Parameters.AddWithValue("@recontract_fee", listing.RecontractFee);
        cmd.Parameters.AddWithValue("@recontract_fee_unit", listing.RecontractFeeUnit.ToString());
        cmd.Parameters.AddWithValue("@guarantor_company", listing.GuarantorCompany);
        cmd.Parameters.AddWithValue("@housing_insurance", listing.HousingInsurance);
        cmd.Parameters.AddWithValue("@other_fees", listing.OtherFees);
        cmd.Parameters.AddWithValue("@pet_friendly", listing.PetFriendly ? 1 : 0);
        cmd.Parameters.AddWithValue("@two_person_occupancy", listing.TwoPersonOccupancy ? 1 : 0);
        cmd.Parameters.AddWithValue("@no_guarantor_needed", listing.NoGuarantorNeeded ? 1 : 0);
        cmd.Parameters.AddWithValue("@office_use_allowed", listing.OfficeUseAllowed ? 1 : 0);
        cmd.Parameters.AddWithValue("@other_conditions", listing.OtherConditions);
        cmd.Parameters.AddWithValue("@contract_remarks", listing.ContractRemarks);
        cmd.Parameters.AddWithValue("@handling_type", listing.HandlingType.ToString());
        cmd.Parameters.AddWithValue("@transaction_type", listing.TransactionType.ToString());
        cmd.Parameters.AddWithValue("@lessor_commission", ListingNumericValue.CommissionToDatabase(listing.LessorCommission, listing.LessorCommissionUnit == CommissionUnit.Percent, "貸主手数料"));
        cmd.Parameters.AddWithValue("@lessor_commission_unit", listing.LessorCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@lessee_commission", ListingNumericValue.CommissionToDatabase(listing.LesseeCommission, listing.LesseeCommissionUnit == CommissionUnit.Percent, "借主手数料"));
        cmd.Parameters.AddWithValue("@lessee_commission_unit", listing.LesseeCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@listing_broker_commission", ListingNumericValue.CommissionToDatabase(listing.ListingBrokerCommission, listing.ListingBrokerCommissionUnit == CommissionUnit.Percent, "元付手数料"));
        cmd.Parameters.AddWithValue("@listing_broker_commission_unit", listing.ListingBrokerCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@tenant_broker_commission", ListingNumericValue.CommissionToDatabase(listing.TenantBrokerCommission, listing.TenantBrokerCommissionUnit == CommissionUnit.Percent, "客付け手数料"));
        cmd.Parameters.AddWithValue("@tenant_broker_commission_unit", listing.TenantBrokerCommissionUnit.ToString());
        cmd.Parameters.AddWithValue("@transaction_remarks", listing.TransactionRemarks);
        cmd.Parameters.AddWithValue("@has_air_conditioner", listing.HasAirConditioner ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_wood_flooring", listing.HasWoodFlooring ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_balcony", listing.HasBalcony ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_storage", listing.HasStorage ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_video_intercom", listing.HasVideoIntercom ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_bath_reheating", listing.HasBathReheating ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_gas_stove", listing.HasGasStove ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_induction_cooktop", listing.HasInductionCooktop ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_multiple_burners", listing.HasMultipleBurners ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_system_kitchen", listing.HasSystemKitchen ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_loft", listing.HasLoft ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_indoor_washing_machine_space", listing.HasIndoorWashingMachineSpace ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_bathroom_dryer", listing.HasBathroomDryer ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_separate_bath_and_toilet", listing.HasSeparateBathAndToilet ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_separate_washbasin", listing.HasSeparateWashbasin ? 1 : 0);
        cmd.Parameters.AddWithValue("@has_warm_water_toilet_seat", listing.HasWarmWaterToiletSeat ? 1 : 0);
        cmd.Parameters.AddWithValue("@appliance_remarks", listing.ApplianceRemarks);

        cmd.Parameters.AddWithValue("@updated_at", DateTimeOffset.UtcNow.ToString("s"));

        var result = cmd.ExecuteNonQuery();
        if (result != 1)
        {
            throw new InvalidOperationException("Residential listing ID is already associated with a different property.");
        }

        cmd.Parameters.Clear();

        // 部屋写真 rent_residential_listing_pictures table - Insert or Update
        if (listing.Pictures.Count > 0)
        {
            foreach (var pic in listing.Pictures)
            {
                // Upsert
                var sqlUpsertRoom = "INSERT INTO rent_residential_listing_pictures (picture_id, listing_id, property_id, filename, type, description, is_main) VALUES (@picture_id, @listing_id, @property_id, @filename, @type, @description, @is_main) ";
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

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Residential listing picture ID belongs to another listing.");
                }

            }
        }

        // 部屋写真の削除リストを処理
        if (listing.PicturesToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PicturesToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_residential_listing_pictures WHERE picture_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
            //listing.UnitPicturesToBeDeleted.Clear();
        }

        // 部屋図面 rent_residential_listing_pdfs table - Insert or Update
        if (listing.Pdfs.Count > 0)
        {
            foreach (var pdf in listing.Pdfs)
            {
                // Upsert
                var sqlUpsertRoom = "INSERT INTO rent_residential_listing_pdfs (pdf_id, listing_id, property_id, filename, thumbnail_filename, type, description, is_main) VALUES (@pdf_id, @listing_id, @property_id, @filename, @thumbnail_filename, @type, @description, @is_main) ";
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

                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Residential listing PDF ID belongs to another listing.");
                }

            }
        }

        // 部屋図面の削除リストを処理
        if (listing.PdfsToBeDeleted.Count > 0)
        {
            foreach (var delr in listing.PdfsToBeDeleted)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM rent_residential_listing_pdfs WHERE pdf_id = @id AND listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@id", delr.Id);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.ExecuteNonQuery();
            }
            // let's not do this.
            //listing.UnitPicturesToBeDeleted.Clear();
        }

        // 部屋貸主 rent_lessors_residential_listings - Insert or Update
        if (listing.Lessors.Count > 0)
        {
            foreach (var psn in listing.Lessors)
            {
                var sqlUpsert = "INSERT INTO rent_lessors_residential_listings (lessor_id, property_id, property_context_type, listing_id) VALUES (@lessor_id, @property_id, @property_context_type, @listing_id) ";
                sqlUpsert += "ON CONFLICT(lessor_id, property_id, listing_id) DO NOTHING";
                cmd.CommandText = sqlUpsert;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@lessor_id", psn.Id);
                cmd.Parameters.AddWithValue("@property_id", propertyId);
                cmd.Parameters.AddWithValue("@property_context_type", PropertyContextType.RentResidential.ToString());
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
                cmd.CommandText = "DELETE FROM rent_lessors_residential_listings WHERE lessor_id = @id AND property_id = @propertyId AND listing_id = @listingId";
                cmd.Parameters.AddWithValue("@id", psn.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // 部屋宅建業者 brokers_residential_listings - Insert or Update
        if (listing.Brokers.Count > 0)
        {
            foreach (var broker in listing.Brokers)
            {
                cmd.Parameters.Clear();
                cmd.CommandText = """
                    INSERT INTO brokers_residential_listings
                        (broker_id, property_id, property_context_type, listing_id)
                    VALUES
                        (@brokerId, @propertyId, @propertyContextType, @listingId)
                    ON CONFLICT (broker_id, property_id, listing_id) DO NOTHING;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@propertyContextType", PropertyContextType.RentResidential.ToString());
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
                    DELETE FROM brokers_residential_listings
                    WHERE broker_id = @brokerId AND property_id = @propertyId AND listing_id = @listingId;
                    """;
                cmd.Parameters.AddWithValue("@brokerId", broker.Id);
                cmd.Parameters.AddWithValue("@propertyId", propertyId);
                cmd.Parameters.AddWithValue("@listingId", listing.Id);
                cmd.ExecuteNonQuery();
            }
        }

        cmd.Parameters.Clear();
        cmd.CommandText = "DELETE FROM rent_residential_listing_additional_charges WHERE property_id = @propertyId AND listing_id = @listingId";
        cmd.Parameters.AddWithValue("@propertyId", propertyId);
        cmd.Parameters.AddWithValue("@listingId", listing.Id);
        cmd.ExecuteNonQuery();

        for (var index = 0; index < listing.AdditionalCharges.Count; index++)
        {
            var charge = listing.AdditionalCharges[index];
            cmd.Parameters.Clear();
            cmd.CommandText = """
                INSERT INTO rent_residential_listing_additional_charges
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

    private static void MarkRentResidentialListingSaved(ZumenSearch.Domain.Entities.Rent.Residentials.Listing listing)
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

    public ZumenSearch.Application.Results.ResultWrapper UpsertRentResidentialListing(string propertyId, ZumenSearch.Domain.Entities.Rent.Residentials.Listing listing)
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
                res.AffectedCount = DoUpsertRentResidentialListing(cmd, propertyId, listing);

                // Commit
                cmd.Transaction.Commit();

                // Mark the listing and its related entities as saved after a successful commit.
                MarkRentResidentialListingSaved(listing);

                // Clear deletion queues only after the commit succeeds.
                listing.LessorsToBeDeleted.Clear();
                listing.BrokersToBeDeleted.Clear();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentResidentialListing));

                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open", "Failed to Connect to a SQLite database file", nameof(UpsertRentResidentialListing));
            return res;
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        //Debug.WriteLine(string.Format("{0} Entries Inserted to DB", res.AffectedCount.ToString()));

        return res;
    }

    public ZumenSearch.Application.Results.ListingSearchResultWrapper SelectRentResidentialListings(RentResidentialListingSearchCriteria criteria)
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
                "OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_residential_listings AS relation INNER JOIN rent_lessors AS lessor ON lessor.lessor_id = relation.lessor_id WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND lessor.name LIKE @lessorName ESCAPE '\\')))",
                "lessorName");
            AddTextFilter(criteria.FudousanId, "p.fudousan_id LIKE @fudousanId ESCAPE '\\'", "fudousanId");

            if (!string.IsNullOrWhiteSpace(criteria.Keyword) && criteria.Keyword.Trim() != "*")
            {
                cmd.Parameters.AddWithValue("@keywordContextType", PropertyContextType.RentResidential.ToString());
                AddTextFilter(criteria.Keyword, "(p.name LIKE @keyword ESCAPE '\\' OR l.name LIKE @keyword ESCAPE '\\' OR p.location_full LIKE @keyword ESCAPE '\\' OR p.fudousan_id LIKE @keyword ESCAPE '\\' OR " +
                    "p.train1_station_name LIKE @keyword ESCAPE '\\' OR p.train2_station_name LIKE @keyword ESCAPE '\\' OR p.train3_station_name LIKE @keyword ESCAPE '\\' OR p.train4_station_name LIKE @keyword ESCAPE '\\' OR " +
                    "EXISTS (SELECT 1 FROM rent_lessors AS lessor WHERE lessor.name LIKE @keyword ESCAPE '\\' AND ((r.is_unit_ownership = 0 AND EXISTS (SELECT 1 FROM rent_lessors_properties AS relation WHERE relation.property_id = p.property_id AND relation.property_context_type = @keywordContextType AND relation.lessor_id = lessor.lessor_id)) OR (r.is_unit_ownership = 1 AND EXISTS (SELECT 1 FROM rent_lessors_residential_listings AS relation WHERE relation.property_id = p.property_id AND relation.listing_id = l.listing_id AND relation.property_context_type = @keywordContextType AND relation.lessor_id = lessor.lessor_id)))))", "keyword");
            }

            // Rent and other numeric limits
            AddExactNumberFilter(criteria.MinimumRent, "l.chinryou", "minimumRent", ">=", ListingNumericValue.MaximumYen, 0, "賃料下限");
            AddExactNumberFilter(criteria.MaximumRent, "l.chinryou", "maximumRent", "<=", ListingNumericValue.MaximumYen, 0, "賃料上限");
            AddExactNumberFilter(criteria.MaximumManagementFee, "l.management_fee", "maximumManagementFee", "<=", ListingNumericValue.MaximumYen, 0, "管理費上限");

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

            // Property and room types, building age, and floor area
            AddEnumFilter("r.property_kind", criteria.PropertyKinds.Select(value => value.ToString()), "propertyKind");
            AddEnumFilter("r.property_structure", criteria.PropertyStructures.Select(value => value.ToString()), "propertyStructure");
            AddBuildingAgeFilter(conditions, cmd, criteria.MaximumBuildingAgeYears);
            AddEnumFilter("l.floor_plan_type", criteria.FloorPlans.Select(value => value.ToString()), "floorPlan");
            AddExactNumberFilter(criteria.MinimumFloorArea, "l.floor_area", "minimumFloorArea", ">=", ListingNumericValue.MaximumArea, 2, "専有面積下限");
            AddExactNumberFilter(criteria.MaximumFloorArea, "l.floor_area", "maximumFloorArea", "<=", ListingNumericValue.MaximumArea, 2, "専有面積上限");

            // Room features
            AddFlag(criteria.PetFriendly, "l.pet_friendly");
            AddFlag(criteria.TwoPersonOccupancy, "l.two_person_occupancy");
            AddFlag(criteria.NoGuarantorNeeded, "l.no_guarantor_needed");
            AddFlag(criteria.OfficeUseAllowed, "l.office_use_allowed");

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
            AddFlag(criteria.IsRecruiting, "l.is_available_for_rent");
            AddFlag(criteria.ImmediateOccupancy, "l.is_immediate_occupancy");
            AddFlag(criteria.CornerRoom, "l.is_corner_room");
            AddFlag(criteria.HasAutolock, "r.has_autolock");
            AddFlag(criteria.HasElevator, "r.has_elevator");
            AddFlag(criteria.HasParcelLocker, "r.has_parcel_locker");
            AddFlag(criteria.HasFreeInternet, "r.internet_free");
            AddFlag(criteria.HasAirConditioner, "l.has_air_conditioner");
            AddFlag(criteria.HasBalcony, "l.has_balcony");
            AddFlag(criteria.HasStorage, "l.has_storage");
            AddFlag(criteria.HasSeparateBathAndToilet, "l.has_separate_bath_and_toilet");
            AddFlag(criteria.HasParking, "r.has_parking");

            // Build and execute the search query
            var whereClause = conditions.Count == 0
                ? string.Empty
                : " WHERE " + string.Join(" AND ", conditions);

            cmd.CommandText =
                "SELECT p.name AS propertyName, l.name AS roomName, " +
                "l.listing_id AS roomId, l.property_id AS propertyId, p.fudousan_id " +
                "FROM rent_residential_listings AS l " +
                "LEFT JOIN properties AS p USING (property_id) " +
                "LEFT JOIN rent_residentials AS r USING (property_id)" +
                whereClause +
                " ORDER BY p.name, l.name";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var propertyId = Convert.ToString(reader["propertyId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(propertyId))
                {
                    Debug.WriteLine("DataAccess::SelectRentResidentialListings: propertyId is null or empty for a rent residential.");
                    continue;
                }

                var listingId = Convert.ToString(reader["roomId"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(listingId))
                {
                    Debug.WriteLine("DataAccess::SelectRentResidentialListings: roomId is null or empty for a rent residential room.");
                    continue;
                }

                var resultItem = new ZumenSearch.Application.SearchResults.ListingSearchResultItem(
                    listingId,
                    propertyId,
                    PropertyContextType.RentResidential,
                    Convert.ToString(reader["fudousan_id"], CultureInfo.InvariantCulture) ?? string.Empty);

                resultItem.SetName(Convert.ToString(reader["roomName"], CultureInfo.InvariantCulture) ?? string.Empty);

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
            SetSearchInputError(res, ex, nameof(SelectRentResidentialListings));
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentResidentialListings));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public RentResidentialListingResultWrapper SelectRentResidentialListingById(string propertyId, string listingId, bool duplicate = false)
    {
        var res = new RentResidentialListingResultWrapper();

        if (string.IsNullOrEmpty(listingId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentResidentialListingById: listingId is null or empty.");
            // TODO:
            return res;
        }

        if (string.IsNullOrEmpty(propertyId))
        {
            res.IsError = true;
            Debug.WriteLine("DataAccess::SelectRentResidentialListingById: propertyId is null or empty.");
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

            cmd.CommandText = "SELECT p.name, p.fudousan_id, r.is_unit_ownership FROM properties AS p INNER JOIN rent_residentials AS r ON r.property_id = p.property_id WHERE p.property_id = @propertyId";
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
                cmd.CommandText = "SELECT * FROM rent_residential_listings WHERE listing_id = @listingId AND property_id = @propertyId";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        res.PropertyName = propertyName;
                        res.Listing = GetRentResidentialListing(reader, propertyId, propertyName, isUnitOwnership, fudousanId, duplicate);
                    }
                }

                if (res.Listing is not null)
                {
                    SetRentResidentialListingChildValues(cmd, res.Listing, listingId, duplicate);
                }
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentResidentialListingById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    private static ZumenSearch.Domain.Entities.Rent.Residentials.Listing? GetRentResidentialListing(SqliteDataReader reader, string propertyId, string propertyName, bool isUnitOwnership, string fudousanId, bool duplicate)
    {
        var listingId = reader.GetString(reader.GetOrdinal("listing_id")) ?? string.Empty;
        if (string.IsNullOrEmpty(listingId))
        {
            Debug.WriteLine("DataAccess::GetRentResidentialListing: listing_id is null or empty.");
            return null;
        }

        var pId = reader.GetString(reader.GetOrdinal("property_id")) ?? string.Empty;
        if (!propertyId.Equals(pId, StringComparison.Ordinal))
        {
            Debug.WriteLine("DataAccess::GetRentResidentialListing: property_id is not Equals to given param.");
            return null;
        }

        // If duplicate is true, generate a new listing ID; otherwise, use the existing one.
        string id = duplicate ? Guid.CreateVersion7().ToString("N") : listingId;
        // Set the status based on whether it's a duplicate or not.
        EntityStatus status = duplicate ? EntityStatus.New : EntityStatus.Saved;

        // Create listing.
        var room = new ZumenSearch.Domain.Entities.Rent.Residentials.Listing(id, status, propertyId, EntityStatus.Saved, isUnitOwnership, propertyName, fudousanId);

        // try?
        room.SetName(reader.GetString(reader.GetOrdinal("name")) ?? string.Empty);
        room.SetFloorPlanTypeLabelFromString(Convert.ToString(reader["floor_plan_type"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetFloorPlanExtraTypeLabelFromString(Convert.ToString(reader["floor_plan_extra_type"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetFloorGroundTypeLabelFromString(Convert.ToString(reader["floor_type"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetFloorExclusiveAreaSqm(ListingNumericValue.FromDatabase(reader["floor_area"], 2));
        room.SetFloorNumber(Convert.ToString(reader["floor_number"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetIsCornerRoom(Convert.ToInt32(reader["is_corner_room"], CultureInfo.InvariantCulture) != 0);
        room.SetExposureDirectionTypeLabelFromString(Convert.ToString(reader["main_exposure_direction"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetAvailabilityStatusTypeLabelFromString(Convert.ToString(reader["current_status"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetIsAvailableForRentNow(Convert.ToInt32(reader["is_available_for_rent"], CultureInfo.InvariantCulture) != 0);
        room.SetAvailabilityMonthTypeLabelFromString(Convert.ToString(reader["available_from_month"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetAvailabilityPeriodTypeLabelFromString(Convert.ToString(reader["available_from_period"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetIsAvailableForImmediateMoveIn(Convert.ToInt32(reader["is_immediate_occupancy"], CultureInfo.InvariantCulture) != 0);
        room.SetOccupancyStatusCheckedAtFromString(Convert.ToString(reader["current_status_checked_at"], CultureInfo.InvariantCulture) ?? string.Empty);

        room.SetFudousanIdAdditionalCode(Convert.ToString(reader["fudousan_id_additional_code"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetRemarks(Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetChinryouFromString(Convert.ToString(reader["chinryou"], CultureInfo.InvariantCulture) ?? string.Empty);

        room.SetManagementFee(ListingNumericValue.FromDatabase(reader["management_fee"], 0));
        room.SetSecurityDeposit(Convert.ToString(reader["security_deposit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetSecurityDepositUnitTypeLabelFromString(Convert.ToString(reader["security_deposit_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetGuaranteeDeposit(Convert.ToString(reader["guarantee_deposit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetGuaranteeDepositUnitTypeLabelFromString(Convert.ToString(reader["guarantee_deposit_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetDepositDeduction(Convert.ToString(reader["deposit_deduction"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetDepositDeductionUnitTypeLabelFromString(Convert.ToString(reader["deposit_deduction_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetKeyMoney(Convert.ToString(reader["key_money"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetKeyMoneyUnitTypeLabelFromString(Convert.ToString(reader["key_money_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetContractTypeLabelFromString(Convert.ToString(reader["contract_type"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetContractPeriodYears(Convert.ToString(reader["contract_period_years"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetRenewalFee(Convert.ToString(reader["renewal_fee"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetRenewalFeeUnitTypeLabelFromString(Convert.ToString(reader["renewal_fee_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetRecontractFee(Convert.ToString(reader["recontract_fee"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetRecontractFeeUnitTypeLabelFromString(Convert.ToString(reader["recontract_fee_unit"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetGuarantorCompany(Convert.ToString(reader["guarantor_company"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetHousingInsurance(Convert.ToString(reader["housing_insurance"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetOtherFees(Convert.ToString(reader["other_fees"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetPetFriendly(Convert.ToInt32(reader["pet_friendly"], CultureInfo.InvariantCulture) != 0);
        room.SetTwoPersonOccupancy(Convert.ToInt32(reader["two_person_occupancy"], CultureInfo.InvariantCulture) != 0);
        room.SetNoGuarantorNeeded(Convert.ToInt32(reader["no_guarantor_needed"], CultureInfo.InvariantCulture) != 0);
        room.SetOfficeUseAllowed(Convert.ToInt32(reader["office_use_allowed"], CultureInfo.InvariantCulture) != 0);
        room.SetOtherConditions(Convert.ToString(reader["other_conditions"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetContractRemarks(Convert.ToString(reader["contract_remarks"], CultureInfo.InvariantCulture) ?? string.Empty);
        room.SetHandlingTypeLabelFromString(reader.GetString(reader.GetOrdinal("handling_type")));
        room.SetTransactionTypeLabelFromString(reader.GetString(reader.GetOrdinal("transaction_type")));
        room.SetLessorCommission(ListingNumericValue.FromDatabase(reader["lessor_commission"], 2));
        room.SetLessorCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("lessor_commission_unit")));
        room.SetLesseeCommission(ListingNumericValue.FromDatabase(reader["lessee_commission"], 2));
        room.SetLesseeCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("lessee_commission_unit")));
        room.SetListingBrokerCommission(ListingNumericValue.FromDatabase(reader["listing_broker_commission"], 2));
        room.SetListingBrokerCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("listing_broker_commission_unit")));
        room.SetTenantBrokerCommission(ListingNumericValue.FromDatabase(reader["tenant_broker_commission"], 2));
        room.SetTenantBrokerCommissionUnitTypeLabelFromString(reader.GetString(reader.GetOrdinal("tenant_broker_commission_unit")));
        room.SetTransactionRemarks(reader.GetString(reader.GetOrdinal("transaction_remarks")));
        room.SetHasAirConditioner(Convert.ToInt32(reader["has_air_conditioner"], CultureInfo.InvariantCulture) != 0);
        room.SetHasWoodFlooring(Convert.ToInt32(reader["has_wood_flooring"], CultureInfo.InvariantCulture) != 0);
        room.SetHasBalcony(Convert.ToInt32(reader["has_balcony"], CultureInfo.InvariantCulture) != 0);
        room.SetHasStorage(Convert.ToInt32(reader["has_storage"], CultureInfo.InvariantCulture) != 0);
        room.SetHasVideoIntercom(Convert.ToInt32(reader["has_video_intercom"], CultureInfo.InvariantCulture) != 0);
        room.SetHasBathReheating(Convert.ToInt32(reader["has_bath_reheating"], CultureInfo.InvariantCulture) != 0);
        room.SetHasGasStove(Convert.ToInt32(reader["has_gas_stove"], CultureInfo.InvariantCulture) != 0);
        room.SetHasInductionCooktop(Convert.ToInt32(reader["has_induction_cooktop"], CultureInfo.InvariantCulture) != 0);
        room.SetHasMultipleBurners(Convert.ToInt32(reader["has_multiple_burners"], CultureInfo.InvariantCulture) != 0);
        room.SetHasSystemKitchen(Convert.ToInt32(reader["has_system_kitchen"], CultureInfo.InvariantCulture) != 0);
        room.SetHasLoft(Convert.ToInt32(reader["has_loft"], CultureInfo.InvariantCulture) != 0);
        room.SetHasIndoorWashingMachineSpace(Convert.ToInt32(reader["has_indoor_washing_machine_space"], CultureInfo.InvariantCulture) != 0);
        room.SetHasBathroomDryer(Convert.ToInt32(reader["has_bathroom_dryer"], CultureInfo.InvariantCulture) != 0);
        room.SetHasSeparateBathAndToilet(Convert.ToInt32(reader["has_separate_bath_and_toilet"], CultureInfo.InvariantCulture) != 0);
        room.SetHasSeparateWashbasin(Convert.ToInt32(reader["has_separate_washbasin"], CultureInfo.InvariantCulture) != 0);
        room.SetHasWarmWaterToiletSeat(Convert.ToInt32(reader["has_warm_water_toilet_seat"], CultureInfo.InvariantCulture) != 0);
        room.SetApplianceRemarks(reader.GetString(reader.GetOrdinal("appliance_remarks")));

        // If duplicate is true, mark the room as modified to indicate that it has unsaved changes.
        room.SetIsModified(duplicate);

        //Debug.WriteLine($"Room ID: {room.Id}, Room Name: {room.RoomName}");

        return room;
    }

    private static void SetRentResidentialListingChildValues(SqliteCommand cmd, ZumenSearch.Domain.Entities.Rent.Residentials.Listing listing, string listingId, bool duplicate)
    {
        // Use listingId, not listing.Id, because listing.Id may be a new ID if duplicate is true.

        cmd.CommandText = "SELECT additional_charge_id, name, amount_yen, frequency FROM rent_residential_listing_additional_charges WHERE property_id = @propertyId AND listing_id = @listingId ORDER BY sort_order, additional_charge_id";
        cmd.Parameters.Clear();
        cmd.Parameters.AddWithValue("@propertyId", listing.PropertyId);
        cmd.Parameters.AddWithValue("@listingId", listingId);
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var chargeId = Convert.ToString(reader["additional_charge_id"], CultureInfo.InvariantCulture) ?? string.Empty;
                chargeId = duplicate ? Guid.CreateVersion7().ToString("N") : chargeId;
                if (string.IsNullOrWhiteSpace(chargeId))
                {
                    throw new InvalidDataException("Residential listing charge has an empty ID.");
                }

                var frequencyText = Convert.ToString(reader["frequency"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!Enum.TryParse<ZumenSearch.Domain.Entities.Rent.ListingChargeFrequencyType>(frequencyText, out var frequency) || !Enum.IsDefined(frequency))
                {
                    throw new InvalidDataException($"Invalid residential listing charge frequency: {frequencyText}");
                }

                long? amountYen = reader["amount_yen"] is DBNull ? null : Convert.ToInt64(reader["amount_yen"], CultureInfo.InvariantCulture);
                listing.AdditionalCharges.Add(new ZumenSearch.Domain.Entities.Rent.ListingAdditionalCharge(
                    chargeId,
                    Convert.ToString(reader["name"], CultureInfo.InvariantCulture) ?? string.Empty,
                    amountYen,
                    frequency));
            }
        }

        // 部屋写真
        cmd.CommandText = "SELECT * FROM rent_residential_listing_pictures WHERE listing_id = @listingId";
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
                    var rlpic = new ZumenSearch.Domain.Entities.Rent.Residentials.ListingPicture(picid, picpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Residentials.ListingPictureType>(strType, out var pictureType) || !Enum.IsDefined(pictureType))
                    {
                        Debug.WriteLine($"Invalid residential listing picture type: {strType}. Defaulting to Unspecified.");
                        pictureType = ZumenSearch.Domain.Enums.Rent.Residentials.ListingPictureType.Unspecified;
                    }
                    rlpic.PictureType = pictureType;
                    rlpic.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpic.SetIsModified(false);

                    listing.Pictures.Add(rlpic);
                }
                else
                {
                    Debug.WriteLine("Residential listing picture has an empty ID or filename.");
                }
            }
        }

        // 部屋PDF
        cmd.CommandText = "SELECT * FROM rent_residential_listing_pdfs WHERE listing_id = @listingId";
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
                    var rlpdf = new ZumenSearch.Domain.Entities.Rent.Residentials.ListingPdf(pdfid, pdfpath, thumbpath, EntityStatus.Saved)
                    {
                        Description = Convert.ToString(reader["description"], CultureInfo.InvariantCulture) ?? string.Empty
                    };

                    var strType = Convert.ToString(reader["type"], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!Enum.TryParse<ZumenSearch.Domain.Enums.Rent.Residentials.ListingPdfType>(strType, out var pdfType) || !Enum.IsDefined(pdfType))
                    {
                        Debug.WriteLine($"Invalid residential listing PDF type: {strType}. Defaulting to Unspecified.");
                        pdfType = ZumenSearch.Domain.Enums.Rent.Residentials.ListingPdfType.Unspecified;
                    }
                    rlpdf.PdfType = pdfType;
                    rlpdf.IsMain = Convert.ToInt32(reader["is_main"], CultureInfo.InvariantCulture) != 0; // int to bool
                    rlpdf.SetIsModified(false);

                    listing.Pdfs.Add(rlpdf);
                }
                else
                {
                    //throw new InvalidDataException("Residential listing PDF has an empty ID, filename or thumbnail filename.");
                    Debug.WriteLine("Residential listing PDF has an empty ID, filename or thumbnail filename.");
                }
            }
        }

        // 部屋貸主
        var lessorIds = new List<string>();
        cmd.CommandText = "SELECT * FROM rent_lessors_residential_listings WHERE property_id = @propertyId AND listing_id = @listingId";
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
            FROM brokers_residential_listings AS association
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

    public ZumenSearch.Application.Results.ResultWrapper DeleteRentResidentialListing(string listingId)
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
                cmd.CommandText = "DELETE FROM rent_residential_listings WHERE listing_id = @listingId;";
                cmd.Parameters.AddWithValue("@listingId", listingId);
                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database record. Transaction.Rollback()", nameof(DeleteRentResidentialListing));
                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to a SQLite database file", nameof(DeleteRentResidentialListing));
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
