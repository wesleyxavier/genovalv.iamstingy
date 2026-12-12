using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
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

    [Fact]
    public void Constructor_ShouldExposeFiveTypeOptionsWithPesoSelected()
    {
        var vm = CreateRealViewModel();

        Assert.Equal(ComparisonType.Peso, vm.SelectedType);
        Assert.Equal(5, vm.TypeOptions.Count);
        Assert.Equal(
            [
                ComparisonType.Peso,
                ComparisonType.Liquido,
                ComparisonType.Unidade,
                ComparisonType.Papel,
                ComparisonType.Comprimento
            ],
            vm.TypeOptions.Select(o => o.Type).ToArray());
        Assert.Equal(
            ["TypeButton_Peso", "TypeButton_Liquido", "TypeButton_Unidade", "TypeButton_Papel", "TypeButton_Comprimento"],
            vm.TypeOptions.Select(o => o.AutomationId).ToArray());
        Assert.True(vm.TypeOptions[0].IsSelected);
        Assert.All(vm.TypeOptions.Skip(1), o => Assert.False(o.IsSelected));
    }

    [Fact]
    public void SelectTypeCommand_ShouldPreservePriceClearQtyAndAdaptCardFields()
    {
        var vm = CreateRealViewModel();
        vm.Cards[0].PriceText = "590";
        vm.Cards[0].Qty = "2";
        vm.Cards[0].SelectUnitCommand.Execute("kg");

        vm.SelectTypeCommand.Execute(ComparisonType.Liquido);

        Assert.Equal(ComparisonType.Liquido, vm.SelectedType);
        Assert.False(vm.TypeOptions[0].IsSelected);
        Assert.True(vm.TypeOptions[1].IsSelected);
        Assert.Equal("5,90", vm.Cards[0].PriceText);
        Assert.Equal(string.Empty, vm.Cards[0].Qty);
        Assert.False(vm.Cards[0].IsPaper);
        Assert.True(vm.Cards[0].ShowUnitSelector);
        Assert.Equal(["ml", "L"], vm.Cards[0].UnitOptions.Select(u => u.Value).ToArray());
        Assert.True(vm.Cards[0].UnitOptions[0].IsSelected);

        vm.SelectTypeCommand.Execute(ComparisonType.Unidade);
        Assert.False(vm.Cards[0].ShowUnitSelector);
        Assert.False(vm.Cards[0].IsPaper);

        vm.SelectTypeCommand.Execute(ComparisonType.Comprimento);
        Assert.True(vm.Cards[0].ShowUnitSelector);
        Assert.Equal(["cm", "m"], vm.Cards[0].UnitOptions.Select(u => u.Value).ToArray());
        Assert.True(vm.Cards[0].UnitOptions[1].IsSelected);

        vm.SelectTypeCommand.Execute(ComparisonType.Papel);
        Assert.True(vm.Cards[0].IsPaper);
        Assert.False(vm.Cards[0].ShowUnitSelector);
        Assert.Equal("5,90", vm.Cards[0].PriceText);
    }

    [Fact]
    public void SelectTypeCommand_WhenSelectingAlreadyActiveType_ShouldKeepQtyAndUnit()
    {
        var vm = CreateRealViewModel();
        vm.Cards[0].PriceText = "1290";
        vm.Cards[0].Qty = "750";
        vm.Cards[0].SelectUnitCommand.Execute("kg");

        vm.TypeOptions[0].SelectCommand.Execute(null);

        Assert.Equal("12,90", vm.Cards[0].PriceText);
        Assert.Equal("750", vm.Cards[0].Qty);
        Assert.True(vm.Cards[0].UnitOptions[1].IsSelected);
    }

    [Fact]
    public void FillingTwoCards_ShouldUpdateRankingCostsAndVerdictWithoutReordering()
    {
        var vm = CreateRealViewModel();

        vm.Cards[0].PriceText = "833";
        vm.Cards[0].Qty = "700";

        Assert.False(vm.Cards[0].IsReady);
        Assert.True(vm.Cards[0].ShowHint);

        vm.Cards[1].PriceText = "1200";
        vm.Cards[1].Qty = "1";
        vm.Cards[1].SelectUnitCommand.Execute("kg");

        Assert.True(vm.Cards[0].IsReadyWithCost);
        Assert.Equal("1º", vm.Cards[0].PositionText);
        Assert.Equal("R$ 11,90/kg", vm.Cards[0].PrimaryCostText);
        Assert.Equal("R$ 1,19/100g", vm.Cards[0].SecondaryCostText);
        Assert.Equal("COMPENSA MAIS!", vm.Cards[0].VerdictText);

        Assert.Equal("2º", vm.Cards[1].PositionText);
        Assert.Equal("R$ 12,00/kg", vm.Cards[1].PrimaryCostText);
        Assert.False(vm.Cards[1].HasSecondaryCost);
        Assert.Equal("EMPATADO", vm.Cards[1].VerdictText);

        vm.Cards[1].PriceText = "1500";

        Assert.Equal("Produto A", vm.Cards[0].Label);
        Assert.Equal("Produto B", vm.Cards[1].Label);
        Assert.Equal("2º", vm.Cards[1].PositionText);
        Assert.Equal("+26,1% que o vencedor", vm.Cards[1].VerdictText);
    }

    [Fact]
    public void PaperMode_ShouldBeVisibleOnlyForPapelAndDefaultToCamada()
    {
        var vm = CreateRealViewModel();

        Assert.False(vm.IsPaperModeVisible);
        Assert.True(vm.IsCamadaMode);
        Assert.False(vm.IsMetroMode);

        vm.SelectTypeCommand.Execute(ComparisonType.Papel);

        Assert.True(vm.IsPaperModeVisible);
        Assert.True(vm.IsCamadaMode);
        Assert.False(vm.IsMetroMode);
        Assert.True(vm.Cards[0].ShowLayersSelector);
        Assert.True(vm.Cards[1].ShowLayersSelector);

        vm.SelectTypeCommand.Execute(ComparisonType.Comprimento);

        Assert.False(vm.IsPaperModeVisible);
        Assert.False(vm.Cards[0].ShowLayersSelector);
    }

    [Fact]
    public void SetPaperModeCommands_ShouldToggleRankingAndLayersSelectorForPrdExample()
    {
        var vm = CreateRealViewModel();
        vm.SelectTypeCommand.Execute(ComparisonType.Papel);

        vm.Cards[0].PriceText = "2190";
        vm.Cards[0].Rolls = "12";
        vm.Cards[0].Meters = "30";
        vm.Cards[0].SetSimplesCommand.Execute(null);

        vm.Cards[1].PriceText = "1590";
        vm.Cards[1].Rolls = "4";
        vm.Cards[1].Meters = "60";
        vm.Cards[1].SetDuplaCommand.Execute(null);

        Assert.Equal("2º", vm.Cards[0].PositionText);
        Assert.Equal("R$ 6,08/100 m de camada", vm.Cards[0].PrimaryCostText);
        Assert.Equal("+83,6% que o vencedor", vm.Cards[0].VerdictText);

        Assert.Equal("1º", vm.Cards[1].PositionText);
        Assert.Equal("R$ 3,31/100 m de camada", vm.Cards[1].PrimaryCostText);
        Assert.Equal("R$ 6,63/100 m", vm.Cards[1].SecondaryCostText);
        Assert.Equal("COMPENSA MAIS!", vm.Cards[1].VerdictText);

        vm.SetMetroModeCommand.Execute(null);

        Assert.False(vm.IsCamadaMode);
        Assert.True(vm.IsMetroMode);
        Assert.False(vm.Cards[0].ShowLayersSelector);
        Assert.False(vm.Cards[1].ShowLayersSelector);

        Assert.Equal("1º", vm.Cards[0].PositionText);
        Assert.Equal("R$ 6,08/100 m", vm.Cards[0].PrimaryCostText);
        Assert.Equal("COMPENSA MAIS!", vm.Cards[0].VerdictText);

        Assert.Equal("2º", vm.Cards[1].PositionText);
        Assert.Equal("R$ 6,63/100 m", vm.Cards[1].PrimaryCostText);
        Assert.Equal("R$ 3,31/100 m de camada", vm.Cards[1].SecondaryCostText);
        Assert.Equal("+8,9% que o vencedor", vm.Cards[1].VerdictText);

        vm.SetCamadaModeCommand.Execute(null);

        Assert.True(vm.IsCamadaMode);
        Assert.True(vm.Cards[0].ShowLayersSelector);
        Assert.Equal("1º", vm.Cards[1].PositionText);

        vm.SetPaperModeCommand.Execute(PaperMode.Metro);
        Assert.True(vm.IsMetroMode);
        Assert.Equal("1º", vm.Cards[0].PositionText);
    }

    [Fact]
    public void ClearAllAndUndoClearCommands_ShouldToggleUndoVisibleAndRestoreCards()
    {
        var timer = new FakeViewModelUndoTimer();
        var session = new ComparatorSession(new InMemoryStateRepository(), timer);
        var vm = new ComparatorViewModel(session);

        Assert.False(vm.UndoVisible);

        vm.AddCardCommand.Execute(null);
        vm.Cards[0].PriceText = "990";
        vm.Cards[0].Qty = "500";
        vm.Cards[1].PriceText = "1500";
        vm.Cards[1].Qty = "1";
        vm.Cards[1].SelectUnitCommand.Execute("kg");
        vm.Cards[2].PriceText = "450";
        vm.Cards[2].Qty = "250";

        vm.ClearAllCommand.Execute(null);

        Assert.True(vm.UndoVisible);
        Assert.Equal(2, vm.Cards.Count);
        Assert.Equal("Produto A", vm.Cards[0].Label);
        Assert.Equal("Produto B", vm.Cards[1].Label);
        Assert.Equal(string.Empty, vm.Cards[0].PriceText);
        Assert.Equal(string.Empty, vm.Cards[0].Qty);
        Assert.True(vm.Cards[0].ShowHint);

        vm.UndoClearCommand.Execute(null);

        Assert.False(vm.UndoVisible);
        Assert.Equal(3, vm.Cards.Count);
        Assert.Equal("9,90", vm.Cards[0].PriceText);
        Assert.Equal("500", vm.Cards[0].Qty);
        Assert.Equal("4,50", vm.Cards[2].PriceText);
        Assert.True(vm.Cards[0].IsReadyWithCost);
    }

    [Fact]
    public void UndoVisible_WhenTimerExpires_ShouldBecomeFalse()
    {
        var timer = new FakeViewModelUndoTimer();
        var session = new ComparatorSession(new InMemoryStateRepository(), timer);
        var vm = new ComparatorViewModel(session);

        vm.Cards[0].PriceText = "500";
        vm.ClearAllCommand.Execute(null);
        Assert.True(vm.UndoVisible);

        timer.TriggerElapsed();

        Assert.False(vm.UndoVisible);
    }

    [Fact]
    public void ClearAllAndUndoClearCommands_ShouldDelegateToSessionAndSyncUndoVisible()
    {
        var cards = new List<ProductInput>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        };
        var undoVisible = false;
        var sessionMock = new Mock<IComparatorSession>();
        sessionMock.SetupGet(s => s.Cards).Returns(() => cards.AsReadOnly());
        sessionMock.SetupGet(s => s.UndoVisible).Returns(() => undoVisible);
        sessionMock.Setup(s => s.ClearAll()).Callback(() =>
        {
            undoVisible = true;
            sessionMock.Raise(s => s.StateChanged += null, EventArgs.Empty);
        });
        sessionMock.Setup(s => s.UndoClear()).Callback(() =>
        {
            undoVisible = false;
            sessionMock.Raise(s => s.StateChanged += null, EventArgs.Empty);
        });

        var vm = new ComparatorViewModel(sessionMock.Object);
        Assert.False(vm.UndoVisible);

        vm.ClearAllCommand.Execute(null);
        sessionMock.Verify(s => s.ClearAll(), Times.Once);
        Assert.True(vm.UndoVisible);

        vm.UndoClearCommand.Execute(null);
        sessionMock.Verify(s => s.UndoClear(), Times.Once);
        Assert.False(vm.UndoVisible);
    }

    [Fact]
    public void ToggleThemeCommand_ShouldUpdateThemeModeButtonTextAndAccessibilityLabels()
    {
        var repo = new InMemoryStateRepository();
        repo.SaveThemeMode(AppThemeMode.Light);
        var session = new ComparatorSession(repo);
        var vm = new ComparatorViewModel(session);

        var changedProperties = new List<string?>();
        vm.PropertyChanged += (_, args) => changedProperties.Add(args.PropertyName);

        Assert.Equal(AppThemeMode.Light, vm.ThemeMode);
        Assert.False(vm.IsDarkTheme);
        Assert.Equal("Escuro", vm.ThemeButtonText);
        Assert.Equal("Ativar tema escuro", vm.ThemeAccessibilityLabel);
        Assert.Equal("Ativar tema escuro", vm.ThemeToggleAccessibilityLabel);

        vm.ToggleThemeCommand.Execute(null);

        Assert.Equal(AppThemeMode.Dark, vm.ThemeMode);
        Assert.True(vm.IsDarkTheme);
        Assert.Equal("Claro", vm.ThemeButtonText);
        Assert.Equal("Ativar tema claro", vm.ThemeAccessibilityLabel);
        Assert.Equal("Ativar tema claro", vm.ThemeToggleAccessibilityLabel);
        Assert.Contains(nameof(ComparatorViewModel.ThemeMode), changedProperties);
        Assert.Contains(nameof(ComparatorViewModel.IsDarkTheme), changedProperties);
        Assert.Contains(nameof(ComparatorViewModel.ThemeButtonText), changedProperties);
        Assert.Contains(nameof(ComparatorViewModel.ThemeAccessibilityLabel), changedProperties);
        Assert.Contains(nameof(ComparatorViewModel.ThemeToggleAccessibilityLabel), changedProperties);

        vm.ToggleThemeCommand.Execute(null);

        Assert.Equal(AppThemeMode.Light, vm.ThemeMode);
        Assert.False(vm.IsDarkTheme);
        Assert.Equal("Escuro", vm.ThemeButtonText);
        Assert.Equal("Ativar tema escuro", vm.ThemeAccessibilityLabel);
    }

    [Fact]
    public void ToggleThemeCommand_WithMockSession_ShouldDelegateAndSyncThemeMode()
    {
        var cards = new List<ProductInput>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        };
        var themeMode = AppThemeMode.Light;
        var sessionMock = new Mock<IComparatorSession>();
        sessionMock.SetupGet(s => s.Cards).Returns(() => cards.AsReadOnly());
        sessionMock.SetupGet(s => s.ThemeMode).Returns(() => themeMode);
        sessionMock.Setup(s => s.ToggleTheme()).Callback(() =>
        {
            themeMode = themeMode == AppThemeMode.Dark ? AppThemeMode.Light : AppThemeMode.Dark;
            sessionMock.Raise(s => s.StateChanged += null, EventArgs.Empty);
        });

        var vm = new ComparatorViewModel(sessionMock.Object);
        Assert.False(vm.IsDarkTheme);

        vm.ToggleThemeCommand.Execute(null);

        sessionMock.Verify(s => s.ToggleTheme(), Times.Once);
        Assert.True(vm.IsDarkTheme);
        Assert.Equal(AppThemeMode.Dark, vm.ThemeMode);
    }

    private sealed class FakeViewModelUndoTimer : MaoDeVaca.Application.Abstractions.IUndoTimer
    {
        private Action? _onElapsed;

        public void Schedule(TimeSpan delay, Action onElapsed) => _onElapsed = onElapsed;

        public void Cancel() => _onElapsed = null;

        public void TriggerElapsed()
        {
            var callback = _onElapsed;
            _onElapsed = null;
            callback?.Invoke();
        }
    }
}
