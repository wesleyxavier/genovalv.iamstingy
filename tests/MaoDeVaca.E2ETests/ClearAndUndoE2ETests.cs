namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de Limpar tudo com confirmação modal e Toast Desfazer (5 s).
/// </summary>
public sealed class ClearAndUndoE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public ClearAndUndoE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
    }

    [Fact]
    public void ClearAllAndUndo_ShouldConfirmModalShowToastAndRestoreCards()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("AddCardButton").Click();
        Assert.Equal("Produto C", _fixture.WaitForAccessibilityId("CardLabel_2").Text);

        _fixture.WaitForAccessibilityId("PrevCardButton").Click();
        _fixture.WaitForAccessibilityId("PrevCardButton").Click();
        _fixture.TypeWithKeypad("833");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("700");

        _fixture.WaitForAccessibilityId("ClearAllButton").Click();
        _fixture.WaitForAccessibilityId("ConfirmClearButton").Click();

        _fixture.WaitUntilAbsent("CardLabel_2");
        Assert.Equal("R$ 0,00", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
        Assert.Equal("Tudo limpo", _fixture.WaitForAccessibilityId("UndoSnackbarLabel").Text);

        _fixture.WaitForAccessibilityId("UndoButton").Click();
        _fixture.WaitUntilAbsent("UndoButton");

        Assert.Equal("Produto C", _fixture.WaitForAccessibilityId("CardLabel_2").Text);
        Assert.Equal("R$ 8,33", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
    }

    [Fact]
    public void ClearAll_WithoutUndo_ShouldAutoDismissToastAfterFiveSeconds()
    {
        _fixture.RestartApp();

        _fixture.TypeWithKeypad("590");

        _fixture.WaitForAccessibilityId("ClearAllButton").Click();
        _fixture.WaitForAccessibilityId("ConfirmClearButton").Click();

        Assert.True(_fixture.WaitForAccessibilityId("UndoButton").Displayed);
        _fixture.WaitUntilAbsent("UndoButton", TimeSpan.FromSeconds(8));
        Assert.Equal("R$ 0,00", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
    }
}
