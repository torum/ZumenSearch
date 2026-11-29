using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Domain.ValueObjects.Location;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Rent Lessor ==

    ZumenSearch.Application.Results.PersonsSearchResultWrapper IPersonRepository.SelectRentLessorsByKeyword(string keyword) => SelectRentLessorsByKeyword(keyword);

    ZumenSearch.Application.Results.PersonResultWrapper IPersonRepository.SelectRentLessorById(string lessorId) => SelectRentLessorById(lessorId);

    ResultWrapper IPersonRepository.DeleteRentLessor(string lessorId) => DeleteRentLessor(lessorId);

    public ResultWrapper UpsertRentLessor(ZumenSearch.Domain.Entities.Base.PersonBase lessor)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrEmpty(lessor.Id))
        {
            res.IsError = true;
            // TODO:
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

                // Upsert into rent_lessor
                var sqlInsertIntoRentLivingRoom = "INSERT INTO rent_lessors (lessor_id, name, person_kind, name_last, name_first, name_company, name_company_type, name_company_type_position, phone_number, mobile_phone_number, contact_name, location_postal_code, location_full, location_machiaza_id, location_prefecture, location_county, location_city, location_ward, location_oaza, location_choume, location_edaban, remarks) VALUES (@lessor_id, @name, @personKind, @name_last, @name_first, @name_company, @name_company_type, @name_company_type_position, @phone_number, @mobile_phone_number, @contact_name, @location_postal_code, @location_full, @location_machiaza_id, @location_prefecture, @location_county, @location_city, @location_ward, @location_oaza, @location_choume, @location_edaban, @remarks) ";
                sqlInsertIntoRentLivingRoom += "ON CONFLICT(lessor_id) ";
                sqlInsertIntoRentLivingRoom += "DO UPDATE SET name = @name, person_kind = @personKind, name_last = @name_last, name_first = @name_first, name_company = @name_company, name_company_type = @name_company_type, name_company_type_position = @name_company_type_position, phone_number = @phone_number, mobile_phone_number = @mobile_phone_number, contact_name = @contact_name, location_postal_code = @location_postal_code, location_full = @location_full, location_machiaza_id = @location_machiaza_id, location_prefecture = @location_prefecture, location_county = @location_county, location_city = @location_city, location_ward = @location_ward, location_oaza = @location_oaza, location_choume = @location_choume, location_edaban = @location_edaban, remarks = @remarks, updated_at = @updated_at";

                cmd.CommandText = sqlInsertIntoRentLivingRoom;

                cmd.Parameters.AddWithValue("@lessor_id", lessor.Id);
                cmd.Parameters.AddWithValue("@name", lessor.Name);
                cmd.Parameters.AddWithValue("@personKind", lessor.PersonKind.ToString());

                if (lessor is ZumenSearch.Domain.Entities.Person.PersonNatural naturalPerson)
                {
                    cmd.Parameters.AddWithValue("@name_last", naturalPerson.NameLast);
                    cmd.Parameters.AddWithValue("@name_first", naturalPerson.NameFirst);
                    // Clear legalPerson values
                    cmd.Parameters.AddWithValue("@name_company", string.Empty);
                    cmd.Parameters.AddWithValue("@name_company_type", string.Empty);
                    // TODO: check if int is ok
                    cmd.Parameters.AddWithValue("@name_company_type_position", 0);

                    cmd.Parameters.AddWithValue("@mobile_phone_number", naturalPerson.MobilePhoneNumber);
                    cmd.Parameters.AddWithValue("@contact_name", string.Empty);
                }
                else if (lessor is ZumenSearch.Domain.Entities.Person.PersonLegal legalPerson)
                {
                    // Clear naturalPerson values
                    cmd.Parameters.AddWithValue("@name_last", string.Empty);
                    cmd.Parameters.AddWithValue("@name_first", string.Empty);

                    cmd.Parameters.AddWithValue("@name_company", legalPerson.NameCompany);
                    cmd.Parameters.AddWithValue("@name_company_type", legalPerson.NameCompanyType);
                    // TODO: check if int is ok
                    cmd.Parameters.AddWithValue("@name_company_type_position", legalPerson.NameCompanyTypePosition);

                    cmd.Parameters.AddWithValue("@mobile_phone_number", string.Empty);
                    cmd.Parameters.AddWithValue("@contact_name", legalPerson.ContactName);
                }

                cmd.Parameters.AddWithValue("@phone_number", lessor.PhoneNumber);
                cmd.Parameters.AddWithValue("@location_postal_code", lessor.PostalCode);
                cmd.Parameters.AddWithValue("@location_full", lessor.Address);
                cmd.Parameters.AddWithValue("@location_machiaza_id", lessor.AddressLocation.MachiazaId);
                cmd.Parameters.AddWithValue("@location_prefecture", lessor.AddressLocation.Prefecture?.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_county", lessor.AddressLocation.CountyAndCity?.County ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_city", lessor.AddressLocation.CountyAndCity?.City ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_ward", lessor.AddressLocation.WardAndOaza?.Ward ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_oaza", lessor.AddressLocation.WardAndOaza?.Oaza ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_choume", lessor.AddressLocation.Choume?.Chou ?? string.Empty);
                cmd.Parameters.AddWithValue("@location_edaban", lessor.AddressLocation.Edaban);
                cmd.Parameters.AddWithValue("@remarks", lessor.Remarks);
                cmd.Parameters.AddWithValue("@updated_at", DateTimeOffset.UtcNow.ToString("s"));

                var result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    lessor.SetStatus(EntityStatus.Saved);
                    lessor.SetIsModified(false);
                }
                res.AffectedCount = result;

                // Commit
                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to update database tables. Transaction.Rollback()", nameof(UpsertRentLessor));

                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open", "Failed to Connect to a SQLite database file", nameof(UpsertRentLessor));

            return res;
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        //Debug.WriteLine(string.Format("{0} Entries Inserted to DB", res.AffectedCount.ToString()));

        return res;
    }

    public PersonsSearchResultWrapper SelectRentLessorsByKeyword(string keyword)
    {
        var res = new PersonsSearchResultWrapper();

        if (string.IsNullOrEmpty(keyword))
        {
            keyword = "*";
        }

        //Debug.WriteLine($"keyword is {keyword} @SelectRentResidentialsByNameKeyword() in DataAccessService");

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            if (keyword == "*")
            {
                cmd.CommandText = "SELECT lessor_id, name, person_kind, remarks FROM rent_lessors";
            }
            else
            {
                cmd.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT lessor_id, name, person_kind, remarks FROM rent_lessors WHERE REPLACE(REPLACE(name, ' ', ''), '　', '') LIKE '%{0}%'", keyword);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var s = Convert.ToString(reader["lessor_id"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(s))
                {
                    Debug.WriteLine("DataAccess::SelectRentLessorByKeyword: lessor_id is null or empty.");
                    continue;
                }

                ZumenSearch.Domain.Enums.PersonKindType? enumKind = null;
                var kind = reader.GetString(reader.GetOrdinal("person_kind")) ?? string.Empty;
                if (!string.IsNullOrEmpty(kind))
                {
                    if (Enum.TryParse<ZumenSearch.Domain.Enums.PersonKindType>(kind, out var parsedKind))
                    {
                        enumKind = parsedKind;
                    }
                }

                if (enumKind is null)
                {
                    Debug.WriteLine("DataAccess::SelectRentLessorByKeyword: EnumPersonKind is null.");
                    continue;
                }

                ZumenSearch.Application.SearchResults.PersonSearchResultItem item;
                if (enumKind == ZumenSearch.Domain.Enums.PersonKindType.Natural)
                {
                    item = new ZumenSearch.Application.SearchResults.PersonSearchResultItem(s, ZumenSearch.Domain.Enums.PersonKindType.Natural);
                }
                else if (enumKind == ZumenSearch.Domain.Enums.PersonKindType.Legal)
                {
                    item = new ZumenSearch.Application.SearchResults.PersonSearchResultItem(s, ZumenSearch.Domain.Enums.PersonKindType.Legal);
                }
                else
                {
                    continue;
                }

                item.SetName(Convert.ToString(reader["name"], CultureInfo.InvariantCulture) ?? "");

                //Debug.WriteLine($"Found rent residential item: {item.Name} @SelectRentResidentialsByNameKeyword() in DataAccessService");

                s = Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? "";
                item.Remarks = s;

                // Reset item Isdirty flag.
                item.SetIsModified(false);

                //res.AffectedCount++;

                res.PersonSearchResult.Add(item);
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentLessorsByKeyword));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.PersonResultWrapper SelectRentLessorById(string lessorId)
    {
        var res = new ZumenSearch.Application.Results.PersonResultWrapper();

        ZumenSearch.Domain.Entities.Base.PersonBase? person = null; //new ZumenSearch.Domain.Entities.Base.PersonBase(lessorId, EnumEntityStatus.Saved);

        if (string.IsNullOrEmpty(lessorId))
        {
            res.IsError = true;
            // TODO:
            return res;
        }

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();

            cmd.CommandText = "SELECT lessor_id, name, person_kind, name_last, name_first, name_company, name_company_type, name_company_type_position, phone_number, mobile_phone_number, contact_name, location_postal_code, location_full, location_machiaza_id, location_prefecture, location_county, location_city, location_ward, location_oaza, location_choume, location_edaban, remarks FROM rent_lessors WHERE lessor_id = @lessorId";
            cmd.Parameters.AddWithValue("@lessorId", lessorId);

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var s = Convert.ToString(reader["lessor_id"], CultureInfo.InvariantCulture);
                    if (string.IsNullOrEmpty(s))
                    {
                        Debug.WriteLine("DataAccess::SelectRentLessorById: lessor_id is null or empty for a lessor entry.");
                        continue;
                    }

                    person = GetPerson(reader, lessorId);

                    //res.AffectedCount++;

                    //break; // Assuming we only want the first match
                }
            }

            if (person is not null)
            {
                // Reset person Isdirty flag.
                person.SetStatus(EntityStatus.Saved);
                person.SetIsModified(false);
            }

            res.Person = person;
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRentLessorById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    private static string GetOptionalString(SqliteDataReader reader, string columnName)
    {
        try
        {
            var ordinal = reader.GetOrdinal(columnName);
            return ordinal >= 0 && !reader.IsDBNull(ordinal) ? Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture) ?? string.Empty : string.Empty;
        }
        catch (ArgumentOutOfRangeException)
        {
            return string.Empty;
        }
    }

    private static ZumenSearch.Domain.Entities.Base.PersonBase? GetPerson(SqliteDataReader reader, string personId)
    {
        // Do not try to access reader["person_id"] here because it may not be present in the SELECT query. Use the provided personId parameter instead.

        ZumenSearch.Domain.Entities.Base.PersonBase? person = null;

        ZumenSearch.Domain.Enums.PersonKindType? enumKind = null;
        var kind = reader.GetString(reader.GetOrdinal("person_kind")) ?? string.Empty;
        if (!string.IsNullOrEmpty(kind))
        {
            if (Enum.TryParse<ZumenSearch.Domain.Enums.PersonKindType>(kind, out var parsedKind))
            {
                enumKind = parsedKind;
            }
        }

        if (enumKind is null)
        {
            Debug.WriteLine("DataAccess::GetPerson: EnumPersonKind is null.");
            return null;
        }

        if (enumKind == ZumenSearch.Domain.Enums.PersonKindType.Natural)
        {
            person = new ZumenSearch.Domain.Entities.Person.PersonNatural(personId, EntityStatus.Saved);
        }
        else if (enumKind == ZumenSearch.Domain.Enums.PersonKindType.Legal)
        {
            person = new ZumenSearch.Domain.Entities.Person.PersonLegal(personId, EntityStatus.Saved);
        }

        if (person is null)
        {
            return null;
        }

        //s = Convert.ToString(reader["name"]) ?? "";
        person.SetName(reader.GetString(reader.GetOrdinal("name")) ?? string.Empty);

        if (person is ZumenSearch.Domain.Entities.Person.PersonNatural naturalPerson)
        {
            naturalPerson.NameLast = Convert.ToString(reader["name_last"], CultureInfo.InvariantCulture) ?? "";
            naturalPerson.NameFirst = Convert.ToString(reader["name_first"], CultureInfo.InvariantCulture) ?? "";

            naturalPerson.MobilePhoneNumber = reader.GetString(reader.GetOrdinal("mobile_phone_number"));
        }
        else if (person is ZumenSearch.Domain.Entities.Person.PersonLegal legalPerson)
        {
            legalPerson.NameCompany = Convert.ToString(reader["name_company"], CultureInfo.InvariantCulture) ?? "";
            legalPerson.NameCompanyType = Convert.ToString(reader["name_company_type"], CultureInfo.InvariantCulture) ?? "";
            legalPerson.NameCompanyTypePosition = Convert.ToInt32(reader["name_company_type_position"], CultureInfo.InvariantCulture);// int

            legalPerson.ContactName = reader.GetString(reader.GetOrdinal("contact_name"));
        }

        person.PhoneNumber = reader.GetString(reader.GetOrdinal("phone_number"));
        person.PostalCode = reader.GetString(reader.GetOrdinal("location_postal_code"));
        person.Address = reader.GetString(reader.GetOrdinal("location_full"));

        var machiazaId = GetOptionalString(reader, "location_machiaza_id");
        var prefectureName = GetOptionalString(reader, "location_prefecture");
        var county = GetOptionalString(reader, "location_county");
        var city = GetOptionalString(reader, "location_city");
        var ward = GetOptionalString(reader, "location_ward");
        var oaza = GetOptionalString(reader, "location_oaza");
        var choume = GetOptionalString(reader, "location_choume");

        person.AddressLocation.SetMachiazaId(machiazaId);
        person.AddressLocation.SetPrefecture(PrefectureMaster.Prefectures.FirstOrDefault(p => p.Name == prefectureName));
        person.AddressLocation.SetCountyAndCity(string.IsNullOrEmpty(county) && string.IsNullOrEmpty(city) ? null : new CountyAndCity(machiazaId, county, city));
        person.AddressLocation.SetWardAndOaza(string.IsNullOrEmpty(ward) && string.IsNullOrEmpty(oaza) ? null : new WardAndOaza(machiazaId, ward, oaza));
        person.AddressLocation.SetChoume(string.IsNullOrEmpty(choume) ? null : new Choume(machiazaId, choume));
        person.AddressLocation.SetEdaban(GetOptionalString(reader, "location_edaban"));

        person.Remarks = Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? "";

        return person;
    }

    public ResultWrapper DeleteRentLessor(string lessorId)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrEmpty(lessorId))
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
                cmd.CommandText = string.Format(CultureInfo.InvariantCulture, "DELETE FROM rent_lessors WHERE lessor_id = '{0}';", lessorId);
                res.AffectedCount = cmd.ExecuteNonQuery();

                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                cmd.Transaction.Rollback();

                SetDatabaseError(res, ex, "cmd.ExecuteNonQuery(), cmd.Transaction.Commit", "Failed to delete database record. Transaction.Rollback()", nameof(DeleteRentLessor));

                return res;
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to a SQLite database file", nameof(DeleteRentLessor));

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
