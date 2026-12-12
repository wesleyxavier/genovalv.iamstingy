using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Registro central das regras de cálculo por tipo de comparação.
/// </summary>
public static class CostRuleRegistry
{
    private static readonly IReadOnlyDictionary<ComparisonType, ICostRule> Rules =
        new Dictionary<ComparisonType, ICostRule>
        {
            [ComparisonType.Peso] = new MeasureCostRule(
                ComparisonType.Peso,
                [new("g", 1000m), new("kg", 1m)],
                "/kg",
                subSuffix: "/100g"),
            [ComparisonType.Liquido] = new MeasureCostRule(
                ComparisonType.Liquido,
                [new("ml", 1000m), new("L", 1m)],
                "/L",
                subSuffix: "/100ml"),
            [ComparisonType.Unidade] = new MeasureCostRule(
                ComparisonType.Unidade,
                [new("un", 1m)],
                "/un"),
            [ComparisonType.Comprimento] = new MeasureCostRule(
                ComparisonType.Comprimento,
                [new("cm", 100m), new("m", 1m)],
                "/m",
                alwaysSecondaryMultiplier: 100m,
                alwaysSecondarySuffix: "/100 m"),
            [ComparisonType.Papel] = new PapelPlaceholderCostRule()
        };

    public static ICostRule Get(ComparisonType type)
    {
        if (!Rules.TryGetValue(type, out var rule))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Tipo de comparação inválido.");
        }

        return rule;
    }

    private sealed class PapelPlaceholderCostRule : ICostRule
    {
        public ComparisonType Type => ComparisonType.Papel;

        public bool IsComplete(ProductInput input) => false;

        public Cost? Compute(ProductInput input, RuleOptions? options = null) => null;
    }
}
