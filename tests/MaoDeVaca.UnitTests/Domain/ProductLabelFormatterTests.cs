using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.UnitTests.Domain;

public class ProductLabelFormatterTests
{
    [Theory]
    [InlineData(0, "Produto A")]
    [InlineData(1, "Produto B")]
    [InlineData(2, "Produto C")]
    [InlineData(19, "Produto T")]
    public void Format_ValidRange_ShouldReturnLetterLabel(int index, string expected)
    {
        var label = ProductLabelFormatter.Format(index);

        Assert.Equal(expected, label);
    }

    [Theory]
    [InlineData(20, "Produto 21")]
    [InlineData(25, "Produto 26")]
    public void Format_AboveMaxCards_ShouldReturnNumericFallback(int index, string expected)
    {
        var label = ProductLabelFormatter.Format(index);

        Assert.Equal(expected, label);
    }

    [Fact]
    public void Format_NegativeIndex_ShouldThrowArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ProductLabelFormatter.Format(-1));
    }
}
