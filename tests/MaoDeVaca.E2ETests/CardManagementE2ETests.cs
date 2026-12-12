using OpenQA.Selenium.Appium;

namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC01 (Gerenciar cartões) executados no Android via Appium.
/// </summary>
public sealed class CardManagementE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public CardManagementE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
    }

    [Fact]
    public void OpeningApp_ShouldDisplayTwoInitialCardsWithoutRemoveButtonsAndAddEnabled()
    {
        _fixture.RestartApp();

        var brandTitle = _fixture.WaitForAccessibilityId("BrandTitle");
        var cardA = _fixture.WaitForAccessibilityId("CardLabel_0");
        var cardB = _fixture.WaitForAccessibilityId("CardLabel_1");
        var addButton = _fixture.WaitForAccessibilityId("AddProductButton");

        Assert.Equal("Mão de Vaca", brandTitle.Text);
        Assert.Equal("Produto A", cardA.Text);
        Assert.Equal("Produto B", cardB.Text);
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_0"));
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_1"));
        Assert.True(addButton.Enabled);
    }

    [Fact]
    public void AddAndRemoveThirdCard_ShouldShowProdutoCAndReturnToTwoCards()
    {
        _fixture.RestartApp();

        var addButton = _fixture.WaitForAccessibilityId("AddProductButton");
        addButton.Click();

        var cardC = _fixture.WaitForAccessibilityId("CardLabel_2");
        var removeC = _fixture.WaitForAccessibilityId("RemoveCardButton_2");

        Assert.Equal("Produto C", cardC.Text);
        Assert.True(removeC.Displayed);
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_0"));
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_1"));

        removeC.Click();
        _fixture.WaitUntilAbsent("CardLabel_2");

        Assert.True(_fixture.WaitForAccessibilityId("CardLabel_0").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("CardLabel_1").Displayed);
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_0"));
        Assert.False(_fixture.IsDisplayed("RemoveCardButton_1"));
        Assert.True(_fixture.WaitForAccessibilityId("AddProductButton").Displayed);
    }

    [Fact]
    public void AddingUpToTwentyCards_ShouldDisplayProdutoTAndHideAddButton()
    {
        _fixture.RestartApp();

        for (var count = 2; count < 20; count++)
        {
            _fixture.WaitForAccessibilityId("AddProductButton").Click();
        }

        _fixture.WaitUntilAbsent("AddProductButton");

        var cardT = _fixture.ScrollToAccessibilityId("CardLabel_19");
        Assert.Equal("Produto T", cardT.Text);
        Assert.True(_fixture.IsDisplayed("RemoveCardButton_19"));
    }
}
