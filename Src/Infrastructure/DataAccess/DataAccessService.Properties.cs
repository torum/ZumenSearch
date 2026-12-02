using System.Globalization;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Results;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Enums;

namespace ZumenSearch.Infrastructure.DataAccess;

public sealed partial class DataAccessService
{
    #region == Properties ==

    public ZumenSearch.Application.Results.PropertySearchResultWrapper SelectRecentProperties()
    {
        var res = new PropertySearchResultWrapper();

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM properties ORDER BY updated_at DESC LIMIT 10"; // limit 10 for now.

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetString(reader.GetOrdinal("property_id")) ?? string.Empty; //Convert.ToString(reader["property_id"]);
                if (string.IsNullOrEmpty(id))
                {
                    Debug.WriteLine("DataAccess::SelectRecentProperties: property_id is null or empty .");
                    continue;
                }

                var enumKind = PropertyContextType.Unknown;
                var kind = reader.GetString(reader.GetOrdinal("property_context_type")) ?? string.Empty;
                if (!string.IsNullOrEmpty(kind))
                {
                    if (Enum.TryParse<PropertyContextType>(kind, out var parsedKind))
                    {
                        enumKind = parsedKind;
                    }
                    else
                    {
                        Debug.WriteLine($"property_context_type ({kind}) parse failed. @SelectRecentProperties()");
                    }
                }

                var item = new ZumenSearch.Application.SearchResults.PropertySearchResultItem(id, enumKind);

                var name = reader.GetString(reader.GetOrdinal("name")) ?? string.Empty;//Convert.ToString(reader["name"]) ?? "";
                item.SetName(name);

                item.ThumbnailFilename = reader.GetString(reader.GetOrdinal("thumbnail_filename")) ?? string.Empty;
 
                item.CreatedAt = reader.GetString(reader.GetOrdinal("created_at")) ?? string.Empty;//Convert.ToString(reader["created_at"]) ?? string.Empty;
                item.UpdatedAt = reader.GetString(reader.GetOrdinal("updated_at")) ?? string.Empty;//Convert.ToString(reader["updated_at"]) ?? string.Empty;

                //res.AffectedCount++;

                res.PropertySearchResult.Add(item);
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectRecentProperties));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    public ZumenSearch.Application.Results.PropertySearchResultWrapper SelectPropertiesByKeyword(string keyword, PropertySearchTarget searchTarget = PropertySearchTarget.PropertyName)
    {
        var res = new PropertySearchResultWrapper();

        if (string.IsNullOrEmpty(keyword))
        {
            keyword = "*";
        }

        var whereClause = searchTarget switch
        {
            PropertySearchTarget.PropertyName => "p.name LIKE @keyword ESCAPE '\\'",
            PropertySearchTarget.Address => "p.location_full LIKE @keyword ESCAPE '\\'",
            PropertySearchTarget.Station => "(p.train1_station_name LIKE @keyword ESCAPE '\\' OR p.train2_station_name LIKE @keyword ESCAPE '\\' OR p.train3_station_name LIKE @keyword ESCAPE '\\' OR p.train4_station_name LIKE @keyword ESCAPE '\\')",
            PropertySearchTarget.RailLine => "(p.train1_line_name LIKE @keyword ESCAPE '\\' OR p.train2_line_name LIKE @keyword ESCAPE '\\' OR p.train3_line_name LIKE @keyword ESCAPE '\\' OR p.train4_line_name LIKE @keyword ESCAPE '\\')",
            PropertySearchTarget.FudousanId => "p.fudousan_id LIKE @keyword ESCAPE '\\'",
            PropertySearchTarget.BrokerName => "EXISTS (SELECT 1 FROM brokers AS broker WHERE broker.name LIKE @keyword ESCAPE '\\' AND (EXISTS (SELECT 1 FROM brokers_properties AS relation WHERE relation.property_id = p.property_id AND relation.broker_id = broker.broker_id) OR EXISTS (SELECT 1 FROM brokers_residential_listings AS relation WHERE relation.property_id = p.property_id AND relation.broker_id = broker.broker_id) OR EXISTS (SELECT 1 FROM brokers_commercial_listings AS relation WHERE relation.property_id = p.property_id AND relation.broker_id = broker.broker_id) OR EXISTS (SELECT 1 FROM brokers_parking_listings AS relation WHERE relation.property_id = p.property_id AND relation.broker_id = broker.broker_id)))",
            PropertySearchTarget.LessorName => "EXISTS (SELECT 1 FROM rent_lessors AS lessor WHERE lessor.name LIKE @keyword ESCAPE '\\' AND (EXISTS (SELECT 1 FROM rent_lessors_properties AS relation WHERE relation.property_id = p.property_id AND relation.lessor_id = lessor.lessor_id) OR EXISTS (SELECT 1 FROM rent_lessors_residential_listings AS relation WHERE relation.property_id = p.property_id AND relation.lessor_id = lessor.lessor_id) OR EXISTS (SELECT 1 FROM rent_lessors_commercial_listings AS relation WHERE relation.property_id = p.property_id AND relation.lessor_id = lessor.lessor_id) OR EXISTS (SELECT 1 FROM rent_lessors_parking_listings AS relation WHERE relation.property_id = p.property_id AND relation.lessor_id = lessor.lessor_id)))",
            _ => throw new ArgumentOutOfRangeException(nameof(searchTarget), searchTarget, null)
        };

        _readerWriterLock.EnterReadLock();
        try
        {
            using var connection = new SqliteConnection(_connectionStringBuilder.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            if (keyword == "*")
            {
                cmd.CommandText = "SELECT * FROM properties ORDER BY updated_at DESC";
            }
            else
            {
                cmd.CommandText = $"SELECT * FROM properties AS p WHERE {whereClause} ORDER BY p.updated_at DESC";
                cmd.Parameters.AddWithValue("@keyword", "%" + EscapeLikeValue(keyword) + "%");
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var s = Convert.ToString(reader["property_id"], CultureInfo.InvariantCulture);
                if (string.IsNullOrEmpty(s))
                {
                    Debug.WriteLine("DataAccess::SelectPropertiesByKeyword: propertyId is null or empty for a rent residential.");
                    continue;
                }

                var enumKind = PropertyContextType.Unknown;
                var kind = reader.GetString(reader.GetOrdinal("property_context_type")) ?? string.Empty;
                if (!string.IsNullOrEmpty(kind))
                {
                    if (Enum.TryParse<PropertyContextType>(kind, out var parsedKind))
                    {
                        enumKind = parsedKind;
                    }
                }

                var item = new ZumenSearch.Application.SearchResults.PropertySearchResultItem(s, enumKind);

                item.SetName(reader.GetString(reader.GetOrdinal("name")) ?? string.Empty);

                item.ThumbnailFilename = reader.GetString(reader.GetOrdinal("thumbnail_filename")) ?? string.Empty;
                item.CreatedAt = reader.GetString(reader.GetOrdinal("created_at")) ?? string.Empty;//Convert.ToString(reader["created_at"]) ?? string.Empty;
                item.UpdatedAt = reader.GetString(reader.GetOrdinal("updated_at")) ?? string.Empty;//Convert.ToString(reader["updated_at"]) ?? string.Empty;

                // TODO: More properties should be added here as needed.


                // Reset item Isdirty flag.
                item.SetIsModified(false);

                //res.AffectedCount++;

                res.PropertySearchResult.Add(item);
            }
        }
        catch (Exception ex)
        {
            SetDatabaseError(res, ex, "connection.Open(), reader.Read()", "Failed to connect to or read a SQLite database file", nameof(SelectPropertiesByKeyword));
        }
        finally
        {
            _readerWriterLock.ExitReadLock();
        }

        return res;
    }

    #endregion

}
