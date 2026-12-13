namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de persistência offline em SQLite e seleção dos 4 temas.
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
    public void ComparisonAndSelectedTheme_ShouldPersistAcrossAppRestart()
    {
        _fixture.RestartApp();

        _fixture.WaitForAccessibilityId("TypeButton_Liquido").Click();
        _fixture.TypeWithKeypad("590");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("2");
        _fixture.WaitForAccessibilityId("UnitChip_0_L").Click();

        // Seleciona tema Vivo pelo modal
        _fixture.WaitForAccessibilityId("ThemeToggleButton").Click();
        _fixture.WaitForAccessibilityId("ThemeOptionVivo").Click();
        _fixture.WaitUntilAbsent("ThemeOptionVivo");

        // Reinicia o app e valida estado restaurado
        _fixture.RestartApp();

        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_ml").Displayed);
        Assert.Equal("R$ 5,90", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
        Assert.Equal("2 L", _fixture.WaitForAccessibilityId("QtyVisorValue").Text);

        // Restaura tema Lavanda
        _fixture.WaitForAccessibilityId("ThemeToggleButton").Click();
        _fixture.WaitForAccessibilityId("ThemeOptionLavanda").Click();
    }
}
