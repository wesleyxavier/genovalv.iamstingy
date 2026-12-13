namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de gerenciamento de cartões no carrossel circular executados no Android via Appium.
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
    public void OpeningApp_ShouldDisplayTwoInitialCardsWithoutRemoveButtonAndAddEnabled()
    {
        _fixture.RestartApp();

        var brandTitle = _fixture.WaitForAccessibilityId("BrandTitle");
        var cardA = _fixture.WaitForAccessibilityId("CardLabel_0");
        var cardB = _fixture.WaitForAccessibilityId("CardLabel_1");
        var addButton = _fixture.WaitForAccessibilityId("AddCardButton");

        Assert.Equal("Mão de Vaca", brandTitle.Text);
        Assert.Equal("Produto A", cardA.Text);
        Assert.Equal("Produto B", cardB.Text);
        Assert.False(_fixture.IsDisplayed("RemoveActiveCardButton"));
        Assert.True(addButton.Displayed);
    }

    [Fact]
    public void AddAndRemoveThirdCard_ShouldShowProdutoCAndReturnToTwoCards()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("AddCardButton").Click();

        var cardC = _fixture.WaitForAccessibilityId("CardLabel_2");
        var removeActive = _fixture.WaitForAccessibilityId("RemoveActiveCardButton");

        Assert.Equal("Produto C", cardC.Text);
        Assert.True(removeActive.Displayed);

        removeActive.Click();
        _fixture.WaitUntilAbsent("CardLabel_2");

        Assert.True(_fixture.WaitForAccessibilityId("CardLabel_0").Displayed);
        Assert.False(_fixture.IsDisplayed("RemoveActiveCardButton"));
        Assert.True(_fixture.WaitForAccessibilityId("AddCardButton").Displayed);
    }

    [Fact]
    public void AddingUpToTwentyCards_ShouldDisplayProdutoTAndHideAddButton()
    {
        _fixture.RestartApp();

        for (var count = 2; count < 20; count++)
        {
            _fixture.WaitForAccessibilityId("AddCardButton").Click();
        }

        _fixture.WaitUntilAbsent("AddCardButton");

        var cardT = _fixture.WaitForAccessibilityId("CardLabel_19");
        Assert.Equal("Produto T", cardT.Text);
        Assert.True(_fixture.IsDisplayed("RemoveActiveCardButton"));
    }
}
