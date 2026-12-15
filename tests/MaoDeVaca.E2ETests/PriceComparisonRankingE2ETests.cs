namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de cálculo, teclado próprio, roleta e ranking.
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
    public void TypingPriceInVisor_ShouldFormCentsInVisor()
    {
        _fixture.RestartApp();

        _fixture.EnterPrice("833");
        Assert.Equal("R$ 8,33", _fixture.WaitForAccessibilityId("PriceInput").Text);
    }

    [Fact]
    public void Comparing700gVs1kg_WithRoulette_ShouldRevealWinnerAndTieAfterCelebrate()
    {
        _fixture.RestartApp();

        // Produto A: R$ 8,33 / 700 g
        _fixture.EnterPrice("833");
        _fixture.EnterQty("700");

        // Próximo produto (B): R$ 12,00 / 1 kg
        _fixture.WaitForAccessibilityId("NextCardButton").Click();
        _fixture.EnterPrice("1200");
        _fixture.EnterQty("1");
        _fixture.WaitForAccessibilityId("UnitChip_1_kg").Click();

        // Antes de Comparar, o badge ainda não é revelado
        Assert.Equal(string.Empty, _fixture.WaitForAccessibilityId("CardVerdict_1").Text);

        // Comparar dispara roleta (1,5 s) e abre comemoração
        _fixture.TapCompare();
        _fixture.WaitForAccessibilityId("CelebrateContinueButton", TimeSpan.FromSeconds(10)).Click();

        Assert.Equal("R$ 11,90/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_0").Text);
        Assert.Equal("Melhor", _fixture.WaitForAccessibilityId("CardVerdict_0").Text);

        Assert.Equal("R$ 12,00/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("Empate", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);

        // Atualiza B para R$ 15,00 e recalcula
        _fixture.WaitForAccessibilityId("NextCardButton").Click();
        _fixture.EnterPrice("1500");
        _fixture.TapCompare();
        _fixture.WaitForAccessibilityId("CelebrateContinueButton", TimeSpan.FromSeconds(10)).Click();

        Assert.Equal("R$ 15,00/kg", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("+26,1%", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);
    }

    [Fact]
    public void Comprimento_ShouldRankPerMeterAfterRoulette()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("TypeButton_Comprimento").Click();

        _fixture.EnterPrice("1200");
        _fixture.EnterQty("50");

        _fixture.WaitForAccessibilityId("NextCardButton").Click();
        _fixture.EnterPrice("750");
        _fixture.EnterQty("25");
        _fixture.TapCompare();

        _fixture.WaitForAccessibilityId("CelebrateContinueButton", TimeSpan.FromSeconds(10)).Click();

        Assert.Equal("R$ 0,24/m", _fixture.WaitForAccessibilityId("CardPrimaryCost_0").Text);
        Assert.Equal("Melhor", _fixture.WaitForAccessibilityId("CardVerdict_0").Text);
        Assert.Equal("R$ 0,30/m", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("+25,0%", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);
    }
}
