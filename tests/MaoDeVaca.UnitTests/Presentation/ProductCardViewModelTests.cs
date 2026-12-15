using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Presentation.ViewModels;

namespace MaoDeVaca.UnitTests.Presentation;

public class ProductCardViewModelTests
{
    [Fact]
    public void Constructor_ShouldSetInitialPropertiesAndAutomationIds()
    {
        var vm = new ProductCardViewModel(id: 7, index: 2, canRemove: true, onRemove: _ => { });

        Assert.Equal(7, vm.Id);
        Assert.Equal(2, vm.Index);
        Assert.True(vm.CanRemove);
        Assert.Equal("Produto C", vm.Label);
        Assert.Equal("CardLabel_2", vm.CardLabelAutomationId);
        Assert.Equal("RemoveCardButton_2", vm.RemoveButtonAutomationId);
        Assert.True(vm.RemoveCommand.CanExecute(null));
    }

    [Fact]
    public void RemoveCommand_WhenCanRemoveIsFalse_CannotExecute()
    {
        var invoked = false;
        var vm = new ProductCardViewModel(id: 1, index: 0, canRemove: false, onRemove: _ => invoked = true);

        Assert.False(vm.RemoveCommand.CanExecute(null));
        Assert.False(invoked);
    }

    [Fact]
    public void RemoveCommand_WhenExecuted_ShouldInvokeCallbackWithId()
    {
        int? removedId = null;
        var vm = new ProductCardViewModel(id: 42, index: 2, canRemove: true, onRemove: id => removedId = id);

        vm.RemoveCommand.Execute(null);

        Assert.Equal(42, removedId);
    }

    [Fact]
    public void UpdatingIndexAndCanRemove_ShouldRaisePropertyChangedForDerivedProperties()
    {
        var vm = new ProductCardViewModel(id: 3, index: 3, canRemove: true, onRemove: _ => { });
        var changed = new List<string?>();
        vm.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        vm.Index = 2;
        vm.CanRemove = false;

        Assert.Equal("Produto C", vm.Label);
        Assert.Equal("CardLabel_2", vm.CardLabelAutomationId);
        Assert.Equal("RemoveCardButton_2", vm.RemoveButtonAutomationId);
        Assert.False(vm.RemoveCommand.CanExecute(null));
        Assert.Contains(nameof(ProductCardViewModel.Index), changed);
        Assert.Contains(nameof(ProductCardViewModel.Label), changed);
        Assert.Contains(nameof(ProductCardViewModel.CardLabelAutomationId), changed);
        Assert.Contains(nameof(ProductCardViewModel.RemoveButtonAutomationId), changed);
        Assert.Contains(nameof(ProductCardViewModel.CanRemove), changed);
    }

    [Fact]
    public void Constructor_ShouldExposeInputAutomationIdsAndUnitOptions()
    {
        var vm = new ProductCardViewModel(id: 1, index: 0, canRemove: false, onRemove: _ => { });

        Assert.Equal("PriceEntry_0", vm.PriceAutomationId);
        Assert.Equal("QtyEntry_0", vm.QtyAutomationId);
        Assert.Equal("RollsEntry_0", vm.RollsAutomationId);
        Assert.Equal("MetersEntry_0", vm.MetersAutomationId);
        Assert.False(vm.IsPaper);
        Assert.True(vm.ShowQuantityInput);
        Assert.True(vm.ShowUnitSelector);
        Assert.Equal(["UnitChip_0_g", "UnitChip_0_kg"], vm.UnitOptions.Select(u => u.AutomationId).ToArray());
        Assert.True(vm.UnitOptions[0].IsSelected);
        Assert.False(vm.UnitOptions[1].IsSelected);
    }

    [Fact]
    public void PriceText_WhenDigitsTyped_ShouldFormatAsMoneyAndNotifyUpdateWithoutLoop()
    {
        ProductInputPatch? lastPatch = null;
        var updateCalls = 0;
        var vm = new ProductCardViewModel(
            id: 1,
            index: 0,
            canRemove: false,
            onRemove: _ => { },
            onUpdate: (_, patch) =>
            {
                updateCalls++;
                lastPatch = patch;
            });

        vm.PriceText = "1590";

        Assert.Equal("15,90", vm.PriceText);
        Assert.Equal(1590, lastPatch?.PriceCents);
        Assert.Equal(1, updateCalls);

        vm.PriceText = "15,90";
        Assert.Equal(1, updateCalls);

        vm.PriceText = string.Empty;
        Assert.Equal(string.Empty, vm.PriceText);
        Assert.Equal(0, lastPatch?.PriceCents);
        Assert.Equal(2, updateCalls);
    }

