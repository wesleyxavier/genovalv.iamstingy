using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.UnitTests.Domain;

public class DomainEnumsTests
{
    [Fact]
    public void ComparisonType_ShouldContainAllSupportedModes()
    {
        var values = Enum.GetValues<ComparisonType>();

        Assert.Contains(ComparisonType.Peso, values);
        Assert.Contains(ComparisonType.Liquido, values);
        Assert.Contains(ComparisonType.Unidade, values);
        Assert.Contains(ComparisonType.Papel, values);
        Assert.Contains(ComparisonType.Comprimento, values);
        Assert.Equal(5, values.Length);
    }

    [Fact]
    public void CardStatus_ShouldContainExpectedStates()
    {
        var values = Enum.GetValues<CardStatus>();

        Assert.Contains(CardStatus.Incomplete, values);
        Assert.Contains(CardStatus.Valid, values);
        Assert.Contains(CardStatus.Winner, values);
        Assert.Contains(CardStatus.Tied, values);
        Assert.Contains(CardStatus.Invalid, values);
    }

    [Fact]
    public void PaperMode_And_AppThemeMode_ShouldContainExpectedValues()
    {
        Assert.Contains(PaperMode.Simple, Enum.GetValues<PaperMode>());
        Assert.Contains(PaperMode.Detailed, Enum.GetValues<PaperMode>());

        var themes = Enum.GetValues<AppThemeMode>();
        Assert.Contains(AppThemeMode.System, themes);
        Assert.Contains(AppThemeMode.Light, themes);
        Assert.Contains(AppThemeMode.Dark, themes);
        Assert.Contains(AppThemeMode.Lavanda, themes);
        Assert.Contains(AppThemeMode.LavandaLaranja, themes);
        Assert.Contains(AppThemeMode.Vivo, themes);
        Assert.Contains(AppThemeMode.Terracota, themes);
        Assert.Contains(AppThemeMode.MvpLaranja, themes);
    }
}
