using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Contrato para cálculo de custo normalizado de um tipo de comparação.
/// </summary>
public interface ICostRule
{
    ComparisonType Type { get; }
    bool IsComplete(ProductInput input);
    Cost? Compute(ProductInput input, RuleOptions? options = null);
}