    [Fact]
    public void SelectUnit_AndPaperFields_ShouldInvokeUpdateCallback()
    {
        var patches = new List<ProductInputPatch>();
        var vm = new ProductCardViewModel(
            id: 2,
            index: 1,
            canRemove: false,
            onRemove: _ => { },
            onUpdate: (_, patch) => patches.Add(patch),
            comparisonType: ComparisonType.Papel,
            model: new ProductInput { Id = 2, Unit = "m" });

        Assert.True(vm.IsPaper);
        Assert.False(vm.ShowQuantityInput);
        Assert.False(vm.ShowUnitSelector);

        vm.Rolls = "12";
        vm.Meters = "30";

        Assert.Equal(2, patches.Count);
        Assert.Equal("12", patches[0].Rolls);
        Assert.Equal("30", patches[1].Meters);
    }

    [Fact]
    public void UpdatingIndex_ShouldUpdateInputAndUnitChipAutomationIds()
    {
        var vm = new ProductCardViewModel(id: 3, index: 2, canRemove: true, onRemove: _ => { });

        vm.Index = 1;

        Assert.Equal("PriceEntry_1", vm.PriceAutomationId);
        Assert.Equal("QtyEntry_1", vm.QtyAutomationId);
        Assert.Equal("RollsEntry_1", vm.RollsAutomationId);
        Assert.Equal("MetersEntry_1", vm.MetersAutomationId);
        Assert.Equal("CardPosition_1", vm.CardPositionAutomationId);
        Assert.Equal("CardPrimaryCost_1", vm.CardPrimaryCostAutomationId);
        Assert.Equal("CardSecondaryCost_1", vm.CardSecondaryCostAutomationId);
        Assert.Equal("CardVerdict_1", vm.CardVerdictAutomationId);
        Assert.Equal("CardHint_1", vm.CardHintAutomationId);
        Assert.Equal(["UnitChip_1_g", "UnitChip_1_kg"], vm.UnitOptions.Select(u => u.AutomationId).ToArray());
    }

    [Fact]
    public void RankingProperties_WhenNotReady_ShouldShowDotAndHint()
    {
        var vm = new ProductCardViewModel(id: 1, index: 0, canRemove: false, onRemove: _ => { });

        Assert.Equal("CardPosition_0", vm.CardPositionAutomationId);
        Assert.Equal("CardPrimaryCost_0", vm.CardPrimaryCostAutomationId);
        Assert.Equal("CardSecondaryCost_0", vm.CardSecondaryCostAutomationId);
        Assert.Equal("CardVerdict_0", vm.CardVerdictAutomationId);
        Assert.Equal("CardHint_0", vm.CardHintAutomationId);

        Assert.False(vm.IsReady);
        Assert.False(vm.IsReadyWithCost);
        Assert.True(vm.ShowHint);
        Assert.Equal("•", vm.PositionText);
        Assert.False(vm.IsWinner);
        Assert.False(vm.IsTie);
        Assert.False(vm.HasSecondaryCost);
        Assert.Equal(string.Empty, vm.PrimaryCostText);
        Assert.Equal(string.Empty, vm.SecondaryCostText);
        Assert.Equal(string.Empty, vm.VerdictText);
        Assert.Equal("Preencha os campos", vm.HintText);
    }

