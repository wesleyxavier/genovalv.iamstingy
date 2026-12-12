using System.Globalization;
using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class CostFormatterTests
{
    [Theory]
    [InlineData("1.005", 2, "1,01")]
    [InlineData("2.675", 2, "2,68")]
    [InlineData("6.08333333", 2, "6,08")]
    [InlineData("1234.5", 2, "1.234,50")]
    [InlineData("5.94", 1, "5,9")]
    [InlineData("5.95", 1, "6,0")]
    public void FormatNumber_ShouldRoundAwayFromZeroAndUsePtBrSeparators(string rawValue, int places, string expected)
    {
        var value = decimal.Parse(rawValue, CultureInfo.InvariantCulture);
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var result = CostFormatter.FormatNumber(value, places);
            Assert.Equal(expected, result);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Theory]
    [InlineData("15.9", "R$ 15,90")]
    [InlineData("1234.5", "R$ 1.234,50")]
    [InlineData("0.24", "R$ 0,24")]
    public void FormatBrl_ShouldFormatWithCurrencyPrefix(string rawValue, string expected)
    {
        var value = decimal.Parse(rawValue, CultureInfo.InvariantCulture);
        Assert.Equal(expected, CostFormatter.FormatBrl(value));
    }

    [Fact]
    public void FormatCostLine_ShouldAppendSuffix()
    {
        var line = new CostLine(11.9m, "/kg");

        Assert.Equal("R$ 11,90/kg", CostFormatter.FormatCostLine(line));
    }

    [Theory]
    [InlineData("5.94", "+5,9%")]
    [InlineData("1.0", "+1,0%")]
    [InlineData("26.0504", "+26,1%")]
    [InlineData("200", "+200,0%")]
    public void FormatDiffPct_ShouldFormatOneDecimalPlaceWithPlusAndPercent(string rawPct, string expected)
    {
        var pct = decimal.Parse(rawPct, CultureInfo.InvariantCulture);
        Assert.Equal(expected, CostFormatter.FormatDiffPct(pct));
    }
}
