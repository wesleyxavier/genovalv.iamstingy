using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Comparison;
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
    private PaperMode _paperMode = PaperMode.Camada;
    private int _layers = 1;
    private bool _isSyncing;
    private int _priceCents;
    private string _priceText = string.Empty;
    private string _qty = string.Empty;
    private string _rolls = string.Empty;
    private string _meters = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Label))]
    [NotifyPropertyChangedFor(nameof(Letter))]
    [NotifyPropertyChangedFor(nameof(ShortName))]
    [NotifyPropertyChangedFor(nameof(CardLabelAutomationId))]
    [NotifyPropertyChangedFor(nameof(RemoveButtonAutomationId))]
    [NotifyPropertyChangedFor(nameof(RemoveLabel))]
    [NotifyPropertyChangedFor(nameof(PriceAutomationId))]
    [NotifyPropertyChangedFor(nameof(QtyAutomationId))]
    [NotifyPropertyChangedFor(nameof(RollsAutomationId))]
    [NotifyPropertyChangedFor(nameof(MetersAutomationId))]
    [NotifyPropertyChangedFor(nameof(LayersSimplesAutomationId))]
    [NotifyPropertyChangedFor(nameof(LayersDuplaAutomationId))]
    [NotifyPropertyChangedFor(nameof(CardPositionAutomationId))]
    [NotifyPropertyChangedFor(nameof(CardPrimaryCostAutomationId))]
    [NotifyPropertyChangedFor(nameof(CardSecondaryCostAutomationId))]
    [NotifyPropertyChangedFor(nameof(CardVerdictAutomationId))]
    [NotifyPropertyChangedFor(nameof(CardHintAutomationId))]
    private int _index;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private bool _canRemove;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowQuantityInput))]
    [NotifyPropertyChangedFor(nameof(ShowUnitSelector))]
    [NotifyPropertyChangedFor(nameof(ShowLayersSelector))]
    private bool _isPaper;

    [ObservableProperty]
    private bool _isReady;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowHint))]
    private bool _isReadyWithCost;

    [ObservableProperty]
    private string _positionText = "•";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWinnerOrTie))]
    private bool _isWinner;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWinnerOrTie))]
    private bool _isTie;

    [ObservableProperty]
    private string _primaryCostText = string.Empty;

    [ObservableProperty]
    private string _secondaryCostText = string.Empty;

    [ObservableProperty]
    private bool _hasSecondaryCost;

    [ObservableProperty]
    private string _verdictText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowWinVisual))]
    [NotifyPropertyChangedFor(nameof(ShowWorseVisual))]
    [NotifyPropertyChangedFor(nameof(ShowCrown))]
    [NotifyPropertyChangedFor(nameof(ShowCouponBest))]
    [NotifyPropertyChangedFor(nameof(ShowCouponWorse))]
    [NotifyPropertyChangedFor(nameof(CardBadgeText))]
    private bool _isResultRevealed;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowWinVisual))]
    [NotifyPropertyChangedFor(nameof(ShowWorseVisual))]
    [NotifyPropertyChangedFor(nameof(ShowCrown))]
    [NotifyPropertyChangedFor(nameof(ShowCouponBest))]
    [NotifyPropertyChangedFor(nameof(ShowCouponWorse))]
    [NotifyPropertyChangedFor(nameof(CardBadgeText))]
    private bool _isCalculating;

    [ObservableProperty]
    private bool _isActiveCard;

    [ObservableProperty]
    private double _hpFraction = 1.0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowWorseVisual))]
    [NotifyPropertyChangedFor(nameof(ShowCouponWorse))]
    [NotifyPropertyChangedFor(nameof(CardBadgeText))]
    private bool _isWorse;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CardBadgeText))]
    private string _diffBadgeText = string.Empty;

    [ObservableProperty]
    private decimal? _primaryCostValue;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowCouponBest))]
    [NotifyPropertyChangedFor(nameof(ShowCouponWorse))]
    [NotifyPropertyChangedFor(nameof(IsIncomplete))]
    private bool _hasOwnCost;

    public ProductCardViewModel(
        int id,
        int index,
        bool canRemove,
        Action<int> onRemove,
        Action<int, ProductInputPatch>? onUpdate = null,
        ComparisonType comparisonType = ComparisonType.Peso,
        ProductInput? model = null,
        CardResult? cardResult = null,
        bool comparisonReady = false,
        PaperMode paperMode = PaperMode.Camada)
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
            comparisonType,
            cardResult,
            comparisonReady,
            paperMode);
    }

    public int Id { get; }

    public string Label => ProductLabelFormatter.Format(Index);

    public string Letter => Index is >= 0 and < 26 ? ((char)('A' + Index)).ToString() : (Index + 1).ToString();

    public string ShortName => $"Produto {Letter}";

    public int PriceCents => _priceCents;

    public string SelectedUnit => UnitOptions.FirstOrDefault(u => u.IsSelected)?.Value
        ?? ComparisonTypeCatalog.Get(_comparisonType ?? ComparisonType.Peso).DefaultUnit;

    public string VisorPriceText => $"R$ {(_priceCents > 0 ? PriceText : "0,00")}";

    public string VisorQtyText => _comparisonType == ComparisonType.Papel
        ? $"{(string.IsNullOrEmpty(Meters) ? "0" : Meters)} m"
        : $"{(string.IsNullOrEmpty(Qty) ? "0" : Qty)} {SelectedUnit}";

    public string VisorRollsText => string.IsNullOrEmpty(Rolls) ? "1" : Rolls;

    public bool IsIncomplete => !HasOwnCost;

    public bool ShowWinVisual => IsResultRevealed && !IsCalculating && IsWinnerOrTie;

    public bool ShowWorseVisual => IsResultRevealed && !IsCalculating && IsWorse;

    public bool ShowCrown => IsResultRevealed && !IsCalculating && IsWinner;

    public bool ShowCouponBest => IsResultRevealed && !IsCalculating && IsWinnerOrTie;

    public bool ShowCouponWorse => IsResultRevealed && !IsCalculating && IsWorse;

    public string CardBadgeText => IsCalculating
        ? "..."
        : !IsResultRevealed
            ? string.Empty
            : IsWinner
                ? "Melhor"
                : IsTie
                    ? "Empate"
                    : IsWorse
                        ? DiffBadgeText
                        : string.Empty;

    public string RemoveLabel => $"Remover {ShortName}";

    public string CardLabelAutomationId => $"CardLabel_{Index}";

    public string RemoveButtonAutomationId => $"RemoveCardButton_{Index}";

    public string PriceAutomationId => $"PriceEntry_{Index}";

    public string QtyAutomationId => $"QtyEntry_{Index}";

    public string RollsAutomationId => $"RollsEntry_{Index}";

    public string MetersAutomationId => $"MetersEntry_{Index}";

    public string LayersSimplesAutomationId => $"LayersSimplesButton_{Index}";

    public string LayersDuplaAutomationId => $"LayersDuplaButton_{Index}";

    public string CardPositionAutomationId => $"CardPosition_{Index}";

    public string CardPrimaryCostAutomationId => $"CardPrimaryCost_{Index}";

    public string CardSecondaryCostAutomationId => $"CardSecondaryCost_{Index}";

    public string CardVerdictAutomationId => $"CardVerdict_{Index}";

    public string CardHintAutomationId => $"CardHint_{Index}";

    public bool ShowQuantityInput => !IsPaper;

    public bool ShowUnitSelector => !IsPaper && UnitOptions.Count > 1;

    public bool ShowLayersSelector => IsPaper && _paperMode == PaperMode.Camada;

    public bool IsSimples => _layers == 1;

    public bool IsDupla => _layers == 2;

    public bool ShowHint => !IsReadyWithCost;

    public bool IsWinnerOrTie => IsWinner || IsTie;

    public string HintText => "Preencha os campos";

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
            if (_isSyncing)
            {
                SetProperty(ref _qty, value ?? string.Empty);
                return;
            }

            var sanitized = DecimalInputHelper.SanitizeDecimalInput(value);
            var changed = SetProperty(ref _qty, sanitized);
            if (!changed && value != sanitized)
            {
                OnPropertyChanged(nameof(Qty));
                return;
            }

            if (changed)
            {
                _onUpdate?.Invoke(Id, new ProductInputPatch(Qty: sanitized));
            }
        }
    }

    public string Rolls
    {
        get => _rolls;
        set
        {
            if (_isSyncing)
            {
                SetProperty(ref _rolls, value ?? string.Empty);
                return;
            }

            var sanitized = DecimalInputHelper.SanitizeIntegerInput(value);
            var changed = SetProperty(ref _rolls, sanitized);
            if (!changed && value != sanitized)
            {
                OnPropertyChanged(nameof(Rolls));
                return;
            }

            if (changed)
            {
                _onUpdate?.Invoke(Id, new ProductInputPatch(Rolls: sanitized));
            }
        }
    }

    public string Meters
    {
        get => _meters;
        set
        {
            if (_isSyncing)
            {
                SetProperty(ref _meters, value ?? string.Empty);
                return;
            }

            var sanitized = DecimalInputHelper.SanitizeDecimalInput(value);
            var changed = SetProperty(ref _meters, sanitized);
            if (!changed && value != sanitized)
            {
                OnPropertyChanged(nameof(Meters));
                return;
            }

            if (changed)
            {
                _onUpdate?.Invoke(Id, new ProductInputPatch(Meters: sanitized));
            }
        }
    }

    public void SyncFromModel(
        ProductInput model,
        ComparisonType comparisonType,
        CardResult? cardResult = null,
        bool comparisonReady = false,
        PaperMode paperMode = PaperMode.Camada)
    {
        ArgumentNullException.ThrowIfNull(model);

        _isSyncing = true;
        try
        {
            var metadata = ComparisonTypeCatalog.Get(comparisonType);
            var selectedUnit = string.IsNullOrEmpty(model.Unit) ? metadata.DefaultUnit : model.Unit;
            var normalizedMode = paperMode == PaperMode.Metro ? PaperMode.Metro : PaperMode.Camada;
            var normalizedLayers = model.Layers == 2 ? 2 : 1;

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

            if (_paperMode != normalizedMode)
            {
                _paperMode = normalizedMode;
                OnPropertyChanged(nameof(ShowLayersSelector));
            }

            if (_layers != normalizedLayers)
            {
                _layers = normalizedLayers;
                OnPropertyChanged(nameof(IsSimples));
                OnPropertyChanged(nameof(IsDupla));
            }

            _priceCents = model.PriceCents;
            PriceText = MoneyInputHelper.FormatCentsField(model.PriceCents);
            Qty = model.Qty;
            Rolls = model.Rolls;
            Meters = model.Meters;

            OnPropertyChanged(nameof(VisorPriceText));
            OnPropertyChanged(nameof(VisorQtyText));
            OnPropertyChanged(nameof(VisorRollsText));
            OnPropertyChanged(nameof(SelectedUnit));

            ApplyResult(model, comparisonType, normalizedMode, cardResult, comparisonReady);
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private void ApplyResult(
        ProductInput model,
        ComparisonType comparisonType,
        PaperMode paperMode,
        CardResult? cardResult,
        bool comparisonReady)
    {
        IsReady = comparisonReady;

        var ownCost = cardResult?.Cost
            ?? CostRuleRegistry.Get(comparisonType).Compute(model, new RuleOptions(paperMode));

        HasOwnCost = ownCost is not null;
        PrimaryCostValue = ownCost?.Primary.Value;
        PrimaryCostText = ownCost is not null ? CostFormatter.FormatCostLine(ownCost.Primary) : string.Empty;
        HasSecondaryCost = ownCost?.Secondary is not null;
        SecondaryCostText = ownCost?.Secondary is not null
            ? CostFormatter.FormatCostLine(ownCost.Secondary)
            : string.Empty;

        var readyWithCost = comparisonReady && cardResult?.Cost is not null;
        IsReadyWithCost = readyWithCost;

        if (!readyWithCost)
        {
            PositionText = "•";
            IsWinner = false;
            IsTie = false;
            IsWorse = false;
            DiffBadgeText = string.Empty;
            VerdictText = string.Empty;
            HpFraction = 1.0;
            return;
        }

        PositionText = cardResult!.Position.HasValue ? $"{cardResult.Position.Value}º" : "•";
        IsWinner = cardResult.Status == CardStatus.Winner;
        IsTie = cardResult.Status is CardStatus.Tie or CardStatus.Tied;
        IsWorse = cardResult.Status == CardStatus.Worse;
        DiffBadgeText = cardResult.DiffPct.HasValue ? CostFormatter.FormatDiffPct(cardResult.DiffPct.Value) : string.Empty;
        VerdictText = cardResult.Status switch
        {
            CardStatus.Winner => "COMPENSA MAIS!",
            CardStatus.Tie or CardStatus.Tied => "EMPATADO",
            CardStatus.Worse when cardResult.DiffPct.HasValue =>
                $"{CostFormatter.FormatDiffPct(cardResult.DiffPct.Value)} que o vencedor",
            _ => string.Empty
        };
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

    [RelayCommand]
    private void SetLayers(int layers)
    {
        var normalized = layers == 2 ? 2 : 1;
        if (normalized == _layers)
        {
            return;
        }

        _layers = normalized;
        OnPropertyChanged(nameof(IsSimples));
        OnPropertyChanged(nameof(IsDupla));
        _onUpdate?.Invoke(Id, new ProductInputPatch(Layers: normalized));
    }

    [RelayCommand]
    private void SetSimples() => SetLayers(1);

    [RelayCommand]
    private void SetDupla() => SetLayers(2);
}
