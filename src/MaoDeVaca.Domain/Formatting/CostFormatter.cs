using System.Globalization;
using MaoDeVaca.Domain.Comparison;

namespace MaoDeVaca.Domain.Formatting;

/// <summary>
/// Formata números, valores monetários, custos unitários e percentuais em pt-BR independente do locale do SO.
/// </summary>
public static class CostFormatter
{
    private static readonly NumberFormatInfo PtBrNumberFormat = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberGroupSizes = [3]
    };

    public static string FormatNumber(decimal value, int places = 2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(places);

        var rounded = decimal.Round(value, places, MidpointRounding.AwayFromZero);
        return rounded.ToString($"N{places}", PtBrNumberFormat);
    }

    public static string FormatBrl(decimal value)
        => $"R$ {FormatNumber(value, 2)}";

    public static string FormatCostLine(CostLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return $"{FormatBrl(line.Value)}{line.Suffix}";
    }

    public static string FormatDiffPct(decimal pct)
        => $"+{FormatNumber(pct, 1)}%";
}
