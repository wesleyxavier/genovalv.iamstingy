using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Motor puro de comparação, cálculo e ranking estável sem reordenação de cartões.
/// </summary>
public static class ComparisonEngine
{
    public const string TypeMismatchMessage =
        "Compare peso com peso, ou papel higiênico com papel higiênico.";

    public static string? CheckTypeCompatibility(IEnumerable<ComparisonType> types)
    {
        ArgumentNullException.ThrowIfNull(types);
        return types.Distinct().Skip(1).Any() ? TypeMismatchMessage : null;
    }

    public static ComparisonResult Compare(
        ComparisonType type,
        IReadOnlyList<ProductInput> cards,
        RuleOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(cards);

        var rule = CostRuleRegistry.Get(type);
        var costs = new Cost?[cards.Count];
        var completeIndices = new List<int>(cards.Count);
        var results = new CardResult[cards.Count];

        for (var i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            var cost = rule.Compute(card, options);
            costs[i] = cost;
            if (cost is not null)
            {
                completeIndices.Add(i);
            }

            results[i] = new CardResult(card.Id, CardStatus.Pending, null, null, null);
        }

        var ready = completeIndices.Count >= ComparisonConstants.MinCards;
        if (!ready)
        {
            return new ComparisonResult(ready, completeIndices.Count, results);
        }

        var sorted = completeIndices
            .OrderBy(i => costs[i]!.Primary.Value)
            .ThenBy(i => i)
            .ToList();

        var winnerCost = costs[sorted[0]]!.Primary.Value;

        for (var pos = 0; pos < sorted.Count; pos++)
        {
            var idx = sorted[pos];
            var cost = costs[idx]!;
            var diffPct = winnerCost == 0m
                ? 0m
                : (cost.Primary.Value - winnerCost) / winnerCost * 100m;

            var status = pos == 0
                ? CardStatus.Winner
                : diffPct < ComparisonConstants.TieThresholdPct
                    ? CardStatus.Tie
                    : CardStatus.Worse;

            results[idx] = new CardResult(
                cards[idx].Id,
                status,
                pos + 1,
                cost,
                diffPct);
        }

        return new ComparisonResult(ready, completeIndices.Count, results);
    }
}
