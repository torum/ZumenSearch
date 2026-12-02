using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Domain.Entities.Person;
using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Broker ==

    ZumenSearch.Application.Results.PersonsSearchResultWrapper IPersonRepository.SelectBrokersByKeyword(string keyword) => SelectBrokersByKeyword(keyword);

    ZumenSearch.Application.Results.PersonsSearchResultWrapper IPersonRepository.SelectBrokers(ZumenSearch.Application.SearchResults.BrokerSearchCriteria criteria) => SelectBrokers(criteria);

    ZumenSearch.Application.Results.PersonResultWrapper IPersonRepository.SelectBrokerById(string brokerId) => SelectBrokerById(brokerId);

    ResultWrapper IPersonRepository.UpsertBroker(ZumenSearch.Domain.Entities.Base.PersonBase broker) => UpsertBroker(broker);

    ResultWrapper IPersonRepository.DeleteBroker(string brokerId) => DeleteBroker(brokerId);

    public ResultWrapper UpsertBroker(ZumenSearch.Domain.Entities.Base.PersonBase broker)
    {
        var res = new ResultWrapper();

        if (broker is null || string.IsNullOrWhiteSpace(broker.Id))
        {
            res.IsError = true;
            res.Error.Description = "Broker ID is empty.";
            return res;
        }

        _readerWriterLock.EnterWriteLock();

        try
        {
            using var connection =
                new SqliteConnection(_connectionStringBuilder.ConnectionString);

            connection.Open();

            using var command = connection.CreateCommand();
            using var transaction = connection.BeginTransaction();

            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO brokers (
                    broker_id,
                    name,
                    person_kind,
                    name_last,
                    name_first,
                    name_company,
                    name_company_type,
                    name_company_type_position,
                    phone_number,
                    mobile_phone_number,
                    contact_name,
                    location_postal_code,
                    location_full,
                    location_machiaza_id,
                    location_prefecture,
                    location_county,
                    location_city,
                    location_ward,
                    location_oaza,
                    location_choume,
                    location_edaban,
                    remarks,
                    updated_at
                )
                VALUES (
                    @brokerId,
                    @name,
                    @personKind,
                    @nameLast,
                    @nameFirst,
                    @nameCompany,
                    @nameCompanyType,
                    @nameCompanyTypePosition,
                    @phoneNumber,
                    @mobilePhoneNumber,
                    @contactName,
                    @locationPostalCode,
                    @locationFull,
                    @locationMachiazaId,
                    @locationPrefecture,
                    @locationCounty,
                    @locationCity,
                    @locationWard,
                    @locationOaza,
                    @locationChoume,
                    @locationEdaban,
                    @remarks,
                    @updatedAt
                )
                ON CONFLICT (broker_id) DO UPDATE SET
                    name = excluded.name,
                    person_kind = excluded.person_kind,
                    name_last = excluded.name_last,
                    name_first = excluded.name_first,
                    name_company = excluded.name_company,
                    name_company_type = excluded.name_company_type,
                    name_company_type_position = excluded.name_company_type_position,
                    phone_number = excluded.phone_number,
                    mobile_phone_number = excluded.mobile_phone_number,
                    contact_name = excluded.contact_name,
                    location_postal_code = excluded.location_postal_code,
                    location_full = excluded.location_full,
                    location_machiaza_id = excluded.location_machiaza_id,
                    location_prefecture = excluded.location_prefecture,
                    location_county = excluded.location_county,
                    location_city = excluded.location_city,
                    location_ward = excluded.location_ward,
                    location_oaza = excluded.location_oaza,
                    location_choume = excluded.location_choume,
                    location_edaban = excluded.location_edaban,
                    remarks = excluded.remarks,
                    updated_at = excluded.updated_at;
                """;

            command.Parameters.AddWithValue("@brokerId", broker.Id);
            command.Parameters.AddWithValue("@name", broker.Name);
            command.Parameters.AddWithValue("@personKind", broker.PersonKind.ToString());
            command.Parameters.AddWithValue("@phoneNumber", broker.PhoneNumber);
            command.Parameters.AddWithValue("@mobilePhoneNumber", broker is PersonNatural naturalPerson ? naturalPerson.MobilePhoneNumber : string.Empty);
            command.Parameters.AddWithValue("@contactName", broker is PersonLegal legalPerson ? legalPerson.ContactName : string.Empty);
            command.Parameters.AddWithValue("@locationPostalCode", broker.PostalCode);
            command.Parameters.AddWithValue("@locationFull", broker.Address);
            command.Parameters.AddWithValue("@locationMachiazaId", broker.AddressLocation.MachiazaId);
            command.Parameters.AddWithValue("@locationPrefecture", broker.AddressLocation.Prefecture?.Name ?? string.Empty);
            command.Parameters.AddWithValue("@locationCounty", broker.AddressLocation.CountyAndCity?.County ?? string.Empty);
            command.Parameters.AddWithValue("@locationCity", broker.AddressLocation.CountyAndCity?.City ?? string.Empty);
            command.Parameters.AddWithValue("@locationWard", broker.AddressLocation.WardAndOaza?.Ward ?? string.Empty);
            command.Parameters.AddWithValue("@locationOaza", broker.AddressLocation.WardAndOaza?.Oaza ?? string.Empty);
            command.Parameters.AddWithValue("@locationChoume", broker.AddressLocation.Choume?.Chou ?? string.Empty);
            command.Parameters.AddWithValue("@locationEdaban", broker.AddressLocation.Edaban);
            command.Parameters.AddWithValue("@remarks", broker.Remarks);
            command.Parameters.AddWithValue("@updatedAt", DateTimeOffset.UtcNow.ToString("s"));

            if (broker is ZumenSearch.Domain.Entities.Person.PersonNatural natural)
            {
                command.Parameters.AddWithValue("@nameLast", natural.NameLast);
                command.Parameters.AddWithValue("@nameFirst", natural.NameFirst);
                command.Parameters.AddWithValue("@nameCompany", string.Empty);
                command.Parameters.AddWithValue("@nameCompanyType", string.Empty);
                command.Parameters.AddWithValue("@nameCompanyTypePosition", 0);
            }
            else if (broker is ZumenSearch.Domain.Entities.Person.PersonLegal legal)
            {
                command.Parameters.AddWithValue("@nameLast", string.Empty);
                command.Parameters.AddWithValue("@nameFirst", string.Empty);
                command.Parameters.AddWithValue("@nameCompany", legal.NameCompany);
                command.Parameters.AddWithValue("@nameCompanyType", legal.NameCompanyType);
                command.Parameters.AddWithValue("@nameCompanyTypePosition",legal.NameCompanyTypePosition);
            }
            else
            {
                command.Parameters.AddWithValue("@nameLast", string.Empty);
                command.Parameters.AddWithValue("@nameFirst", string.Empty);
                command.Parameters.AddWithValue("@nameCompany", string.Empty);
                command.Parameters.AddWithValue("@nameCompanyType", string.Empty);
                command.Parameters.AddWithValue("@nameCompanyTypePosition", 0);
            }

            res.AffectedCount = command.ExecuteNonQuery();
            transaction.Commit();

            broker.SetStatus(EntityStatus.Saved);

            broker.SetIsModified(false);
        }
        catch (Exception ex)
        {
            SetDatabaseError(
                res,
                ex,
                "command.ExecuteNonQuery(), transaction.Commit()",
                "Failed to upsert broker.",
                nameof(UpsertBroker));
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        return res;
    }

    public PersonsSearchResultWrapper SelectBrokersByKeyword(string keyword)
    {
        var res = new PersonsSearchResultWrapper();
        var searchAll = string.IsNullOrWhiteSpace(keyword) || keyword.Trim() == "*";

        _readerWriterLock.EnterReadLock();

        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = searchAll
                ? """
              SELECT broker_id, name, person_kind, remarks
              FROM brokers
              ORDER BY name;
              """
                : """
              SELECT broker_id, name, person_kind, remarks
              FROM brokers
              WHERE REPLACE(REPLACE(name, ' ', ''), '　', '')
                    LIKE @keyword
              ORDER BY name;
              """;

            if (!searchAll)
            {
                command.Parameters.AddWithValue("@keyword", $"%{keyword.Trim()}%");
            }

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var brokerId = Convert.ToString(reader["broker_id"], CultureInfo.InvariantCulture);

                if (string.IsNullOrWhiteSpace(brokerId))
                {
                    continue;
                }

                var personKindText = Convert.ToString(reader["person_kind"], CultureInfo.InvariantCulture) ?? string.Empty;

                if (!Enum.TryParse<ZumenSearch.Domain.Enums.PersonKindType>(personKindText, out var personKind) || personKind == ZumenSearch.Domain.Enums.PersonKindType.Undetermined)
                {
                    continue;
                }

                var item = new ZumenSearch.Application.SearchResults.PersonSearchResultItem(brokerId, personKind)
                {
                    Remarks = Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty
                };

                item.SetName(Convert.ToString(reader["name"], CultureInfo.InvariantCulture) ?? string.Empty);
                item.SetIsModified(false);

                res.PersonSearchResult.Add(item);
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to read brokers.", nameof(SelectBrokersByKeyword));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public PersonsSearchResultWrapper SelectBrokers(ZumenSearch.Application.SearchResults.BrokerSearchCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var res = new PersonsSearchResultWrapper();
        _readerWriterLock.EnterReadLock();

        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            var conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(criteria.Keyword) && criteria.Keyword.Trim() != "*")
            {
                AddTextFilter(criteria.Keyword, "(name LIKE @keyword ESCAPE '\\' OR phone_number LIKE @keyword ESCAPE '\\' OR mobile_phone_number LIKE @keyword ESCAPE '\\' OR contact_name LIKE @keyword ESCAPE '\\' OR location_postal_code LIKE @keyword ESCAPE '\\' OR location_full LIKE @keyword ESCAPE '\\' OR remarks LIKE @keyword ESCAPE '\\')", "keyword");
            }

            if (criteria.PersonKind is { } selectedPersonKind)
            {
                conditions.Add("person_kind = @personKind");
                command.Parameters.AddWithValue("@personKind", selectedPersonKind.ToString());
            }

            if (criteria.PersonKind == PersonKindType.Natural)
            {
                AddTextFilter(criteria.NameLast, "name_last LIKE @nameLast ESCAPE '\\'", "nameLast");
                AddTextFilter(criteria.NameFirst, "name_first LIKE @nameFirst ESCAPE '\\'", "nameFirst");
                AddTextFilter(criteria.MobilePhoneNumber, "mobile_phone_number LIKE @mobilePhoneNumber ESCAPE '\\'", "mobilePhoneNumber");
            }
            else if (criteria.PersonKind == PersonKindType.Legal)
            {
                AddTextFilter(criteria.NameCompany, "name_company LIKE @nameCompany ESCAPE '\\'", "nameCompany");
                AddTextFilter(criteria.NameCompanyType, "name_company_type LIKE @nameCompanyType ESCAPE '\\'", "nameCompanyType");
                AddTextFilter(criteria.ContactName, "contact_name LIKE @contactName ESCAPE '\\'", "contactName");
            }

            AddTextFilter(criteria.PhoneNumber, "phone_number LIKE @phoneNumber ESCAPE '\\'", "phoneNumber");
            AddTextFilter(criteria.PostalCode, "location_postal_code LIKE @postalCode ESCAPE '\\'", "postalCode");
            AddTextFilter(criteria.Address, "location_full LIKE @address ESCAPE '\\'", "address");
            AddTextFilter(criteria.Remarks, "remarks LIKE @remarks ESCAPE '\\'", "remarks");

            command.CommandText = "SELECT broker_id, name, person_kind, remarks FROM brokers";
            if (conditions.Count > 0)
            {
                command.CommandText += " WHERE " + string.Join(" AND ", conditions);
            }
            command.CommandText += " ORDER BY name;";

            void AddTextFilter(string value, string condition, string parameterName)
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                conditions.Add(condition);
                command.Parameters.AddWithValue("@" + parameterName, "%" + EscapeLikeValue(value) + "%");
            }

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var brokerId = Convert.ToString(reader["broker_id"], CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(brokerId))
                {
                    continue;
                }

                var personKindText = Convert.ToString(reader["person_kind"], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!Enum.TryParse<PersonKindType>(personKindText, out var personKind) || personKind == PersonKindType.Undetermined)
                {
                    continue;
                }

                var item = new ZumenSearch.Application.SearchResults.PersonSearchResultItem(brokerId, personKind)
                {
                    Remarks = Convert.ToString(reader["remarks"], CultureInfo.InvariantCulture) ?? string.Empty
                };

                item.SetName(Convert.ToString(reader["name"], CultureInfo.InvariantCulture) ?? string.Empty);
                item.SetIsModified(false);
                res.PersonSearchResult.Add(item);
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to search brokers.", nameof(SelectBrokers));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.PersonResultWrapper SelectBrokerById(string brokerId)
    {
        var res = new ZumenSearch.Application.Results.PersonResultWrapper();

        if (string.IsNullOrWhiteSpace(brokerId))
        {
            res.IsError = true;
            res.Error.Description = "Broker ID is empty.";
            return res;
        }

        _readerWriterLock.EnterReadLock();

        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = """
        SELECT
            broker_id,
            name,
            person_kind,
            name_last,
            name_first,
            name_company,
            name_company_type,
            name_company_type_position,
            phone_number,
            mobile_phone_number,
            contact_name,
            location_postal_code,
            location_full,
            location_machiaza_id,
            location_prefecture,
            location_county,
            location_city,
            location_ward,
            location_oaza,
            location_choume,
            location_edaban,
            remarks
        FROM brokers
        WHERE broker_id = @brokerId;
        """;

            command.Parameters.AddWithValue("@brokerId", brokerId);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                res.Person = GetPerson(reader, brokerId);

                if (res.Person is not null)
                {
                    res.Person.SetStatus(EntityStatus.Saved);
                    res.Person.SetIsModified(false);
                }
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to read broker.", nameof(SelectBrokerById));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ResultWrapper DeleteBroker(string brokerId)
    {
        var res = new ResultWrapper();

        if (string.IsNullOrWhiteSpace(brokerId))
        {
            res.IsError = true;
            res.Error.Description = "Broker ID is empty.";
            return res;
        }

        _readerWriterLock.EnterWriteLock();

        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                DELETE FROM brokers
                WHERE broker_id = @brokerId;
                """;

            command.Parameters.AddWithValue("@brokerId", brokerId);

            res.AffectedCount = command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "command.ExecuteNonQuery()", "Failed to delete broker.", nameof(DeleteBroker));
        }
        finally
        {
            _readerWriterLock.ExitWriteLock();
        }

        return res;
    }

    #endregion


}
