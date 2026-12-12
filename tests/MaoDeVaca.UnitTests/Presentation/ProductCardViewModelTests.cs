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
}
