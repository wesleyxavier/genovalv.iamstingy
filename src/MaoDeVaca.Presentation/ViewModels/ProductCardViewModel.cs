using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// ViewModel de um cartão individual de produto na comparação.
/// </summary>
public sealed partial class ProductCardViewModel : ObservableObject
{
    private readonly Action<int> _onRemove;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Label))]
    [NotifyPropertyChangedFor(nameof(CardLabelAutomationId))]
    [NotifyPropertyChangedFor(nameof(RemoveButtonAutomationId))]
    private int _index;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private bool _canRemove;

    public ProductCardViewModel(int id, int index, bool canRemove, Action<int> onRemove)
    {
        ArgumentNullException.ThrowIfNull(onRemove);
        Id = id;
        _index = index;
        _canRemove = canRemove;
        _onRemove = onRemove;
    }

    public int Id { get; }

    public string Label => ProductLabelFormatter.Format(Index);

    public string CardLabelAutomationId => $"CardLabel_{Index}";

    public string RemoveButtonAutomationId => $"RemoveCardButton_{Index}";

    [RelayCommand(CanExecute = nameof(CanRemove))]
    private void Remove() => _onRemove(Id);
}
