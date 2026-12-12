using System.Globalization;

namespace MaoDeVaca.Domain.Formatting;

/// <summary>
/// Utilitário para entrada monetária em centavos e formatação simples de campo de preço.
/// </summary>
public static class MoneyInputHelper
{
    private const int MaxDigits = 9;

    public static int PriceCentsFromInput(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return 0;
        }

        Span<char> buffer = stackalloc char[MaxDigits];
        var count = 0;

        foreach (var ch in raw)
        {
            if (ch is >= '0' and <= '9')
            {
                buffer[count++] = ch;
                if (count == MaxDigits)
                {
                    break;
                }
            }
        }

        if (count == 0)
        {
            return 0;
        }

        return int.Parse(buffer[..count], NumberStyles.None, CultureInfo.InvariantCulture);
    }

    public static string FormatCentsField(int cents)
    {
        if (cents <= 0)
        {
            return string.Empty;
        }

        var reais = cents / 100;
        var centavos = cents % 100;
        return string.Create(CultureInfo.InvariantCulture, $"{reais},{centavos:00}");
    }
}
