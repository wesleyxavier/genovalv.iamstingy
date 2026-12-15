using MaoDeVaca.Domain.Helpers;

namespace MaoDeVaca.UnitTests.Domain;

public class ComparisonHelpersTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(19, true)]
    [InlineData(20, false)]
    [InlineData(21, false)]
    [InlineData(-1, false)]
    public void CanAddCard_ShouldRespectMaxCards(int currentCount, bool expected)
    {
        Assert.Equal(expected, ComparisonHelpers.CanAddCard(currentCount));
    }

    [Theory]
    [InlineData(2, 0, false)]
    [InlineData(2, 1, false)]
    [InlineData(2, 2, false)]
    [InlineData(3, 0, true)]
    [InlineData(3, 1, true)]
    [InlineData(3, 2, true)]
    [InlineData(3, 3, false)]
    [InlineData(3, -1, false)]
    [InlineData(20, 0, true)]
    [InlineData(20, 1, true)]
    [InlineData(20, 2, true)]
    [InlineData(20, 19, true)]
    [InlineData(20, 20, false)]
    public void CanRemoveCard_ShouldAllowAnyValidIndexWhenCountExceedsMinCards(int currentCount, int index, bool expected)
    {
        Assert.Equal(expected, ComparisonHelpers.CanRemoveCard(currentCount, index));
    }
}
