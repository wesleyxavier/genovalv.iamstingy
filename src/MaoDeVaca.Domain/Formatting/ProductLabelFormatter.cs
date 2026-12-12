namespace MaoDeVaca.Domain.Formatting;

/// <summary>
/// Formata os rótulos sequenciais dos cartões de produto (Produto A..T).
/// </summary>
public static class ProductLabelFormatter
{
    public static string Format(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (index < ComparisonConstants.MaxCards)
        {
            var letter = (char)('A' + index);
            return $"Produto {letter}";
        }

        return $"Produto {index + 1}";
    }
}
