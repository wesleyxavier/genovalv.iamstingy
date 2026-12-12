using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Infrastructure.Persistence;
using MaoDeVaca.Presentation.ViewModels;
using Moq;

namespace MaoDeVaca.UnitTests.Presentation;

public class ComparatorViewModelTests
{
    private static ComparatorViewModel CreateRealViewModel()
    {
        var session = new ComparatorSession(new InMemoryStateRepository());
        return new ComparatorViewModel(session);
    }

    [Fact]
    public void Constructor_NullSession_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ComparatorViewModel(null!));
    }

    [Fact]
    public void Constructor_ShouldStartWithTwoCardsAndBrandTitle()
    {
        var vm = CreateRealViewModel();

        Assert.Equal("Mão de Vaca", vm.BrandTitle);
        Assert.Equal(2, vm.Cards.Count);
        Assert.Equal("Produto A", vm.Cards[0].Label);
        Assert.Equal("Produto B", vm.Cards[1].Label);
        Assert.Equal("CardLabel_0", vm.Cards[0].CardLabelAutomationId);
        Assert.Equal("CardLabel_1", vm.Cards[1].CardLabelAutomationId);
        Assert.False(vm.Cards[0].CanRemove);
        Assert.False(vm.Cards[1].CanRemove);
        Assert.True(vm.CanAdd);
        Assert.True(vm.AddCardCommand.CanExecute(null));
    }

    [Fact]
    public void AddCardCommand_ShouldAddProdutoCWithRemoveVisible()
    {
        var vm = CreateRealViewModel();

        vm.AddCardCommand.Execute(null);

        Assert.Equal(3, vm.Cards.Count);
        Assert.Equal("Produto C", vm.Cards[2].Label);
        Assert.Equal("CardLabel_2", vm.Cards[2].CardLabelAutomationId);
        Assert.Equal("RemoveCardButton_2", vm.Cards[2].RemoveButtonAutomationId);
        Assert.False(vm.Cards[0].CanRemove);
        Assert.False(vm.Cards[1].CanRemove);
        Assert.True(vm.Cards[2].CanRemove);
    }

    [Fact]
    public void AddCardCommand_UpToMaxCards_ShouldLabelUpToProdutoTAndDisableCanAdd()
    {
        var vm = CreateRealViewModel();

        for (var i = 2; i < ComparisonConstants.MaxCards; i++)
        {
            vm.AddCardCommand.Execute(null);
        }

        Assert.Equal(20, vm.Cards.Count);
        Assert.Equal("Produto T", vm.Cards[19].Label);
        Assert.False(vm.CanAdd);
        Assert.False(vm.AddCardCommand.CanExecute(null));
    }

    [Fact]
    public void RemoveCard_FromThirdCard_ShouldReturnToTwoCardsAndReEnableAddIfNeeded()
    {
        var vm = CreateRealViewModel();
        vm.AddCardCommand.Execute(null);

        vm.Cards[2].RemoveCommand.Execute(null);

        Assert.Equal(2, vm.Cards.Count);
        Assert.Equal("Produto A", vm.Cards[0].Label);
        Assert.Equal("Produto B", vm.Cards[1].Label);
        Assert.False(vm.Cards[0].CanRemove);
        Assert.False(vm.Cards[1].CanRemove);
        Assert.True(vm.CanAdd);
    }

    [Fact]
    public void RemoveCard_IntermediateCard_ShouldReindexLabelsAndAutomationIds()
    {
        var vm = CreateRealViewModel();
        vm.AddCardCommand.Execute(null); // index 2 (Produto C, Id 3)
        vm.AddCardCommand.Execute(null); // index 3 (Produto D, Id 4)
        var fourthId = vm.Cards[3].Id;

        vm.Cards[2].RemoveCommand.Execute(null);

        Assert.Equal(3, vm.Cards.Count);
        Assert.Equal(fourthId, vm.Cards[2].Id);
        Assert.Equal(2, vm.Cards[2].Index);
        Assert.Equal("Produto C", vm.Cards[2].Label);
        Assert.Equal("CardLabel_2", vm.Cards[2].CardLabelAutomationId);
        Assert.Equal("RemoveCardButton_2", vm.Cards[2].RemoveButtonAutomationId);
        Assert.True(vm.Cards[2].CanRemove);
    }

    [Fact]
    public void StateChanged_FromMockSession_ShouldSyncViewModelAndDelegateCommands()
    {
        var cards = new List<ProductInput>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        };
        var sessionMock = new Mock<IComparatorSession>();
        sessionMock.SetupGet(s => s.Cards).Returns(() => cards.AsReadOnly());
        sessionMock.SetupGet(s => s.CanAdd).Returns(() => cards.Count < 20);
        sessionMock.Setup(s => s.CanRemove(It.IsAny<int>()))
            .Returns((int idx) => cards.Count > 2 && idx >= 2 && idx < cards.Count);
        sessionMock.Setup(s => s.AddCard()).Returns(() =>
        {
            cards.Add(new ProductInput { Id = 3 });
            sessionMock.Raise(s => s.StateChanged += null, EventArgs.Empty);
            return true;
        });

        var vm = new ComparatorViewModel(sessionMock.Object);
        vm.AddCardCommand.Execute(null);

        sessionMock.Verify(s => s.AddCard(), Times.Once);
        Assert.Equal(3, vm.Cards.Count);
        Assert.Equal("Produto C", vm.Cards[2].Label);
    }
}
