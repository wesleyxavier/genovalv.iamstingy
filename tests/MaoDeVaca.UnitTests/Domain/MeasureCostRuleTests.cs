using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class MeasureCostRuleTests
{
    private static ProductInput Card(int priceCents = 0, string qty = "", string unit = "g") => new()
    {
        Id = 1,
        PriceCents = priceCents,
        Qty = qty,
        Unit = unit
    };

    [Fact]
    public void Peso_GAndKg_ShouldNormalizeToPerKg_RN01()
    {
        var rule = CostRuleRegistry.Get(ComparisonType.Peso);

        var c1 = rule.Compute(Card(833, "700", "g"));
        var c2 = rule.Compute(Card(1190, "1", "kg"));
        var c3 = rule.Compute(Card(1785, "1,5", "kg"));

        Assert.NotNull(c1);
        Assert.Equal("R$ 11,90/kg", CostFormatter.FormatCostLine(c1.Primary));
        Assert.NotNull(c2);
        Assert.Equal("R$ 11,90/kg", CostFormatter.FormatCostLine(c2.Primary));
        Assert.NotNull(c3);
        Assert.Equal("R$ 11,90/kg", CostFormatter.FormatCostLine(c3.Primary));
    }

    [Fact]
    public void Liquido_MlAndL_ShouldNormalizeToPerL_RN01()
    {
        var rule = CostRuleRegistry.Get(ComparisonType.Liquido);

        var c1 = rule.Compute(Card(500, "500", "ml"));
        var c2 = rule.Compute(Card(1000, "2", "L"));

        Assert.NotNull(c1);
        Assert.Equal("R$ 10,00/L", CostFormatter.FormatCostLine(c1.Primary));
        Assert.NotNull(c2);
        Assert.Equal("R$ 5,00/L", CostFormatter.FormatCostLine(c2.Primary));
    }

    [Fact]
    public void Unidade_ShouldNormalizeToPerUnWithoutSecondary_RN01_RN02()
    {
        var rule = CostRuleRegistry.Get(ComparisonType.Unidade);

        var cost = rule.Compute(Card(1200, "6", "un"));

        Assert.NotNull(cost);
        Assert.Equal("R$ 2,00/un", CostFormatter.FormatCostLine(cost.Primary));
        Assert.Null(cost.Secondary);
    }

    [Fact]
    public void PesoAndLiquido_BelowOneBaseUnit_ShouldShowSecondarySubUnit_RN02()
    {
        var peso = CostRuleRegistry.Get(ComparisonType.Peso);
        var liquido = CostRuleRegistry.Get(ComparisonType.Liquido);

        var g700 = peso.Compute(Card(833, "700", "g"));
        var kgHalf = peso.Compute(Card(500, "0,5", "kg"));
        var kgOne = peso.Compute(Card(1000, "1000", "g"));
        var kgOneHalf = peso.Compute(Card(1000, "1,5", "kg"));
        var ml500 = liquido.Compute(Card(500, "500", "ml"));
        var lOne = liquido.Compute(Card(500, "1", "L"));

        Assert.Equal("R$ 1,19/100g", CostFormatter.FormatCostLine(g700!.Secondary!));
        Assert.Equal("R$ 1,00/100g", CostFormatter.FormatCostLine(kgHalf!.Secondary!));
        Assert.Null(kgOne!.Secondary);
        Assert.Null(kgOneHalf!.Secondary);
        Assert.Equal("R$ 1,00/100ml", CostFormatter.FormatCostLine(ml500!.Secondary!));
        Assert.Null(lOne!.Secondary);
    }

    [Fact]
    public void Comprimento_ShouldNormalizeToPerMAndAlwaysShowPer100M()
    {
        var rule = CostRuleRegistry.Get(ComparisonType.Comprimento);

        var cm100 = rule.Compute(Card(119, "100", "cm"));
        var m1 = rule.Compute(Card(119, "1", "m"));
        var cm25 = rule.Compute(Card(50, "25", "cm"));
        var m50 = rule.Compute(Card(1200, "50", "m"));
        var m15 = rule.Compute(Card(119, "1,5", "m"));

        Assert.Equal("R$ 1,19/m", CostFormatter.FormatCostLine(cm100!.Primary));
        Assert.Equal("R$ 1,19/m", CostFormatter.FormatCostLine(m1!.Primary));
        Assert.Equal("R$ 2,00/m", CostFormatter.FormatCostLine(cm25!.Primary));
        Assert.Equal("R$ 0,24/m", CostFormatter.FormatCostLine(m50!.Primary));
        Assert.Equal("R$ 24,00/100 m", CostFormatter.FormatCostLine(m50.Secondary!));
        Assert.Equal("R$ 79,33/100 m", CostFormatter.FormatCostLine(m15!.Secondary!));
    }

    [Theory]
    [InlineData(ComparisonType.Peso, 0, "1", "kg")]
    [InlineData(ComparisonType.Peso, 100, "", "g")]
    [InlineData(ComparisonType.Peso, 100, "0", "g")]
    [InlineData(ComparisonType.Peso, 100, "0,0", "g")]
    [InlineData(ComparisonType.Peso, 100, "1", "ml")]
    [InlineData(ComparisonType.Unidade, 100, "0", "un")]
    [InlineData(ComparisonType.Comprimento, 0, "5", "m")]
    [InlineData(ComparisonType.Comprimento, 100, "0", "m")]
    [InlineData(ComparisonType.Comprimento, 100, "", "m")]
    public void IncompleteOrInvalidUnit_ShouldReturnNull_RN07(
        ComparisonType type,
        int priceCents,
        string qty,
        string unit)
    {
        var rule = CostRuleRegistry.Get(type);

        Assert.False(rule.IsComplete(Card(priceCents, qty, unit)));
        Assert.Null(rule.Compute(Card(priceCents, qty, unit)));
    }

    [Fact]
    public void ExactDecimalArithmetic_ShouldAvoidFloatingPointError_RN09()
    {
        var unidade = CostRuleRegistry.Get(ComparisonType.Unidade);
        var peso = CostRuleRegistry.Get(ComparisonType.Peso);
        var comprimento = CostRuleRegistry.Get(ComparisonType.Comprimento);

        Assert.Equal(0.1m, unidade.Compute(Card(30, "3", "un"))!.Primary.Value);
        Assert.Equal(0.1m, peso.Compute(Card(3, "0,3", "kg"))!.Primary.Value);
        Assert.Equal(0.1m, comprimento.Compute(Card(3, "0,3", "m"))!.Primary.Value);
    }

    [Fact]
    public void PapelRulePlaceholder_ShouldReturnNullUntilUc04()
    {
        var papel = CostRuleRegistry.Get(ComparisonType.Papel);
        var input = new ProductInput { Id = 1, PriceCents = 2190, Rolls = "12", Meters = "30", Layers = 1 };

        Assert.False(papel.IsComplete(input));
        Assert.Null(papel.Compute(input, new RuleOptions(PaperMode.Camada)));
    }
}
