using OpenQA.Selenium.Appium;

namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC05 (Limpar tudo e desfazer) executados no Android via Appium.
/// </summary>
public sealed class ClearAndUndoE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public ClearAndUndoE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
    }

    private AppiumElement FindOrScroll(string accessibilityId)
        => _fixture.IsDisplayed(accessibilityId)
            ? _fixture.WaitForAccessibilityId(accessibilityId)
            : _fixture.ScrollToAccessibilityId(accessibilityId);

    [Fact]
    public void ClearAllAndUndo_ShouldResetToTwoEmptyCardsShowSnackbarAndRestoreThreeCards()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("AddProductButton").Click();
        Assert.Equal("Produto C", FindOrScroll("CardLabel_2").Text);

        var priceA = FindOrScroll("PriceEntry_0");
        priceA.Click();
        priceA.SendKeys("833");

        var qtyA = FindOrScroll("QtyEntry_0");
        qtyA.Click();
        qtyA.SendKeys("700");

        var priceB = FindOrScroll("PriceEntry_1");
        priceB.Click();
        priceB.SendKeys("1500");

        var qtyB = FindOrScroll("QtyEntry_1");
        qtyB.Click();
        qtyB.SendKeys("1");
        FindOrScroll("UnitChip_1_kg").Click();

        var priceC = FindOrScroll("PriceEntry_2");
        priceC.Click();
        priceC.SendKeys("950");

        var qtyC = FindOrScroll("QtyEntry_2");
        qtyC.Click();
        qtyC.SendKeys("500");

        _fixture.WaitForAccessibilityId("ClearAllButton").Click();

        _fixture.WaitUntilAbsent("CardLabel_2");
        Assert.Equal("Produto A", _fixture.WaitForAccessibilityId("CardLabel_0").Text);
        Assert.Equal("Produto B", _fixture.WaitForAccessibilityId("CardLabel_1").Text);
        Assert.NotEqual("8,33", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
        Assert.True(_fixture.WaitForAccessibilityId("CardHint_0").Displayed);

        Assert.True(_fixture.WaitForAccessibilityId("UndoSnackbar").Displayed);
        Assert.Equal("Cartões limpos", _fixture.WaitForAccessibilityId("UndoSnackbarLabel").Text);
        var undoButton = _fixture.WaitForAccessibilityId("UndoClearButton");
        Assert.True(undoButton.Displayed);

        undoButton.Click();

        _fixture.WaitUntilAbsent("UndoSnackbar");
        Assert.Equal("Produto C", FindOrScroll("CardLabel_2").Text);
        Assert.Equal("8,33", FindOrScroll("PriceEntry_0").Text);
        Assert.Equal("1º", FindOrScroll("CardPosition_0").Text);
    }

    [Fact]
    public void ClearAll_WithoutUndo_ShouldAutoDismissSnackbarAfterFiveSeconds()
    {
        _fixture.RestartApp();

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.Click();
        priceA.SendKeys("590");

        _fixture.WaitForAccessibilityId("ClearAllButton").Click();

        Assert.True(_fixture.WaitForAccessibilityId("UndoSnackbar").Displayed);
        _fixture.WaitUntilAbsent("UndoSnackbar", TimeSpan.FromSeconds(8));
        Assert.NotEqual("5,90", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
    }
}
