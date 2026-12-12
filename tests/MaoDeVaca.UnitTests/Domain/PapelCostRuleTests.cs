using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class PapelCostRuleTests
{
    private static ProductInput PaperCard(
        int priceCents = 0,
        string rolls = "",
        string meters = "",
        int layers = 1) => new()
    {
        Id = 1,
        PriceCents = priceCents,
        Unit = "m",
        Rolls = rolls,
        Meters = meters,
        Layers = layers
    };

    [Fact]
    public void CostRuleRegistry_ForPapel_ShouldReturnPapelCostRule()
    {
        var rule = CostRuleRegistry.Get(ComparisonType.Papel);

        Assert.IsType<PapelCostRule>(rule);
        Assert.Equal(ComparisonType.Papel, rule.Type);
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("   ", 1)]
    [InlineData("1", 1)]
    [InlineData("12", 12)]
    [InlineData("4,5", 4.5)]
    public void RollsOf_ValidOrEmpty_ShouldReturnExpectedDecimal(string rolls, decimal expected)
    {
        var result = PapelCostRule.RollsOf(PaperCard(rolls: rolls));

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-2")]
    [InlineData("abc")]
    public void RollsOf_Invalid_ShouldReturnNull(string rolls)
    {
        var result = PapelCostRule.RollsOf(PaperCard(rolls: rolls));

        Assert.Null(result);
    }

    [Fact]
    public void TotalMeters_EmptyRolls_ShouldDefaultToOneRoll_RN10()
    {
        var total = PapelCostRule.TotalMeters(PaperCard(rolls: "", meters: "30"));

        Assert.Equal(30m, total);
    }

    [Fact]
    public void TotalMeters_WithRollsAndMeters_ShouldMultiply()
    {
        var total = PapelCostRule.TotalMeters(PaperCard(rolls: "12", meters: "30"));

        Assert.Equal(360m, total);
    }

    [Theory]
    [InlineData(1000, "4", "", 1)]
    [InlineData(1000, "4", "0", 1)]
    [InlineData(0, "4", "30", 1)]
    [InlineData(1000, "0", "30", 1)]
    [InlineData(1000, "4", "30", 0)]
    [InlineData(1000, "4", "30", 3)]
    public void IncompleteOrInvalidPapel_ShouldReturnFalseAndNull_RN07(
        int priceCents,
        string rolls,
        string meters,
        int layers)
    {
        var rule = new PapelCostRule();
        var input = PaperCard(priceCents, rolls, meters, layers);

        Assert.False(rule.IsComplete(input));
        Assert.Null(rule.Compute(input));
    }

    [Fact]
    public void Compute_PrdExample_InCamadaMode_ShouldFormatLayerPrimaryAndMeterSecondary_RN10()
    {
        var rule = new PapelCostRule();
        var a = rule.Compute(PaperCard(2190, "12", "30", 1));
        var b = rule.Compute(PaperCard(1590, "4", "60", 2), new RuleOptions(PaperMode.Camada));

        Assert.NotNull(a);
        Assert.Equal("R$ 6,08/100 m de camada", CostFormatter.FormatCostLine(a.Primary));
        Assert.Equal("R$ 6,08/100 m", CostFormatter.FormatCostLine(a.Secondary!));

        Assert.NotNull(b);
        Assert.Equal("R$ 3,31/100 m de camada", CostFormatter.FormatCostLine(b.Primary));
        Assert.Equal("R$ 6,63/100 m", CostFormatter.FormatCostLine(b.Secondary!));
    }

    [Fact]
    public void Compute_PrdExample_InMetroMode_ShouldSwapPrimaryAndSecondary()
    {
        var rule = new PapelCostRule();
        var metroOptions = new RuleOptions(PaperMode.Metro);

        var a = rule.Compute(PaperCard(2190, "12", "30", 1), metroOptions);
        var b = rule.Compute(PaperCard(1590, "4", "60", 2), metroOptions);

        Assert.NotNull(a);
        Assert.Equal("R$ 6,08/100 m", CostFormatter.FormatCostLine(a.Primary));
        Assert.Equal("R$ 6,08/100 m de camada", CostFormatter.FormatCostLine(a.Secondary!));

        Assert.NotNull(b);
        Assert.Equal("R$ 6,63/100 m", CostFormatter.FormatCostLine(b.Primary));
        Assert.Equal("R$ 3,31/100 m de camada", CostFormatter.FormatCostLine(b.Secondary!));
    }

    [Fact]
    public void Compute_ExactDecimalArithmetic_ShouldPreservePrecision_RN09()
    {
        var rule = new PapelCostRule();
        var cost = rule.Compute(PaperCard(30, "1", "30", 1), new RuleOptions(PaperMode.Metro));

        Assert.NotNull(cost);
        Assert.Equal(1m, cost.Primary.Value);
    }
}
