using MaoDeVaca.Presentation.ViewModels;

namespace MaoDeVaca.App;

public partial class MainPage : ContentPage
{
    public MainPage(ComparatorViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        InitializeComponent();
        BindingContext = viewModel;
    }
}
