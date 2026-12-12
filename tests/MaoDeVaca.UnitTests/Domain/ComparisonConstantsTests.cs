using MaoDeVaca.Domain;

namespace MaoDeVaca.UnitTests.Domain;

public class ComparisonConstantsTests
{
    [Fact]
    public void Constants_ShouldHaveExpectedValues()
    {
        Assert.Equal(2, ComparisonConstants.MinCards);
        Assert.Equal(20, ComparisonConstants.MaxCards);
        Assert.Equal(1m, ComparisonConstants.TieThresholdPct);
    }
}
