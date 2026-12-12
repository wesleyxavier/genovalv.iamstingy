using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.UnitTests.Domain;

public class ComparisonTypeCatalogTests
{
    [Fact]
    public void All_ShouldExposeFiveTypesInFixedOrder()
    {
        var types = ComparisonTypeCatalog.All.Select(m => m.Type).ToArray();

        Assert.Equal(
            [
                ComparisonType.Peso,
                ComparisonType.Liquido,
                ComparisonType.Unidade,
                ComparisonType.Papel,
                ComparisonType.Comprimento
            ],
            types);
    }

    [Theory]
    [InlineData(ComparisonType.Peso, "Peso", "g", new[] { "g", "kg" })]
    [InlineData(ComparisonType.Liquido, "Líquido", "ml", new[] { "ml", "L" })]
    [InlineData(ComparisonType.Unidade, "Unidade", "un", new[] { "un" })]
    [InlineData(ComparisonType.Papel, "Papel hig.", "m", new string[0])]
    [InlineData(ComparisonType.Comprimento, "Comprimento", "m", new[] { "cm", "m" })]
    public void Get_ShouldReturnExpectedLabelDefaultUnitAndUnitOptions(
        ComparisonType type,
        string expectedLabel,
        string expectedDefaultUnit,
        string[] expectedUnits)
    {
        var metadata = ComparisonTypeCatalog.Get(type);

        Assert.Equal(type, metadata.Type);
        Assert.Equal(expectedLabel, metadata.Label);
        Assert.Equal(expectedDefaultUnit, metadata.DefaultUnit);
        Assert.Equal(expectedUnits, metadata.Units.Select(u => u.Value).ToArray());
        Assert.Equal(expectedUnits, metadata.Units.Select(u => u.Label).ToArray());
    }

    [Fact]
    public void Get_InvalidComparisonType_ShouldThrowArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ComparisonTypeCatalog.Get((ComparisonType)999));
    }
}
