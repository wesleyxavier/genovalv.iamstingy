namespace MaoDeVaca.E2ETests;

/// <summary>
/// Testes E2E de seleção de tipos de comparação na barra inferior.
/// </summary>
public sealed class TypeSelectionE2ETests : IClassFixture<AppiumSessionFixture>
{
    private readonly AppiumSessionFixture _fixture;

    public TypeSelectionE2ETests(AppiumSessionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetApp();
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

        Assert.True(_fixture.WaitForAccessibilityId("PriceVisorButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("QtyVisorButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_g").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_kg").Displayed);
        Assert.False(_fixture.IsDisplayed("RollsVisorButton"));
    }

    [Fact]
    public void SwitchingTypes_ShouldPreservePriceClearQtyAndAdaptFieldsAndUnits()
    {
        _fixture.RestartApp();

        _fixture.TypeWithKeypad("590");
        _fixture.TapKey("KeyOk");
        _fixture.TypeWithKeypad("2");
        _fixture.WaitForAccessibilityId("UnitChip_0_kg").Click();

        // Troca para Líquido: preserva preço, limpa quantidade e exibe ml / L
        _fixture.WaitForAccessibilityId("TypeButton_Liquido").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_ml").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_L").Displayed);
        _fixture.WaitUntilAbsent("UnitChip_0_g");

        Assert.Equal("R$ 5,90", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
        Assert.Equal("0 ml", _fixture.WaitForAccessibilityId("QtyVisorValue").Text);

        // Troca para Unidade: exibe un e dúzia
        _fixture.WaitForAccessibilityId("TypeButton_Unidade").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_un").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_dúzia").Displayed);

        // Troca para Comprimento: exibe cm / m
        _fixture.WaitForAccessibilityId("TypeButton_Comprimento").Click();
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_cm").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("UnitChip_0_m").Displayed);

        // Troca para Papel: exibe visor ROLOS e chips Simples / Dupla
        _fixture.WaitForAccessibilityId("TypeButton_Papel").Click();
        Assert.True(_fixture.WaitForAccessibilityId("RollsVisorButton").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("PaperSimplesChip").Displayed);
        Assert.True(_fixture.WaitForAccessibilityId("PaperDuplaChip").Displayed);
        Assert.Equal("R$ 5,90", _fixture.WaitForAccessibilityId("PriceVisorValue").Text);
    }
}
