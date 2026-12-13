using System.ComponentModel;
using MaoDeVaca.Presentation.ViewModels;

namespace MaoDeVaca.App.Views;

public partial class ProductCardView : ContentView
{
    public event EventHandler<ProductCardViewModel>? CardTapped;

    public ProductCardView()
    {
        InitializeComponent();
    }

    protected override void OnBindingContextChanged()
    {
        if (BindingContext is ProductCardViewModel oldVm)
        {
            oldVm.PropertyChanged -= OnViewModelPropertyChanged;
        }

        base.OnBindingContextChanged();

        if (BindingContext is ProductCardViewModel newVm)
        {
            newVm.PropertyChanged += OnViewModelPropertyChanged;
            UpdateHpFillWidth();
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ProductCardViewModel.HpFraction)
            or nameof(ProductCardViewModel.IsResultRevealed)
            or nameof(ProductCardViewModel.IsCalculating))
        {
            UpdateHpFillWidth();
        }
    }

    private void OnHpTrackSizeChanged(object? sender, EventArgs e) => UpdateHpFillWidth();

    private void UpdateHpFillWidth()
    {
        if (BindingContext is not ProductCardViewModel vm || HpTrack.Width <= 4)
        {
            return;
        }

        var available = HpTrack.Width - 4;
        var fraction = vm.IsResultRevealed && !vm.IsCalculating ? vm.HpFraction : 1.0;
        HpFill.WidthRequest = Math.Max(4, available * Math.Clamp(fraction, 0.08, 1.0));
    }

    private void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is ProductCardViewModel vm)
        {
            CardTapped?.Invoke(this, vm);
        }
    }
}
