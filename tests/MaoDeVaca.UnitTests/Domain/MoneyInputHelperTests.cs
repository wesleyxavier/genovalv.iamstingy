using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class MoneyInputHelperTests
{
    [Theory]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("abc", 0)]
    [InlineData("5", 5)]
    [InlineData("590", 590)]
    [InlineData("R$ 15,90", 1590)]
    [InlineData("001590", 1590)]
    [InlineData("12345678901", 123456789)]
    public void PriceCentsFromInput_ShouldExtractUpToNineDigitsAsCents(string? raw, int expectedCents)
    {
        var result = MoneyInputHelper.PriceCentsFromInput(raw);

        Assert.Equal(expectedCents, result);
    }

    [Theory]
    [InlineData(-10, "")]
    [InlineData(0, "")]
    [InlineData(5, "0,05")]
    [InlineData(50, "0,50")]
    [InlineData(590, "5,90")]
    [InlineData(1590, "15,90")]
    [InlineData(100000, "1000,00")]
    public void FormatCentsField_ShouldFormatBrazilianDecimalOrEmptyWhenZero(int cents, string expected)
    {
        var result = MoneyInputHelper.FormatCentsField(cents);

        Assert.Equal(expected, result);
    }
}
