using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// Representa uma opção na barra de seleção de tipo de comparação.
/// </summary>
public sealed partial class ComparisonTypeOptionViewModel : ObservableObject
{
    private readonly Action<ComparisonType> _onSelect;

    [ObservableProperty]
    private bool _isSelected;

    public ComparisonTypeOptionViewModel(
        ComparisonType type,
        string label,
        bool isSelected,
        Action<ComparisonType> onSelect)
    {
        ArgumentNullException.ThrowIfNull(onSelect);
        Type = type;
        Label = label;
        _isSelected = isSelected;
        _onSelect = onSelect;
    }

    public ComparisonType Type { get; }

    public string Label { get; }

    public string AutomationId => $"TypeButton_{Type}";

    [RelayCommand]
    private void Select() => _onSelect(Type);
}
