using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// Representa um chip de unidade de medida dentro de um cartão de produto.
/// </summary>
public sealed partial class UnitOptionViewModel : ObservableObject
{
    private readonly Action<string> _onSelect;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutomationId))]
    private int _cardIndex;

    [ObservableProperty]
    private bool _isSelected;

    public UnitOptionViewModel(
        string value,
        string label,
        int cardIndex,
        bool isSelected,
        Action<string> onSelect)
    {
        ArgumentNullException.ThrowIfNull(onSelect);
        Value = value;
        Label = label;
        _cardIndex = cardIndex;
        _isSelected = isSelected;
        _onSelect = onSelect;
    }

    public string Value { get; }

    public string Label { get; }

    public string AutomationId => $"UnitChip_{CardIndex}_{Value}";

    [RelayCommand]
    private void Select() => _onSelect(Value);
}
