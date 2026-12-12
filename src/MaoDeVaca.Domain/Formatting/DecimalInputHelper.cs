using System.Globalization;
using System.Text.RegularExpressions;

namespace MaoDeVaca.Domain.Formatting;

/// <summary>
/// Utilitário para parsing e sanitização de entradas decimais e inteiras com vírgula ou ponto.
/// </summary>
public static partial class DecimalInputHelper
{
    private const int DefaultDecimalMaxLength = 9;
    private const int DefaultIntegerMaxLength = 4;

    [GeneratedRegex(@"^\d+(\.\d+)?$", RegexOptions.CultureInvariant)]
    private static partial Regex ValidDecimalPattern();

    public static decimal? ParseDecimal(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var normalized = raw.Trim().Replace(',', '.');
        var dotIndex = normalized.IndexOf('.');
        if (dotIndex >= 0 && dotIndex == normalized.Length - 1)
        {
            normalized = normalized[..^1];
        }

        if (normalized.Length == 0 || !ValidDecimalPattern().IsMatch(normalized))
        {
            return null;
        }

        return decimal.TryParse(
            normalized,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : null;
    }

    public static string SanitizeDecimalInput(string? raw, int maxLength = DefaultDecimalMaxLength)
    {
        if (string.IsNullOrEmpty(raw) || maxLength <= 0)
        {
            return string.Empty;
        }

        Span<char> buffer = maxLength <= 64 ? stackalloc char[maxLength] : new char[maxLength];
        var count = 0;
        var hasSeparator = false;

        foreach (var ch in raw)
        {
            if (ch is >= '0' and <= '9')
            {
                buffer[count++] = ch;
            }
            else if (ch is ',' or '.' && !hasSeparator)
            {
                buffer[count++] = ',';
                hasSeparator = true;
            }

            if (count == maxLength)
            {
                break;
            }
        }

        return new string(buffer[..count]);
    }

    public static string SanitizeIntegerInput(string? raw, int maxLength = DefaultIntegerMaxLength)
    {
        if (string.IsNullOrEmpty(raw) || maxLength <= 0)
        {
            return string.Empty;
        }

        Span<char> buffer = maxLength <= 64 ? stackalloc char[maxLength] : new char[maxLength];
        var count = 0;

        foreach (var ch in raw)
        {
            if (ch is >= '0' and <= '9')
            {
                buffer[count++] = ch;
                if (count == maxLength)
                {
                    break;
                }
            }
        }

        return new string(buffer[..count]);
    }
}
