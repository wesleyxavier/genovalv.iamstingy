using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Unidade suportada com fator de conversão para a unidade-base.
/// </summary>
public sealed record MeasureUnit(string Unit, decimal PerBase, decimal UnitsPerInput = 1m);

/// <summary>
/// Regra genérica de cálculo por unidade-base para Peso, Líquido, Unidade e Comprimento.
/// </summary>
public sealed class MeasureCostRule : ICostRule
{
    private readonly IReadOnlyDictionary<string, MeasureUnit> _unitsByName;
    private readonly string _baseSuffix;
    private readonly string? _subSuffix;
    private readonly decimal? _alwaysSecondaryMultiplier;
    private readonly string? _alwaysSecondarySuffix;

    public MeasureCostRule(
        ComparisonType type,
        IEnumerable<MeasureUnit> units,
        string baseSuffix,
        string? subSuffix = null,
        decimal? alwaysSecondaryMultiplier = null,
        string? alwaysSecondarySuffix = null)
    {
        ArgumentNullException.ThrowIfNull(units);
        ArgumentException.ThrowIfNullOrWhiteSpace(baseSuffix);

        Type = type;
        _unitsByName = units.ToDictionary(u => u.Unit, u => u, StringComparer.Ordinal);
        _baseSuffix = baseSuffix;
        _subSuffix = subSuffix;
        _alwaysSecondaryMultiplier = alwaysSecondaryMultiplier;
        _alwaysSecondarySuffix = alwaysSecondarySuffix;
    }

    public ComparisonType Type { get; }

    public bool IsComplete(ProductInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var qty = DecimalInputHelper.ParseDecimal(input.Qty);
        return input.PriceCents > 0
            && qty is > 0m
            && _unitsByName.ContainsKey(input.Unit);
    }

    public Cost? Compute(ProductInput input, RuleOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        var qty = DecimalInputHelper.ParseDecimal(input.Qty);
        if (input.PriceCents <= 0
            || qty is null or <= 0m
            || !_unitsByName.TryGetValue(input.Unit, out var unit))
        {
            return null;
        }

        // RN01/RN09: uma única divisão decimal evita perda de precisão intermediária.
        var cost = (input.PriceCents / 100m) * unit.PerBase / (qty.Value * unit.UnitsPerInput);
        var primary = new CostLine(cost, _baseSuffix);

        if (_alwaysSecondaryMultiplier.HasValue && !string.IsNullOrEmpty(_alwaysSecondarySuffix))
        {
            return new Cost(
                primary,
                new CostLine(cost * _alwaysSecondaryMultiplier.Value, _alwaysSecondarySuffix));
        }

        var secondary = !string.IsNullOrEmpty(_subSuffix) && qty.Value < unit.PerBase
            ? new CostLine(cost / 10m, _subSuffix)
            : null;

        return new Cost(primary, secondary);
    }
}
