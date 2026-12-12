using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Regra de cálculo para papel higiênico por camada e por metro linear (RN10).
/// </summary>
public sealed class PapelCostRule : ICostRule
{
    public const string Per100mSuffix = "/100 m";
    public const string Per100mLayerSuffix = "/100 m de camada";

    public ComparisonType Type => ComparisonType.Papel;

    /// <summary>
    /// RN10: rolos vazio equivale a 1; retorna null se inválido (&lt;= 0 ou texto inválido).
    /// </summary>
    public static decimal? RollsOf(ProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (string.IsNullOrWhiteSpace(input.Rolls))
        {
            return 1m;
        }

        var parsed = DecimalInputHelper.ParseDecimal(input.Rolls);
        return parsed is > 0m ? parsed : null;
    }

    /// <summary>
    /// Metragem total = rolos * metros por rolo (metros &gt; 0).
    /// </summary>
    public static decimal? TotalMeters(ProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var rolls = RollsOf(input);
        var meters = DecimalInputHelper.ParseDecimal(input.Meters);
        if (rolls is null || meters is null || meters <= 0m)
        {
            return null;
        }

        return rolls.Value * meters.Value;
    }

    public bool IsComplete(ProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input.PriceCents > 0
            && input.Layers is 1 or 2
            && TotalMeters(input) is not null;
    }

    public Cost? Compute(ProductInput input, RuleOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        var total = TotalMeters(input);
        if (input.PriceCents <= 0 || input.Layers is not (1 or 2) || total is null)
        {
            return null;
        }

        var price = input.PriceCents / 100m;
        var per100m = price * 100m / total.Value;
        var per100mLayer = price * 100m / (total.Value * input.Layers);

        var meterLine = new CostLine(per100m, Per100mSuffix);
        var layerLine = new CostLine(per100mLayer, Per100mLayerSuffix);

        var mode = options?.PaperMode ?? PaperMode.Camada;
        return mode == PaperMode.Metro
            ? new Cost(meterLine, layerLine)
            : new Cost(layerLine, meterLine);
    }
}
