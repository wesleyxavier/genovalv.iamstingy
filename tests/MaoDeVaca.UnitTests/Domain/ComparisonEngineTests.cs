using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class ComparisonEngineTests
{
    private static int _nextId = 1;

    private static ProductInput Card(int priceCents = 0, string qty = "", string unit = "g") => new()
    {
        Id = _nextId++,
        PriceCents = priceCents,
        Qty = qty,
        Unit = unit
    };

    [Fact]
    public void Ranking_ShouldPickLowestCostWithoutReorderingCards_RN04()
    {
        var cards = new[]
        {
            Card(1000, "1", "kg"),
            Card(833, "1", "kg"),
            Card(900, "1", "kg")
        };

        var result = ComparisonEngine.Compare(ComparisonType.Peso, cards);

        Assert.True(result.Ready);
        Assert.Equal(3, result.CompleteCount);
        Assert.Equal(cards.Select(c => c.Id), result.Cards.Select(c => c.Id));
        Assert.Equal([3, 1, 2], result.Cards.Select(c => c.Position).ToArray());
        Assert.Equal([CardStatus.Worse, CardStatus.Winner, CardStatus.Worse], result.Cards.Select(c => c.Status).ToArray());
    }

    [Fact]
    public void DiffPct_ShouldComputeExpectedPercentage_RN05()
    {
        var result = ComparisonEngine.Compare(ComparisonType.Peso,
        [
            Card(944, "1", "kg"),
            Card(1000, "1", "kg")
        ]);

        Assert.Equal(0m, result.Cards[0].DiffPct);
        Assert.Equal("+5,9%", CostFormatter.FormatDiffPct(result.Cards[1].DiffPct!.Value));
    }

    [Fact]
    public void Compare700gVs1kg_ShouldMarkWinnerAndTieBelow1Pct()
    {
        var result = ComparisonEngine.Compare(ComparisonType.Peso,
        [
            Card(833, "700", "g"),
            Card(1200, "1", "kg")
        ]);

        Assert.Equal(CardStatus.Winner, result.Cards[0].Status);
        Assert.Equal(CardStatus.Tie, result.Cards[1].Status);
        Assert.Equal("R$ 11,90/kg", CostFormatter.FormatCostLine(result.Cards[0].Cost!.Primary));
        Assert.Equal("R$ 1,19/100g", CostFormatter.FormatCostLine(result.Cards[0].Cost!.Secondary!));
        Assert.Equal("R$ 12,00/kg", CostFormatter.FormatCostLine(result.Cards[1].Cost!.Primary));
        Assert.Null(result.Cards[1].Cost!.Secondary);
    }

    [Fact]
    public void TieThreshold_ShouldBeStrictlyBelowOnePercent_RN06_RN09()
    {
        var belowOne = ComparisonEngine.Compare(ComparisonType.Unidade,
        [
            Card(10000, "100", "un"),
            Card(10099, "100", "un")
        ]);
        var exactOne = ComparisonEngine.Compare(ComparisonType.Unidade,
        [
            Card(10000, "100", "un"),
            Card(10100, "100", "un")
        ]);

        Assert.Equal(CardStatus.Tie, belowOne.Cards[1].Status);
        Assert.Equal(CardStatus.Worse, exactOne.Cards[1].Status);
        Assert.Equal("+1,0%", CostFormatter.FormatDiffPct(exactOne.Cards[1].DiffPct!.Value));
    }

    [Fact]
    public void IdenticalCosts_ShouldPreserveCardOrderWithFirstWinnerAndSecondTie_RN06()
    {
        var result = ComparisonEngine.Compare(ComparisonType.Peso,
        [
            Card(1000, "1", "kg"),
            Card(500, "500", "g")
        ]);

        Assert.Equal([CardStatus.Winner, CardStatus.Tie], result.Cards.Select(c => c.Status).ToArray());
        Assert.Equal([1, 2], result.Cards.Select(c => c.Position).ToArray());
    }

    [Fact]
    public void LessThanTwoCompleteCards_ShouldReturnNotReadyAndAllPending_RN07()
    {
        var result = ComparisonEngine.Compare(ComparisonType.Peso,
        [
            Card(1000, "1", "kg"),
            Card()
        ]);

        Assert.False(result.Ready);
        Assert.Equal(1, result.CompleteCount);
        Assert.All(result.Cards, c =>
        {
            Assert.Equal(CardStatus.Pending, c.Status);
            Assert.Null(c.Position);
            Assert.Null(c.Cost);
            Assert.Null(c.DiffPct);
        });
    }

    [Fact]
    public void IncompleteCardAmongThree_ShouldStayPendingWithoutPosition_RN07()
    {
        var result = ComparisonEngine.Compare(ComparisonType.Peso,
        [
            Card(1000, "1", "kg"),
            Card(500),
            Card(800, "1", "kg")
        ]);

        Assert.True(result.Ready);
        Assert.Equal(2, result.CompleteCount);
        Assert.Equal(CardStatus.Pending, result.Cards[1].Status);
        Assert.Null(result.Cards[1].Position);
        Assert.Equal([2, null, 1], result.Cards.Select(c => c.Position).ToArray());
    }

    [Fact]
    public void LiquidoUnidadeAndComprimento_ShouldRankCorrectly()
    {
        var liquido = ComparisonEngine.Compare(ComparisonType.Liquido,
        [
            Card(500, "500", "ml"),
            Card(900, "1", "L")
        ]);
        var unidade = ComparisonEngine.Compare(ComparisonType.Unidade,
        [
            Card(1200, "6", "un"),
            Card(1500, "10", "un")
        ]);
        var comprimento = ComparisonEngine.Compare(ComparisonType.Comprimento,
        [
            Card(100, "200", "cm"),
            Card(150, "1", "m")
        ]);

        Assert.Equal([CardStatus.Worse, CardStatus.Winner], liquido.Cards.Select(c => c.Status).ToArray());
        Assert.Equal([CardStatus.Worse, CardStatus.Winner], unidade.Cards.Select(c => c.Status).ToArray());
        Assert.Equal([CardStatus.Winner, CardStatus.Worse], comprimento.Cards.Select(c => c.Status).ToArray());
        Assert.Equal("+200,0%", CostFormatter.FormatDiffPct(comprimento.Cards[1].DiffPct!.Value));
    }

    [Fact]
    public void TwentyCards_ShouldRankAllTwentyWithoutReordering()
    {
        var cards = Enumerable.Range(0, 20)
            .Select(i => Card(100 + i * 10, "1", "kg"))
            .ToArray();

        var result = ComparisonEngine.Compare(ComparisonType.Peso, cards);

        Assert.True(result.Ready);
        Assert.Equal(CardStatus.Winner, result.Cards[0].Status);
        Assert.Equal(20, result.Cards[19].Position);
    }

    [Fact]
    public void CheckTypeCompatibility_ShouldWarnWhenMultipleDistinctTypes_RN08()
    {
        var mismatch = ComparisonEngine.CheckTypeCompatibility([ComparisonType.Peso, ComparisonType.Liquido]);
        var compatible = ComparisonEngine.CheckTypeCompatibility([ComparisonType.Peso, ComparisonType.Peso]);

        Assert.Equal("Compare peso com peso, ou papel higiênico com papel higiênico.", mismatch);
        Assert.Null(compatible);
    }
}
