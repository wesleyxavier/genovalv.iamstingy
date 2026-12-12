using OpenQA.Selenium.Appium;

namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC04 (Papel higiênico por Camada ou Metro) executados no Android via Appium.
/// </summary>
public sealed class ToiletPaperE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public ToiletPaperE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
    }

    private AppiumElement FindOrScroll(string accessibilityId)
        => _fixture.IsDisplayed(accessibilityId)
            ? _fixture.WaitForAccessibilityId(accessibilityId)
            : _fixture.ScrollToAccessibilityId(accessibilityId);

    [Fact]
    public void PapelHigienico_CamadaVsMetro_ShouldRankAndToggleLayersSelector()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("TypeButton_Papel").Click();

        Assert.True(_fixture.WaitForAccessibilityId("PaperModeCamadaButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("PaperModeMetroButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("LayersSimplesButton_0").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("LayersDuplaButton_0").Displayed);

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.Click();
        priceA.SendKeys("2190");

        var rollsA = _fixture.WaitForAccessibilityId("RollsEntry_0");
        rollsA.Click();
        rollsA.SendKeys("12");

        var metersA = _fixture.WaitForAccessibilityId("MetersEntry_0");
        metersA.Click();
        metersA.SendKeys("30");

        _fixture.WaitForAccessibilityId("LayersSimplesButton_0").Click();

        var priceB = FindOrScroll("PriceEntry_1");
        priceB.Click();
        priceB.SendKeys("1590");

        var rollsB = FindOrScroll("RollsEntry_1");
        rollsB.Click();
        rollsB.SendKeys("4");

        var metersB = FindOrScroll("MetersEntry_1");
        metersB.Click();
        metersB.SendKeys("60");

        FindOrScroll("LayersDuplaButton_1").Click();

        Assert.Equal("1º", FindOrScroll("CardPosition_1").Text);
        Assert.Equal("R$ 3,31/100 m de camada", FindOrScroll("CardPrimaryCost_1").Text);
        Assert.Equal("R$ 6,63/100 m", FindOrScroll("CardSecondaryCost_1").Text);
        Assert.Equal("COMPENSA MAIS!", FindOrScroll("CardVerdict_1").Text);

        Assert.Equal("2º", FindOrScroll("CardPosition_0").Text);
        Assert.Equal("R$ 6,08/100 m de camada", FindOrScroll("CardPrimaryCost_0").Text);
        Assert.Equal("R$ 6,08/100 m", FindOrScroll("CardSecondaryCost_0").Text);
        Assert.Equal("+83,6% que o vencedor", FindOrScroll("CardVerdict_0").Text);

        _fixture.WaitForAccessibilityId("PaperModeMetroButton").Click();

        _fixture.WaitUntilAbsent("LayersSimplesButton_0");
        _fixture.WaitUntilAbsent("LayersDuplaButton_0");
        _fixture.WaitUntilAbsent("LayersSimplesButton_1");
        _fixture.WaitUntilAbsent("LayersDuplaButton_1");

        Assert.Equal("1º", FindOrScroll("CardPosition_0").Text);
        Assert.Equal("R$ 6,08/100 m", FindOrScroll("CardPrimaryCost_0").Text);
        Assert.Equal("R$ 6,08/100 m de camada", FindOrScroll("CardSecondaryCost_0").Text);
        Assert.Equal("COMPENSA MAIS!", FindOrScroll("CardVerdict_0").Text);

        Assert.Equal("2º", FindOrScroll("CardPosition_1").Text);
        Assert.Equal("R$ 6,63/100 m", FindOrScroll("CardPrimaryCost_1").Text);
        Assert.Equal("R$ 3,31/100 m de camada", FindOrScroll("CardSecondaryCost_1").Text);
        Assert.Equal("+8,9% que o vencedor", FindOrScroll("CardVerdict_1").Text);
    }

    [Fact]
    public void PapelHigienico_EmptyRollsShouldTieWithOneRollAndModeHiddenOutsidePapel()
    {
        _fixture.RestartApp();

        Assert.False(_fixture.IsDisplayed("PaperModeCamadaButton"));
        Assert.False(_fixture.IsDisplayed("PaperModeMetroButton"));

        _fixture.WaitForAccessibilityId("TypeButton_Papel").Click();
        Assert.True(_fixture.WaitForAccessibilityId("PaperModeCamadaButton").Displayed);

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.Click();
        priceA.SendKeys("1000");

        var metersA = _fixture.WaitForAccessibilityId("MetersEntry_0");
        metersA.Click();
        metersA.SendKeys("100");

        var priceB = FindOrScroll("PriceEntry_1");
        priceB.Click();
        priceB.SendKeys("1000");

        var rollsB = FindOrScroll("RollsEntry_1");
        rollsB.Click();
        rollsB.SendKeys("1");

        var metersB = FindOrScroll("MetersEntry_1");
        metersB.Click();
        metersB.SendKeys("100");

        Assert.Equal("COMPENSA MAIS!", FindOrScroll("CardVerdict_0").Text);
        Assert.Equal("EMPATADO", FindOrScroll("CardVerdict_1").Text);

        _fixture.WaitForAccessibilityId("TypeButton_Peso").Click();
        _fixture.WaitUntilAbsent("PaperModeCamadaButton");
        _fixture.WaitUntilAbsent("PaperModeMetroButton");
    }
}
