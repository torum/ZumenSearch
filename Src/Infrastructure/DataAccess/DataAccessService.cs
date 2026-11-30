using System.Data;
using Microsoft.Data.Sqlite;
using ZumenSearch.Application.Contracts;
using ZumenSearch.Application.Results;
using ZumenSearch.Infrastructure.DataAccess.Contracts;

namespace ZumenSearch.Infrastructure.DataAccess;

// Repository

// <summary>
// DataAccessService provides data access functionalities for managing properties (buildings) and listings (rooms/units) and related data in the application.
// </summary>

// TODO:
// * [Localization] Translate error messages to Japanese for user-facing errors.

public sealed partial class DataAccessService : IDataAccessService, IPropertySearchRepository, IRentResidentialPropertyRepository, IPersonRepository, IRentResidentialListingRepository, IRentCommercialPropertyRepository, IRentCommercialListingRepository, IDisposable
{
    private SqliteConnectionStringBuilder _connectionStringBuilder = [];

    private readonly ReaderWriterLockSlim _readerWriterLock = new();

    #region == Errors ==

    private static void SetSearchInputError(ResultWrapperBase result, ArgumentException exception, string method)
    {
        result.IsError = true;
        result.Error.Type = ErrorInfo.ErrType.UserInput;
        result.Error.Title = "検索条件を確認してください";
        result.Error.Message = exception.Message;
        result.Error.FullDump = exception.ToString();
        result.Error.OccuredAt = DateTime.Now;
        result.Error.Operation = "Validate search criteria";
        result.Error.MethodName = $"{nameof(DataAccessService)}.{method}";
    }

    private static void SetDatabaseError(ResultWrapperBase result, Exception exception, string operation, string description, string method)
    {
        result.IsError = true;
        result.Error.Type = ErrorInfo.ErrType.DB;
        result.Error.Code = "";

        result.Error.Title = $"Error: {exception.GetType().FullName}";

        if (exception.InnerException != null)
        {
            result.Error.Message = exception.InnerException.Message;
        }
        else
        {
            result.Error.Message = exception.Message;
        }
        result.Error.Description = description;
        result.Error.FullDump = exception.ToString();

        result.Error.OccuredAt = DateTime.Now;
        result.Error.Operation = operation;
        result.Error.MethodName = $"{nameof(DataAccessService)}.{method}";//$"{nameof(DataAccessService)}{exception.TargetSite?.Name}";

    }

    #endregion

    // Unused for now
    #region == ColumnExists check ==

    private static bool ColumnExists(IDataRecord dr, string columnName)
    {
        for (var i = 0; i < dr.FieldCount; i++)
        {
            if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false; ;
    }

    private static string EscapeSingleQuote(string s)
    {
        return s is null ? string.Empty : s.Replace("'", "''");
    }

    private static string RestoreSingleQuote(string s)
    {
        return s is null ? string.Empty : s.Replace("''", "'");
    }

    #endregion

    private static void AddBuildingAgeFilter(List<string> conditions, SqliteCommand command, double maximumAgeYears)
    {
        if (double.IsNaN(maximumAgeYears))
        {
            return;
        }

        if (!double.IsFinite(maximumAgeYears) || maximumAgeYears < 0)
        {
            throw new ArgumentException("築年数の上限は0以上の有限の数値を入力してください。");
        }

        var now = DateTime.Now;
        conditions.Add("r.built_year_month <> '' AND (@currentMonth - (CAST(substr(r.built_year_month, 1, 4) AS INTEGER) * 12 + CAST(substr(r.built_year_month, 6, 2) AS INTEGER))) / 12.0 <= @maximumBuildingAge");
        command.Parameters.AddWithValue("@currentMonth", now.Year * 12 + now.Month);
        command.Parameters.AddWithValue("@maximumBuildingAge", maximumAgeYears);
    }

    private static string EscapeLikeValue(string value)
    {
        return value.Trim()
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
    }

    public void Dispose()
    {
        Debug.WriteLine("DataAccessService Dispose().");

        _readerWriterLock?.Dispose();

        GC.SuppressFinalize(this);
    }
}
