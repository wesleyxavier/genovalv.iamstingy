using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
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
            .Select(id => new ProductInput { Id = id, PriceCents = 1000 * id })
            .ToList();
        var repoMock = new Mock<IStateRepository>();
        repoMock.Setup(r => r.LoadCards()).Returns(saved);

        var session = new ComparatorSession(repoMock.Object);

        Assert.Equal(4, session.Cards.Count);
        Assert.True(session.AddCard());
        Assert.Equal(5, session.Cards.Count);
        Assert.Equal(5, session.Cards[^1].Id);
    }

    [Fact]
    public void Constructor_ShouldStartWithPesoAndDefaultUnitG()
    {
        var repoMock = CreateEmptyRepositoryMock();

        var session = new ComparatorSession(repoMock.Object);

        Assert.Equal(ComparisonType.Peso, session.CurrentType);
        Assert.All(session.Cards, card =>
        {
            Assert.Equal("g", card.Unit);
            Assert.Equal(1, card.Layers);
            Assert.Equal(0, card.PriceCents);
            Assert.Equal(string.Empty, card.Qty);
            Assert.Equal(string.Empty, card.Rolls);
            Assert.Equal(string.Empty, card.Meters);
        });
    }

    [Fact]
    public void UpdateCard_ShouldUpdateSpecifiedFieldsAndRaiseStateChanged()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        var cardId = session.Cards[0].Id;
        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        session.UpdateCard(cardId, priceCents: 590, qty: "2", unit: "kg");

        var updated = session.Cards[0];
        Assert.Equal(590, updated.PriceCents);
        Assert.Equal("2", updated.Qty);
        Assert.Equal("kg", updated.Unit);
        Assert.Equal(1, stateChangedCount);
        repoMock.Verify(r => r.SaveCards(It.Is<IReadOnlyList<ProductInput>>(c => c[0].PriceCents == 590)), Times.Once);
    }

    [Fact]
    public void UpdateCard_UnknownId_ShouldBeIgnoredWithoutStateChanged()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        session.UpdateCard(9999, priceCents: 100);

        Assert.Equal(0, stateChangedCount);
    }

    [Fact]
    public void SetType_ToDifferentType_ShouldPreservePriceAndResetMeasurementsAndUnit()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        var cardAId = session.Cards[0].Id;
        var cardBId = session.Cards[1].Id;
        session.UpdateCard(cardAId, priceCents: 590, qty: "2", unit: "kg", rolls: "12", meters: "30", layers: 2);
        session.UpdateCard(cardBId, priceCents: 1250, qty: "500", unit: "g");

        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        session.SetType(ComparisonType.Liquido);

        Assert.Equal(ComparisonType.Liquido, session.CurrentType);
        Assert.Equal(1, stateChangedCount);
        Assert.Equal(590, session.Cards[0].PriceCents);
        Assert.Equal(string.Empty, session.Cards[0].Qty);
        Assert.Equal(string.Empty, session.Cards[0].Rolls);
        Assert.Equal(string.Empty, session.Cards[0].Meters);
        Assert.Equal("ml", session.Cards[0].Unit);
        Assert.Equal(1, session.Cards[0].Layers);

        Assert.Equal(1250, session.Cards[1].PriceCents);
        Assert.Equal(string.Empty, session.Cards[1].Qty);
        Assert.Equal("ml", session.Cards[1].Unit);
        repoMock.Verify(r => r.SaveComparisonType(ComparisonType.Liquido), Times.Once);
    }

    [Fact]
    public void SetType_ToSameType_ShouldBeNoOpAndPreserveAllFields()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        var cardId = session.Cards[0].Id;
        session.UpdateCard(cardId, priceCents: 590, qty: "2", unit: "kg");

        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        session.SetType(ComparisonType.Peso);

        Assert.Equal(ComparisonType.Peso, session.CurrentType);
        Assert.Equal(0, stateChangedCount);
        Assert.Equal(590, session.Cards[0].PriceCents);
        Assert.Equal("2", session.Cards[0].Qty);
        Assert.Equal("kg", session.Cards[0].Unit);
        repoMock.Verify(r => r.SaveComparisonType(It.IsAny<ComparisonType>()), Times.Never);
    }

    [Fact]
    public void AddCard_AfterSetType_ShouldInitializeNewCardWithCurrentTypeDefaultUnit()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);
        session.SetType(ComparisonType.Comprimento);

        Assert.True(session.AddCard());

        Assert.Equal("m", session.Cards[2].Unit);
        Assert.Equal(1, session.Cards[2].Layers);
    }

    [Fact]
    public void Result_WhenInitializedWithCompleteSavedCards_ShouldCalculateImmediately()
    {
        var saved = new List<ProductInput>
        {
            new() { Id = 1, PriceCents = 833, Qty = "700", Unit = "g" },
            new() { Id = 2, PriceCents = 1200, Qty = "1", Unit = "kg" }
        };
        var repoMock = new Mock<IStateRepository>();
        repoMock.Setup(r => r.LoadComparisonType()).Returns(ComparisonType.Peso);
        repoMock.Setup(r => r.LoadCards()).Returns(saved);

        var session = new ComparatorSession(repoMock.Object);

        Assert.True(session.Result.Ready);
        Assert.Equal(2, session.Result.CompleteCount);
        Assert.Equal(CardStatus.Winner, session.Result.Cards[0].Status);
        Assert.Equal(CardStatus.Tie, session.Result.Cards[1].Status);
    }

    [Fact]
    public void Result_ShouldRecalculateOnUpdateAddRemoveAndSetType()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);

        Assert.False(session.Result.Ready);
        Assert.Equal(2, session.Result.Cards.Count);

        session.UpdateCard(session.Cards[0].Id, priceCents: 833, qty: "700", unit: "g");
        Assert.False(session.Result.Ready);
        Assert.Equal(1, session.Result.CompleteCount);

        session.UpdateCard(session.Cards[1].Id, priceCents: 1500, qty: "1", unit: "kg");
        Assert.True(session.Result.Ready);
        Assert.Equal(CardStatus.Winner, session.Result.Cards[0].Status);
        Assert.Equal(CardStatus.Worse, session.Result.Cards[1].Status);

        session.AddCard();
        Assert.Equal(3, session.Result.Cards.Count);
        Assert.Equal(CardStatus.Pending, session.Result.Cards[2].Status);

        session.UpdateCard(session.Cards[2].Id, priceCents: 1000, qty: "1", unit: "kg");
        Assert.Equal(1, session.Result.Cards[2].Position);
        Assert.Equal(2, session.Result.Cards[0].Position);
        Assert.Equal(3, session.Result.Cards[1].Position);

        session.RemoveCard(session.Cards[2].Id);
        Assert.Equal(2, session.Result.Cards.Count);
        Assert.Equal(1, session.Result.Cards[0].Position);

        session.SetType(ComparisonType.Liquido);
        Assert.False(session.Result.Ready);
        Assert.Equal(0, session.Result.CompleteCount);
        Assert.All(session.Result.Cards, c => Assert.Equal(CardStatus.Pending, c.Status));
    }

    [Fact]
    public void PaperMode_ShouldDefaultToCamadaAndRecalculateOnSetPaperMode()
    {
        var repoMock = CreateEmptyRepositoryMock();
        var session = new ComparatorSession(repoMock.Object);

        Assert.Equal(PaperMode.Camada, session.PaperMode);

        session.SetType(ComparisonType.Papel);
        session.UpdateCard(session.Cards[0].Id, priceCents: 2190, rolls: "12", meters: "30", layers: 1);
        session.UpdateCard(session.Cards[1].Id, priceCents: 1590, rolls: "4", meters: "60", layers: 2);

        Assert.Equal(CardStatus.Worse, session.Result.Cards[0].Status);
        Assert.Equal(CardStatus.Winner, session.Result.Cards[1].Status);

        var stateChangedCount = 0;
        session.StateChanged += (_, _) => stateChangedCount++;

        session.SetPaperMode(PaperMode.Camada);
        Assert.Equal(0, stateChangedCount);

        session.SetPaperMode(PaperMode.Metro);
        Assert.Equal(PaperMode.Metro, session.PaperMode);
        Assert.Equal(1, stateChangedCount);
        Assert.Equal(CardStatus.Winner, session.Result.Cards[0].Status);
        Assert.Equal(CardStatus.Worse, session.Result.Cards[1].Status);
    }
}
