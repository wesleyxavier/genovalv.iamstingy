using System.Globalization;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class DecimalInputHelperTests
{
    [Theory]
    [InlineData("1,5", "1.5")]
    [InlineData("1.5", "1.5")]
    [InlineData(" 700 ", "700")]
    [InlineData("2,", "2")]
    [InlineData("2.", "2")]
    [InlineData("0", "0")]
    [InlineData("0,0", "0")]
    [InlineData("0,3", "0.3")]
    public void ParseDecimal_WithValidInputs_ShouldReturnExpectedDecimal(string raw, string expected)
    {
        var result = DecimalInputHelper.ParseDecimal(raw);

        Assert.NotNull(result);
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData(",")]
    [InlineData(".")]
    [InlineData(",5")]
    [InlineData(".5")]
    [InlineData("1,5,3")]
    [InlineData("1.5.3")]
    [InlineData("1,5.3")]
    [InlineData("1,2,")]
    [InlineData("-1,5")]
    [InlineData("+1,5")]
    [InlineData("1 5")]
    public void ParseDecimal_WithInvalidInputs_ShouldReturnNull(string? raw)
    {
        var result = DecimalInputHelper.ParseDecimal(raw);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("1.5", "1,5")]
    [InlineData("1,5,3", "1,53")]
    [InlineData("1.5.3", "1,53")]
    [InlineData("a7b0c0", "700")]
    [InlineData("12345678901", "123456789")]
    public void SanitizeDecimalInput_ShouldKeepDigitsAndSingleCommaWithinLimit(string? raw, string expected)
    {
        var result = DecimalInputHelper.SanitizeDecimalInput(raw);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("1a2,5", "125")]
    [InlineData("12345", "1234")]
    public void SanitizeIntegerInput_ShouldKeepOnlyDigitsWithinLimit(string? raw, string expected)
    {
        var result = DecimalInputHelper.SanitizeIntegerInput(raw);

        Assert.Equal(expected, result);
    }
}
