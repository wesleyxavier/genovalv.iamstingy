namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de Papel higiênico no novo design (visores M/ROLO e ROLOS + Simples/Dupla).
/// </summary>
public sealed class ToiletPaperE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public ToiletPaperE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
    }

    [Fact]
    public void Papel_SimplesVsDupla_ShouldRankByLayerAfterRoulette()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("TypeButton_Papel").Click();
        Assert.True(_fixture.WaitForAccessibilityId("RollsVisorButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("PaperSimplesChip").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("PaperDuplaChip").Displayed);

        // Produto A: R$ 21,90, 30 m/rolo, 12 rolos, folha simples
        _fixture.TypeWithKeypad("2190");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("30");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("12");
        _fixture.WaitForAccessibilityId("PaperSimplesChip").Click();

        // Produto B: R$ 15,90, 60 m/rolo, 4 rolos, folha dupla
        _fixture.WaitForAccessibilityId("NextCardButton").Click();
        _fixture.TypeWithKeypad("1590");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("60");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("4");
        _fixture.WaitForAccessibilityId("PaperDuplaChip").Click();

        _fixture.TapKey("KeyOk");
        _fixture.WaitForAccessibilityId("CelebrateContinueButton", TimeSpan.FromSeconds(10)).Click();

        Assert.Equal("R$ 3,31/100 m de camada", _fixture.WaitForAccessibilityId("CardPrimaryCost_1").Text);
        Assert.Equal("VENCEU", _fixture.WaitForAccessibilityId("CardVerdict_1").Text);

        Assert.Equal("R$ 6,08/100 m de camada", _fixture.WaitForAccessibilityId("CardPrimaryCost_0").Text);
        Assert.Equal("+83,6%", _fixture.WaitForAccessibilityId("CardVerdict_0").Text);
    }
}
