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
        Assert.Equal(["UnitChip_1_g", "UnitChip_1_kg"], vm.UnitOptions.Select(u => u.AutomationId).ToArray());
    }
}
