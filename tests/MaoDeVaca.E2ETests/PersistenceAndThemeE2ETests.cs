using OpenQA.Selenium.Appium;

namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC06 (Persistência offline em SQLite e tema claro/escuro) executados no Android via Appium.
/// </summary>
public sealed class PersistenceAndThemeE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public PersistenceAndThemeE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
    }

    private AppiumElement FindOrScroll(string accessibilityId)
        => _fixture.IsDisplayed(accessibilityId)
            ? _fixture.WaitForAccessibilityId(accessibilityId)
            : _fixture.ScrollToAccessibilityId(accessibilityId);

    [Fact]
    public void ComparisonAndDarkTheme_ShouldPersistAcrossAppRestart()
    {
        _fixture.RestartApp();

        // Garante estado inicial limpo e tema claro ativo ("Escuro" indica que o tema atual é claro).
        var initialThemeButton = _fixture.WaitForAccessibilityId("ThemeToggleButton");
        if (initialThemeButton.Text == "Claro")
        {
            initialThemeButton.Click();
            Assert.Equal("Escuro", _fixture.WaitForAccessibilityId("ThemeToggleButton").Text);
        }

        _fixture.WaitForAccessibilityId("TypeButton_Liquido").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_ml").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_L").Displayed);

        var priceA = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceA.Click();
        priceA.SendKeys("590");

        var qtyA = _fixture.WaitForAccessibilityId("QtyEntry_0");
        qtyA.Click();
        qtyA.SendKeys("2");
        _fixture.WaitForAccessibilityId("UnitChip_0_L").Click();

        var priceB = FindOrScroll("PriceEntry_1");
        priceB.Click();
        priceB.SendKeys("400");

        var qtyB = FindOrScroll("QtyEntry_1");
        qtyB.Click();
        qtyB.SendKeys("1000");

        Assert.Equal("1º", FindOrScroll("CardPosition_0").Text);

        // Alterna para tema escuro ("Claro" indica que o tema escuro está ativo).
        _fixture.WaitForAccessibilityId("ThemeToggleButton").Click();
        Assert.Equal("Claro", _fixture.WaitForAccessibilityId("ThemeToggleButton").Text);

        // Reinicia o app para validar persistência em SQLite.
        _fixture.RestartApp();

        Assert.Equal("Claro", _fixture.WaitForAccessibilityId("ThemeToggleButton").Text);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_L").Displayed);
        Assert.Equal("5,90", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
        Assert.Equal("2", _fixture.WaitForAccessibilityId("QtyEntry_0").Text);
        Assert.Equal("1º", FindOrScroll("CardPosition_0").Text);

        // Alterna de volta para tema claro e valida persistência após novo reinício.
        _fixture.WaitForAccessibilityId("ThemeToggleButton").Click();
        Assert.Equal("Escuro", _fixture.WaitForAccessibilityId("ThemeToggleButton").Text);

        _fixture.RestartApp();
        Assert.Equal("Escuro", _fixture.WaitForAccessibilityId("ThemeToggleButton").Text);

        // Restaura estado padrão para não afetar outros testes da suíte.
        _fixture.WaitForAccessibilityId("ClearAllButton").Click();
        _fixture.WaitForAccessibilityId("TypeButton_Peso").Click();
    }
}
