namespace MaoDeVaca.App.Views;

public partial class ProductCardView : ContentView
{
    public ProductCardView()
    {
        InitializeComponent();
    }

    // O preço se forma da direita para a esquerda: o cursor volta ao fim após cada reformatação.
    private void OnPriceTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry)
        {
            entry.Dispatcher.Dispatch(() => entry.CursorPosition = entry.Text?.Length ?? 0);
        }
    }
}
