namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de persistência offline em SQLite com tema único MVP laranja.
/// </summary>
public sealed class PersistenceAndThemeE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public PersistenceAndThemeE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
    }

    [Fact]
    public void ComparisonAndCards_ShouldPersistAcrossAppRestart()
    {
        _fixture.RestartApp();

        Assert.False(_fixture.IsDisplayed("ThemeToggleButton"));

        _fixture.WaitForAccessibilityId("TypeButton_Liquido").Click();
        _fixture.EnterPrice("590");
        _fixture.EnterQty("2");
        _fixture.WaitForAccessibilityId("UnitChip_0_L").Click();

        // Reinicia o app e valida estado restaurado
        _fixture.RestartApp();

        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_ml").Displayed);
        Assert.Equal("R$ 5,90", _fixture.WaitForAccessibilityId("PriceInput").Text);
        Assert.Equal("2", _fixture.WaitForAccessibilityId("QtyInput").Text);
    }
}
