using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using Moq;

namespace MaoDeVaca.UnitTests.Application;

public class ComparatorSessionTests
{
    private static Mock<IStateRepository> CreateEmptyRepositoryMock()
    {
        var mock = new Mock<IStateRepository>();
        mock.Setup(r => r.LoadCards()).Returns([]);
        return mock;
    }

    [Fact]
    public void Constructor_ShouldInitializeWithTwoCards()
    {
        var repoMock = CreateEmptyRepositoryMock();

        var session = new ComparatorSession(repoMock.Object);

        Assert.Equal(ComparisonConstants.MinCards, session.Cards.Count);
        Assert.True(session.CanAdd);
        Assert.False(session.CanRemove(0));
        Assert.False(session.CanRemove(1));
        repoMock.Verify(r => r.SaveCards(It.Is<IReadOnlyList<ProductInput>>(c => c.Count == 2)), Times.Once);
    }

    [Fact]
    public void AddCard_WhenBelowMax_ShouldAddCardAndRaiseStateChanged()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        var added = session.AddCard();

        Assert.True(added);
        Assert.Equal(3, session.Cards.Count);
        Assert.False(session.CanRemove(0));
        Assert.False(session.CanRemove(1));
        Assert.True(session.CanRemove(2));
        Assert.Equal(1, stateChangedCount);
    }

    [Fact]
    public void AddCard_AtMaxCards_ShouldReturnFalseAndNotExceedTwenty()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);

        for (var i = 2; i < ComparisonConstants.MaxCards; i++)
        {
            Assert.True(session.AddCard());
        }

        Assert.Equal(ComparisonConstants.MaxCards, session.Cards.Count);
        Assert.False(session.CanAdd);

        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        var addedExtra = session.AddCard();

        Assert.False(addedExtra);
        Assert.Equal(ComparisonConstants.MaxCards, session.Cards.Count);
        Assert.Equal(0, stateChangedCount);
    }

    [Fact]
    public void RemoveCard_ForFirstTwoIndices_ShouldBeIgnoredEvenWithThreeCards()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        session.AddCard();
        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        var firstId = session.Cards[0].Id;
        var secondId = session.Cards[1].Id;

        Assert.False(session.RemoveCard(firstId));
        Assert.False(session.RemoveCard(secondId));
        Assert.Equal(3, session.Cards.Count);
        Assert.Equal(0, stateChangedCount);
    }

    [Fact]
    public void RemoveCard_ForThirdCard_ShouldRemoveAndRaiseStateChanged()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        session.AddCard();
        var thirdId = session.Cards[2].Id;
        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        var removed = session.RemoveCard(thirdId);

        Assert.True(removed);
        Assert.Equal(2, session.Cards.Count);
        Assert.False(session.CanRemove(0));
        Assert.False(session.CanRemove(1));
        Assert.True(session.CanAdd);
        Assert.Equal(1, stateChangedCount);
    }

    [Fact]
    public void RemoveCard_ForIntermediateCard_ShouldPreserveOrderAndReindexRemaining()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        session.AddCard(); // index 2
        session.AddCard(); // index 3
        var thirdId = session.Cards[2].Id;
        var fourthId = session.Cards[3].Id;

        var removed = session.RemoveCard(thirdId);

        Assert.True(removed);
        Assert.Equal(3, session.Cards.Count);
        Assert.Equal(fourthId, session.Cards[2].Id);
        Assert.True(session.CanRemove(2));
    }

    [Fact]
    public void RemoveCard_UnknownId_ShouldReturnFalse()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        session.AddCard();

        Assert.False(session.RemoveCard(9999));
        Assert.Equal(3, session.Cards.Count);
    }

    [Fact]
    public void RemoveCard_FromMaxCards_ShouldReEnableCanAdd()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        for (var i = 2; i < ComparisonConstants.MaxCards; i++)
        {
            session.AddCard();
        }

        Assert.False(session.CanAdd);

        var lastId = session.Cards[^1].Id;
        Assert.True(session.RemoveCard(lastId));
        Assert.Equal(19, session.Cards.Count);
        Assert.True(session.CanAdd);
    }

    [Fact]
    public void Initialize_WhenRepositoryHasSavedCards_ShouldRestoreUpToMaxCards()
    {
        var saved = Enumerable.Range(1, 4)
            .Select(id => new ProductInput { Id = id, Price = 10m * id })
            .ToList();
        var repoMock = new Mock<IStateRepository>();
        repoMock.Setup(r => r.LoadCards()).Returns(saved);

        var session = new ComparatorSession(repoMock.Object);

        Assert.Equal(4, session.Cards.Count);
        Assert.True(session.AddCard());
        Assert.Equal(5, session.Cards.Count);
        Assert.Equal(5, session.Cards[^1].Id);
    }
}
