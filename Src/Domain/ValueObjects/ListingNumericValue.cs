using System.Globalization;
using System.Text;

namespace ZumenSearch.Domain.ValueObjects;

public static class ListingNumericValue
{
    public const decimal MaximumYen = 1_000_000_000_000m;
    public const decimal MaximumArea = 1_000_000m;
    public const decimal MaximumPercent = 1_000_000m;

    public static decimal? ParseOptional(string text, decimal maximum, int decimals, CultureInfo culture, string label)
    {
        var normalized = text.Trim().Normalize(NormalizationForm.FormKC);
        if (normalized.Length == 0)
        {
            return null;
        }

        var separator = culture.NumberFormat.NumberDecimalSeparator;
        var separatorIndex = normalized.IndexOf(separator, StringComparison.Ordinal);
        var fraction = separatorIndex < 0 ? string.Empty : normalized[(separatorIndex + separator.Length)..].TrimEnd('0');
        if (fraction.Length > decimals || !decimal.TryParse(normalized, NumberStyles.Number, culture, out var value) || value < 0 || value > maximum)
        {
            throw new ArgumentException($"{label}は0以上{maximum.ToString("N0", culture)}以下、小数点以下{decimals}桁以内で入力してください。");
        }

        return value;
    }

    public static long Scale(decimal value, decimal maximum, int decimals, string label)
    {
        var multiplier = decimals == 0 ? 1m : 100m;
        if (value < 0 || value > maximum || decimal.Truncate(value * multiplier) != value * multiplier)
        {
            throw new ArgumentException($"{label}は0以上{maximum.ToString("N0", CultureInfo.CurrentCulture)}以下、小数点以下{decimals}桁以内で入力してください。");
        }

        return decimal.ToInt64(value * multiplier);
    }

    public static object ToDatabase(string text, decimal maximum, int decimals, string label)
    {
        var value = ParseOptional(text, maximum, decimals, CultureInfo.InvariantCulture, label);
        return value is { } number ? Scale(number, maximum, decimals, label) : DBNull.Value;
    }

    public static object CommissionToDatabase(string text, bool isPercent, string label)
    {
        var maximum = isPercent ? MaximumPercent : MaximumYen;
        var value = ParseOptional(text, maximum, isPercent ? 2 : 0, CultureInfo.InvariantCulture, label);
        return value is { } number ? Scale(number, maximum, 2, label) : DBNull.Value;
    }

    public static string FromDatabase(object value, int decimals)
    {
        return value is DBNull ? string.Empty : (Convert.ToInt64(value, CultureInfo.InvariantCulture) / (decimals == 0 ? 1m : 100m)).ToString(CultureInfo.InvariantCulture);
    }
}
