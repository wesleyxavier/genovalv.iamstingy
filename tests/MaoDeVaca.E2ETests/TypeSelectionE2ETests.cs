namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E do UC02 (Selecionar tipo de comparação) executados no Android via Appium.
/// </summary>
public sealed class TypeSelectionE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public TypeSelectionE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void OpeningApp_ShouldShowAllFiveTypesAndPesoUnits()
    {
        _fixture.RestartApp();

        Assert.True(_fixture.WaitForAccessibilityId("TypeButton_Peso").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("TypeButton_Liquido").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("TypeButton_Unidade").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("TypeButton_Papel").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("TypeButton_Comprimento").Displayed);

        Assert.True(_fixture.WaitForAccessibilityId("PriceEntry_0").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("QtyEntry_0").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_g").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_kg").Displayed);
        Assert.False(_fixture.IsDisplayed("RollsEntry_0"));
        Assert.False(_fixture.IsDisplayed("MetersEntry_0"));
    }

    [Fact]
    public void SwitchingTypes_ShouldPreservePriceClearQtyAndAdaptFieldsAndUnits()
    {
        _fixture.RestartApp();

        var priceEntry = _fixture.WaitForAccessibilityId("PriceEntry_0");
        priceEntry.Click();
        priceEntry.SendKeys("590");

        var qtyEntry = _fixture.WaitForAccessibilityId("QtyEntry_0");
        qtyEntry.Click();
        qtyEntry.SendKeys("2");

        _fixture.WaitForAccessibilityId("UnitChip_0_kg").Click();

        // Troca para Líquido: preserva preço, limpa quantidade e exibe ml / L
        _fixture.WaitForAccessibilityId("TypeButton_Liquido").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_ml").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_L").Displayed);
        _fixture.WaitUntilAbsent("UnitChip_0_g");

        var priceAfterLiquid = _fixture.WaitForAccessibilityId("PriceEntry_0").Text;
        var qtyAfterLiquid = _fixture.WaitForAccessibilityId("QtyEntry_0").Text;
        Assert.Equal("5,90", priceAfterLiquid);
        Assert.NotEqual("2", qtyAfterLiquid);

        // Troca para Unidade: oculta chips de unidade
        _fixture.WaitForAccessibilityId("TypeButton_Unidade").Click();
        _fixture.WaitUntilAbsent("UnitChip_0_ml");
        _fixture.WaitUntilAbsent("UnitChip_0_L");
        Assert.True(_fixture.WaitForAccessibilityId("QtyEntry_0").Displayed);

        // Troca para Comprimento: exibe cm / m
        _fixture.WaitForAccessibilityId("TypeButton_Comprimento").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_cm").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_m").Displayed);

        // Troca para Papel hig.: substitui Quantidade por Rolos e Metros por rolo mantendo preço
        _fixture.WaitForAccessibilityId("TypeButton_Papel").Click();
        _fixture.WaitUntilAbsent("QtyEntry_0");
        Assert.True(_fixture.WaitForAccessibilityId("RollsEntry_0").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("MetersEntry_0").Displayed);
        Assert.Equal("5,90", _fixture.WaitForAccessibilityId("PriceEntry_0").Text);
    }
}
