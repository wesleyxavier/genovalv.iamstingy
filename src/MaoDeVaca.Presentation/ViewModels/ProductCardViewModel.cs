using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// Atualização parcial de campos editáveis de um cartão.
/// </summary>
public sealed record ProductInputPatch(
    int? PriceCents = null,
    string? Qty = null,
    string? Unit = null,
    string? Rolls = null,
    string? Meters = null,
    int? Layers = null);

/// <summary>
/// ViewModel de um cartão individual de produto na comparação.
/// </summary>
public sealed partial class ProductCardViewModel : ObservableObject
{
    private readonly Action<int> _onRemove;
    private readonly Action<int, ProductInputPatch>? _onUpdate;
    private ComparisonType? _comparisonType;
    private bool _isSyncing;
    private int _priceCents;
    private string _priceText = string.Empty;
    private string _qty = string.Empty;
    private string _rolls = string.Empty;
    private string _meters = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Label))]
    [NotifyPropertyChangedFor(nameof(CardLabelAutomationId))]
    [NotifyPropertyChangedFor(nameof(RemoveButtonAutomationId))]
    [NotifyPropertyChangedFor(nameof(PriceAutomationId))]
    [NotifyPropertyChangedFor(nameof(QtyAutomationId))]
    [NotifyPropertyChangedFor(nameof(RollsAutomationId))]
    [NotifyPropertyChangedFor(nameof(MetersAutomationId))]
    private int _index;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private bool _canRemove;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowQuantityInput))]
    [NotifyPropertyChangedFor(nameof(ShowUnitSelector))]
    private bool _isPaper;

    public ProductCardViewModel(
        int id,
        int index,
        bool canRemove,
        Action<int> onRemove,
        Action<int, ProductInputPatch>? onUpdate = null,
        ComparisonType comparisonType = ComparisonType.Peso,
        ProductInput? model = null)
    {
        ArgumentNullException.ThrowIfNull(onRemove);
        Id = id;
        _index = index;
        _canRemove = canRemove;
        _onRemove = onRemove;
        _onUpdate = onUpdate;

        SyncFromModel(
            model ?? new ProductInput
            {
                Id = id,
                Unit = ComparisonTypeCatalog.Get(comparisonType).DefaultUnit
            },
            comparisonType);
    }

    public int Id { get; }

    public string Label => ProductLabelFormatter.Format(Index);

    public string CardLabelAutomationId => $"CardLabel_{Index}";

    public string RemoveButtonAutomationId => $"RemoveCardButton_{Index}";

    public string PriceAutomationId => $"PriceEntry_{Index}";

    public string QtyAutomationId => $"QtyEntry_{Index}";

    public string RollsAutomationId => $"RollsEntry_{Index}";

    public string MetersAutomationId => $"MetersEntry_{Index}";

    public bool ShowQuantityInput => !IsPaper;

    public bool ShowUnitSelector => !IsPaper && UnitOptions.Count > 1;

    public ObservableCollection<UnitOptionViewModel> UnitOptions { get; } = [];

    public string PriceText
    {
        get => _priceText;
        set
        {
            if (_isSyncing)
            {
                SetProperty(ref _priceText, value);
                return;
            }

            var cents = MoneyInputHelper.PriceCentsFromInput(value);
            var formatted = MoneyInputHelper.FormatCentsField(cents);
            var changed = SetProperty(ref _priceText, formatted);
            if (!changed && value != formatted)
            {
                OnPropertyChanged(nameof(PriceText));
            }

            if (cents != _priceCents)
            {
                _priceCents = cents;
                _onUpdate?.Invoke(Id, new ProductInputPatch(PriceCents: cents));
            }
        }
    }

    public string Qty
    {
        get => _qty;
        set
        {
            var normalized = value ?? string.Empty;
            if (!SetProperty(ref _qty, normalized) || _isSyncing)
            {
                return;
            }

            _onUpdate?.Invoke(Id, new ProductInputPatch(Qty: normalized));
        }
    }

    public string Rolls
    {
        get => _rolls;
        set
        {
            var normalized = value ?? string.Empty;
            if (!SetProperty(ref _rolls, normalized) || _isSyncing)
            {
                return;
            }

            _onUpdate?.Invoke(Id, new ProductInputPatch(Rolls: normalized));
        }
    }

    public string Meters
    {
        get => _meters;
        set
        {
            var normalized = value ?? string.Empty;
            if (!SetProperty(ref _meters, normalized) || _isSyncing)
            {
                return;
            }

            _onUpdate?.Invoke(Id, new ProductInputPatch(Meters: normalized));
        }
    }

    public void SyncFromModel(ProductInput model, ComparisonType comparisonType)
    {
        ArgumentNullException.ThrowIfNull(model);

        _isSyncing = true;
        try
        {
            var metadata = ComparisonTypeCatalog.Get(comparisonType);
            var selectedUnit = string.IsNullOrEmpty(model.Unit) ? metadata.DefaultUnit : model.Unit;

            if (_comparisonType != comparisonType)
            {
                _comparisonType = comparisonType;
                IsPaper = comparisonType == ComparisonType.Papel;
                UnitOptions.Clear();
                foreach (var unit in metadata.Units)
                {
                    UnitOptions.Add(new UnitOptionViewModel(
                        unit.Value,
                        unit.Label,
                        Index,
                        string.Equals(unit.Value, selectedUnit, StringComparison.Ordinal),
                        SelectUnit));
                }

                OnPropertyChanged(nameof(ShowUnitSelector));
            }
            else
            {
                foreach (var option in UnitOptions)
                {
                    option.IsSelected = string.Equals(option.Value, selectedUnit, StringComparison.Ordinal);
                }
            }

            _priceCents = model.PriceCents;
            PriceText = MoneyInputHelper.FormatCentsField(model.PriceCents);
            Qty = model.Qty;
            Rolls = model.Rolls;
            Meters = model.Meters;
        }
        finally
        {
            _isSyncing = false;
        }
    }

    partial void OnIndexChanged(int value)
    {
        foreach (var option in UnitOptions)
        {
            option.CardIndex = value;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRemove))]
    private void Remove() => _onRemove(Id);

    [RelayCommand]
    private void SelectUnit(string? unit)
    {
        if (string.IsNullOrEmpty(unit))
        {
            return;
        }

        foreach (var option in UnitOptions)
        {
            option.IsSelected = string.Equals(option.Value, unit, StringComparison.Ordinal);
        }

        _onUpdate?.Invoke(Id, new ProductInputPatch(Unit: unit));
    }
}