    [Fact]
    public void RankingProperties_WhenWinnerTieWorseAndPending_ShouldFormatCorrectly()
    {
        var vm = new ProductCardViewModel(id: 1, index: 0, canRemove: false, onRemove: _ => { });
        var model = new ProductInput { Id = 1, PriceCents = 833, Qty = "700", Unit = "g" };

        var winnerResult = new CardResult(
            1,
            CardStatus.Winner,
            1,
            new Cost(new CostLine(11.9m, "/kg"), new CostLine(1.19m, "/100g")),
            0m);

        vm.SyncFromModel(model, ComparisonType.Peso, winnerResult, comparisonReady: true);

        Assert.True(vm.IsReady);
        Assert.True(vm.IsReadyWithCost);
        Assert.False(vm.ShowHint);
        Assert.Equal("1º", vm.PositionText);
        Assert.True(vm.IsWinner);
        Assert.False(vm.IsTie);
        Assert.Equal("R$ 11,90/kg", vm.PrimaryCostText);
        Assert.Equal("R$ 1,19/100g", vm.SecondaryCostText);
        Assert.True(vm.HasSecondaryCost);
        Assert.Equal("COMPENSA MAIS!", vm.VerdictText);
        vm.IsResultRevealed = true;
        Assert.Equal("Melhor", vm.CardBadgeText);
        Assert.Equal("Remover Produto A", vm.RemoveLabel);

        var tieResult = new CardResult(
            1,
            CardStatus.Tie,
            2,
            new Cost(new CostLine(12m, "/kg"), null),
            0.84m);

        vm.SyncFromModel(model, ComparisonType.Peso, tieResult, comparisonReady: true);

        Assert.Equal("2º", vm.PositionText);
        Assert.False(vm.IsWinner);
        Assert.True(vm.IsTie);
        Assert.False(vm.HasSecondaryCost);
        Assert.Equal(string.Empty, vm.SecondaryCostText);
        Assert.Equal("EMPATADO", vm.VerdictText);
        Assert.Equal("Empate", vm.CardBadgeText);

        var worseResult = new CardResult(
            1,
            CardStatus.Worse,
            3,
            new Cost(new CostLine(10m, "/kg"), null),
            5.9322m);

        vm.SyncFromModel(model, ComparisonType.Peso, worseResult, comparisonReady: true);

        Assert.Equal("3º", vm.PositionText);
        Assert.False(vm.IsWinner);
        Assert.False(vm.IsTie);
        Assert.Equal("+5,9% que o vencedor", vm.VerdictText);
        Assert.Equal("+5,9%", vm.CardBadgeText);

        var pendingResult = new CardResult(1, CardStatus.Pending, null, null, null);
        vm.SyncFromModel(model, ComparisonType.Peso, pendingResult, comparisonReady: true);

        Assert.True(vm.IsReady);
        Assert.False(vm.IsReadyWithCost);
        Assert.True(vm.ShowHint);
        Assert.Equal("•", vm.PositionText);
        Assert.Equal(string.Empty, vm.VerdictText);
    }

    [Fact]
    public void LayersSelector_ShouldBeVisibleOnlyForPapelCamadaAndUpdateAutomationIds()
    {
        var vm = new ProductCardViewModel(
            id: 1,
            index: 1,
            canRemove: false,
            onRemove: _ => { },
            comparisonType: ComparisonType.Papel,
            model: new ProductInput { Id = 1, Unit = "m", Layers = 1 },
            paperMode: PaperMode.Camada);

        Assert.True(vm.ShowLayersSelector);
        Assert.True(vm.IsSimples);
        Assert.False(vm.IsDupla);
        Assert.Equal("LayersSimplesButton_1", vm.LayersSimplesAutomationId);
        Assert.Equal("LayersDuplaButton_1", vm.LayersDuplaAutomationId);

        vm.Index = 0;
        Assert.Equal("LayersSimplesButton_0", vm.LayersSimplesAutomationId);
        Assert.Equal("LayersDuplaButton_0", vm.LayersDuplaAutomationId);

        vm.SyncFromModel(
            new ProductInput { Id = 1, Unit = "m", Layers = 2 },
            ComparisonType.Papel,
            paperMode: PaperMode.Metro);

        Assert.False(vm.ShowLayersSelector);
        Assert.False(vm.IsSimples);
        Assert.True(vm.IsDupla);

        vm.SyncFromModel(
            new ProductInput { Id = 1, Unit = "g", Layers = 1 },
            ComparisonType.Peso,
            paperMode: PaperMode.Camada);

        Assert.False(vm.ShowLayersSelector);
    }

    [Fact]
    public void SetLayersCommands_ShouldUpdateLayersAndInvokePatchCallback()
    {
        var patches = new List<ProductInputPatch>();
        var vm = new ProductCardViewModel(
            id: 5,
            index: 0,
            canRemove: false,
            onRemove: _ => { },
            onUpdate: (_, patch) => patches.Add(patch),
            comparisonType: ComparisonType.Papel,
            model: new ProductInput { Id = 5, Unit = "m", Layers = 1 });

        vm.SetDuplaCommand.Execute(null);
        Assert.False(vm.IsSimples);
        Assert.True(vm.IsDupla);
        Assert.Equal(2, patches[^1].Layers);

        vm.SetSimplesCommand.Execute(null);
        Assert.True(vm.IsSimples);
        Assert.False(vm.IsDupla);
        Assert.Equal(1, patches[^1].Layers);

        vm.SetLayersCommand.Execute(2);
        Assert.True(vm.IsDupla);
        Assert.Equal(2, patches[^1].Layers);
        Assert.Equal(3, patches.Count);
    }
}
