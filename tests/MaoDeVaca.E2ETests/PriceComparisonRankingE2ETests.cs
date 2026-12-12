namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC03 (Cálculo e ranking instantâneo) executados no Android via Appium.
/// </summary>
public sealed class PriceComparisonRankingE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public PriceComparisonRankingE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
    }

    [Fact]
    public void TypingPriceWithKeyEvents_ShouldFormCentsAndKeepAppOpen()
    {
        const int Digit3 = 10;
        const int Digit8 = 15;

        _fixture.WaitForAccessibilityId("PriceEntry_0").Click();

        // Eventos de tecla reproduzem o teclado numérico na tela; SendKeys não reproduz.
        _fixture.Driver.PressKeyCode(Digit8);
        Assert.Equal("0,08", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
        _fixture.Driver.PressKeyCode(Digit3);
        Assert.Equal("0,83", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
        _fixture.Driver.PressKeyCode(Digit3);
        Assert.Equal("8,33", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
    }

    [Fact]
    public void FillingOnlyOneCard_ShouldKeepDotPositionAndHint()
    {
        _fixture.RestartApp();

        Assert.Equal("•", _fixture.WaitForAccessibilityId("CardPosition_0").Text);
        Assert.Equal("•", _fixture.WaitForAccessibilityId("CardPosition_1").Text);
        Assert.Equal("Preencha os campos", _fixture.WaitForAccessibilityId("CardHint_0").Text);
        Assert.Equal("Preencha os campos", _fixture.WaitForAccessibilityId("CardHint_1").Text);

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.SendKeys("833");

        var qtyA = _fixture.WaitForAccessibilityId("QtyEntry_0");
        qtyA.SendKeys("700");

        Assert.Equal("•", _fixture.WaitForAccessibilityId("CardPosition_0").Text);
        Assert.True(_fixture.WaitForAccessibilityId("CardHint_0").Displayed);
        Assert.False(_fixture.IsDisplayed("CardPrimaryCost_0"));
    }

    [Fact]
    public void Comparing700gVs1kg_AndUpdatingPrice_ShouldUpdateRankingTieAndDiffWithoutReordering()
    {
        _fixture.RestartApp();

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.SendKeys("833");

        var qtyA = _fixture.WaitForAccessibilityId("QtyEntry_0");
        qtyA.SendKeys("700");

        var priceB = _fixture.WaitForAccessibilityId("PriceEntry_1");
        priceB.SendKeys("1200");

        var qtyB = _fixture.WaitForAccessibilityId("QtyEntry_1");
        qtyB.SendKeys("1");

        _fixture.WaitForAccessibilityId("UnitChip_1_kg").Click();

        _fixture.WaitUntilAbsent("CardHint_0");
        _fixture.WaitUntilAbsent("CardHint_1");

        Assert.Equal("1º", _fixture.WaitForAccessibilityId("CardPosition_0").Text);
        Assert.Equal("R$ 11,90/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_0").Text);
        Assert.Equal("R$ 1,19/100g", _fixture.WaitForAccessibilityId("CardSecondaryCost_0").Text);
        Assert.Equal("COMPENSA MAIS!", _fixture.WaitForAccessibilityId("CardVerdict_0").Text);

        Assert.Equal("2º", _fixture.WaitForAccessibilityId("CardPosition_1").Text);
        Assert.Equal("R$ 12,00/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        _fixture.WaitUntilAbsent("CardSecondaryCost_1");
        Assert.Equal("EMPATADO", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);

        priceB.Clear();
        priceB.SendKeys("1500");

        Assert.Equal("Produto A", _fixture.WaitForAccessibilityId("CardLabel_0").Text);
        Assert.Equal("Produto B", _fixture.WaitForAccessibilityId("CardLabel_1").Text);
        Assert.Equal("2º", _fixture.WaitForAccessibilityId("CardPosition_1").Text);
        Assert.Equal("R$ 15,00/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("+26,1% que o vencedor", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);
    }

    [Fact]
    public void Comprimento_ShouldShowPerMeterAndPer100MetersRanking()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("TypeButton_Comprimento").Click();

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.SendKeys("1200");

        var qtyA = _fixture.WaitForAccessibilityId("QtyEntry_0");
        qtyA.SendKeys("50");

        var priceB = _fixture.WaitForAccessibilityId("PriceEntry_1");
        priceB.SendKeys("750");

        var qtyB = _fixture.WaitForAccessibilityId("QtyEntry_1");
        qtyB.SendKeys("25");

        Assert.Equal("1º", _fixture.WaitForAccessibilityId("CardPosition_0").Text);
        Assert.Equal("R$ 0,24/m", _fixture.WaitForAccessibilityId("CardPrimaryCost_0").Text);
        Assert.Equal("R$ 24,00/100 m", _fixture.WaitForAccessibilityId("CardSecondaryCost_0").Text);
        Assert.Equal("COMPENSA MAIS!", _fixture.WaitForAccessibilityId("CardVerdict_0").Text);

        Assert.Equal("2º", _fixture.WaitForAccessibilityId("CardPosition_1").Text);
        Assert.Equal("R$ 0,30/m", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("R$ 30,00/100 m", _fixture.WaitForAccessibilityId("CardSecondaryCost_1").Text);
        Assert.Equal("+25,0% que o vencedor", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);
    }
}
