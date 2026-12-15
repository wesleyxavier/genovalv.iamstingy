using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Formatting;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// Campo ativo no visor escuro da tela Comparar.
/// </summary>
public enum ActiveInputField
{
    Price = 0,
    Qty = 1,
    Rolls = 2
}

/// <summary>
/// ViewModel principal da tela de comparação de produtos.
/// </summary>
public sealed partial class ComparatorViewModel : ObservableObject
{
    private static readonly TimeSpan RouletteDuration = TimeSpan.FromMilliseconds(1500);
    private static readonly TimeSpan InfoToastDuration = TimeSpan.FromSeconds(5);

    private readonly IComparatorSession _session;
    private CancellationTokenSource? _rouletteCts;
    private CancellationTokenSource? _infoToastCts;
    private CancellationTokenSource? _removeToastCts;
    private IReadOnlyList<ProductInput>? _removeBackup;
    private int? _removeBackupActiveId;

    public TimeSpan RemoveUndoDuration { get; set; } = TimeSpan.FromSeconds(3);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCardCommand))]
    private bool _canAdd;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPaperModeVisible))]
    [NotifyPropertyChangedFor(nameof(QtyVisorLabel))]
    [NotifyPropertyChangedFor(nameof(UnitBarLabel))]
    private ComparisonType _selectedType;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCamadaMode))]
    [NotifyPropertyChangedFor(nameof(IsMetroMode))]
    private PaperMode _paperMode = PaperMode.Camada;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowTopToast))]
    [NotifyPropertyChangedFor(nameof(TopToastMessage))]
    [NotifyPropertyChangedFor(nameof(TopToastHasUndo))]
    private bool _undoVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDarkTheme))]
    [NotifyPropertyChangedFor(nameof(ThemeButtonText))]
    [NotifyPropertyChangedFor(nameof(ThemeAccessibilityLabel))]
    [NotifyPropertyChangedFor(nameof(ThemeToggleAccessibilityLabel))]
    [NotifyPropertyChangedFor(nameof(IsMvpLaranjaTheme))]
    private AppThemeMode _themeMode = AppThemeMode.MvpLaranja;

    [ObservableProperty]
    private int _activeCardId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPriceFieldActive))]
    [NotifyPropertyChangedFor(nameof(IsQtyFieldActive))]
    [NotifyPropertyChangedFor(nameof(IsRollsFieldActive))]
    private ActiveInputField _activeField = ActiveInputField.Price;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAvatarIdle))]
    [NotifyPropertyChangedFor(nameof(IsAvatarThink))]
    [NotifyPropertyChangedFor(nameof(IsAvatarWin))]
    [NotifyPropertyChangedFor(nameof(BubbleTitle))]
    [NotifyPropertyChangedFor(nameof(BubbleText))]
    private bool _isCalculating;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAvatarIdle))]
    [NotifyPropertyChangedFor(nameof(IsAvatarThink))]
    [NotifyPropertyChangedFor(nameof(IsAvatarWin))]
    [NotifyPropertyChangedFor(nameof(BubbleTitle))]
    [NotifyPropertyChangedFor(nameof(BubbleText))]
    private bool _isResultRevealed;

    [ObservableProperty]
    private bool _showCelebrateModal;

    [ObservableProperty]
    private bool _showThemeModal;

    [ObservableProperty]
    private bool _showClearConfirmModal;

    [ObservableProperty]
    private bool _showSkipIncompleteModal;

    [ObservableProperty]
    private string _skipIncompleteTitle = string.Empty;

    [ObservableProperty]
    private string _skipIncompleteMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowTopToast))]
    [NotifyPropertyChangedFor(nameof(TopToastMessage))]
    [NotifyPropertyChangedFor(nameof(TopToastHasUndo))]
    private string _infoToastMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowTopToast))]
    [NotifyPropertyChangedFor(nameof(TopToastMessage))]
    [NotifyPropertyChangedFor(nameof(TopToastHasUndo))]
    private string _removeToastMessage = string.Empty;

    [ObservableProperty]
    private string _winnerName = string.Empty;

    [ObservableProperty]
    private string _saveAmountText = string.Empty;

    [ObservableProperty]
    private string _savePctText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BubbleTitle))]
    [NotifyPropertyChangedFor(nameof(BubbleText))]
    private bool _hasReadyComparison;

    private int? _winnerCardId;

    public ComparatorViewModel(IComparatorSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        foreach (var metadata in ComparisonTypeCatalog.All)
        {
            TypeOptions.Add(new ComparisonTypeOptionViewModel(
                metadata.Type,
                metadata.Label,
                metadata.Type == _session.CurrentType,
                SelectType));
        }

        _session.StateChanged += OnSessionStateChanged;
        SyncFromSession();
    }

    public string BrandTitle => "Mão de Vaca";

    public bool IsPaperModeVisible => SelectedType == ComparisonType.Papel;

    public bool IsCamadaMode => PaperMode == PaperMode.Camada;

    public bool IsMetroMode => PaperMode == PaperMode.Metro;

    public bool IsDarkTheme => ThemeMode == AppThemeMode.Dark;

    public bool IsMvpLaranjaTheme => ThemeMode == AppThemeMode.MvpLaranja;

    public string ThemeButtonText => ThemeMode.ToString();

    public string ThemeAccessibilityLabel => "Escolher tema de cores";

    public string ThemeToggleAccessibilityLabel => ThemeAccessibilityLabel;

    public ProductCardViewModel? ActiveCard =>
        Cards.FirstOrDefault(c => c.Id == ActiveCardId) ?? Cards.FirstOrDefault();

    public int ActiveIndex => ActiveCard?.Index ?? 0;

    public string ActiveLetter => ActiveCard?.Letter ?? "A";

    public bool ActiveRemovable => ActiveCard?.CanRemove ?? false;

    public string ActiveRemoveLabel => ActiveCard is not null ? $"Remover {ActiveCard.ShortName}" : string.Empty;

    public string VisorPriceText => ActiveCard?.VisorPriceText ?? "R$ 0,00";

    public string VisorQtyText => ActiveCard?.VisorQtyText ?? "0 g";

    public string VisorRollsText => ActiveCard?.VisorRollsText ?? "1";

    public string VisorPriceInput
    {
        get => ActiveCard is { PriceCents: > 0 } card
            ? $"R$ {MoneyInputHelper.FormatCentsField(card.PriceCents)}"
            : string.Empty;
        set
        {
            if (ActiveCard is null)
            {
                return;
            }

            var digits = new string((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray()).TrimStart('0');
            if (digits.Length > 6)
            {
                digits = digits[..6];
            }

            var cents = int.TryParse(digits, out var parsed) ? parsed : 0;
            if (cents != ActiveCard.PriceCents)
            {
                IsResultRevealed = false;
                ShowCelebrateModal = false;
                _session.UpdateCard(ActiveCard.Id, priceCents: cents);
            }

            OnPropertyChanged(nameof(VisorPriceInput));
        }
    }

    public string VisorQtyInput
    {
        get
        {
            if (ActiveCard is null)
            {
                return string.Empty;
            }

            return IsPaperModeVisible ? ActiveCard.Meters : ActiveCard.Qty;
        }
        set
        {
            if (ActiveCard is null)
            {
                return;
            }

            var sanitized = DecimalInputHelper.SanitizeDecimalInput(value, maxLength: 7);
            var current = IsPaperModeVisible ? ActiveCard.Meters : ActiveCard.Qty;
            if (!string.Equals(sanitized, current, StringComparison.Ordinal))
            {
                IsResultRevealed = false;
                ShowCelebrateModal = false;
                if (IsPaperModeVisible)
                {
                    _session.UpdateCard(ActiveCard.Id, meters: sanitized);
                }
                else
                {
                    _session.UpdateCard(ActiveCard.Id, qty: sanitized);
                }
            }

            OnPropertyChanged(nameof(VisorQtyInput));
        }
    }

    public string VisorQtyUnit => IsPaperModeVisible
        ? "m"
        : ActiveCard?.SelectedUnit ?? string.Empty;

    public string VisorRollsInput
    {
        get => ActiveCard?.Rolls ?? string.Empty;
        set
        {
            if (ActiveCard is null)
            {
                return;
            }

            var sanitized = DecimalInputHelper.SanitizeIntegerInput(value, maxLength: 3).TrimStart('0');
            if (!string.Equals(sanitized, ActiveCard.Rolls, StringComparison.Ordinal))
            {
                IsResultRevealed = false;
                ShowCelebrateModal = false;
                _session.UpdateCard(ActiveCard.Id, rolls: sanitized);
            }

            OnPropertyChanged(nameof(VisorRollsInput));
        }
    }

    public string QtyVisorLabel => SelectedType switch
    {
        ComparisonType.Papel => "M/ROLO",
        ComparisonType.Comprimento => "COMPR.",
        _ => "QUANT."
    };

    public string UnitBarLabel => IsPaperModeVisible ? "Folha" : "Unidade";

    public bool IsPriceFieldActive => ActiveField == ActiveInputField.Price;
    public bool IsQtyFieldActive => ActiveField == ActiveInputField.Qty;
    public bool IsRollsFieldActive => ActiveField == ActiveInputField.Rolls;

    public bool IsAvatarThink => IsCalculating;
    public bool IsAvatarWin => IsResultRevealed && !IsCalculating;
    public bool IsAvatarIdle => !IsCalculating && !IsResultRevealed;

    public string BubbleTitle => IsCalculating
        ? "Hmm, calculando…"
        : IsResultRevealed
            ? $"{WinnerName} compensa mais!"
            : HasReadyComparison
                ? "Tudo pronto!"
                : "Bora comparar?";

    public string BubbleText => IsCalculating
        ? "Girando a roleta de preços"
        : IsResultRevealed
            ? "Confira o resultado no cupom"
            : HasReadyComparison
                ? "Toque em Comparar para girar a roleta."
                : "Digite o preço e a quantidade de cada produto.";

    public bool ShowTopToast => UndoVisible || !string.IsNullOrEmpty(RemoveToastMessage) || !string.IsNullOrEmpty(InfoToastMessage);

    public string TopToastMessage => UndoVisible
        ? "Tudo limpo"
        : !string.IsNullOrEmpty(RemoveToastMessage)
            ? RemoveToastMessage
            : InfoToastMessage;

    public bool TopToastHasUndo => UndoVisible || (_removeBackup is not null && !string.IsNullOrEmpty(RemoveToastMessage));

    public ObservableCollection<ComparisonTypeOptionViewModel> TypeOptions { get; } = [];

    public ObservableCollection<ProductCardViewModel> Cards { get; } = [];

    public event EventHandler? CarouselChanged;

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void AddCard()
    {
        ClearRemoveUndoState();
        IsResultRevealed = false;
        ShowCelebrateModal = false;
        if (_session.AddCard() && Cards.Count > 0)
        {
            SetActiveCard(Cards[^1].Id, ActiveInputField.Price);
        }
    }

    [RelayCommand]
    private void RemoveActiveCard()
    {
        var active = ActiveCard;
        if (active is null || !active.CanRemove)
        {
            return;
        }

        RemoveCardWithUndo(active.Id);
    }

    [RelayCommand]
    private void PickCard(ProductCardViewModel? card)
    {
        if (card is null)
        {
            return;
        }

        SetActiveCard(card.Id, ActiveInputField.Price);
    }

    [RelayCommand]
    private void PrevItem()
    {
        if (Cards.Count == 0)
        {
            return;
        }

        var idx = ActiveIndex;
        var prev = (idx - 1 + Cards.Count) % Cards.Count;
        SetActiveCard(Cards[prev].Id, ActiveInputField.Price);
    }

    [RelayCommand]
    private void NextItem()
    {
        if (Cards.Count == 0)
        {
            return;
        }

        var idx = ActiveIndex;
        var next = (idx + 1) % Cards.Count;
        SetActiveCard(Cards[next].Id, ActiveInputField.Price);
    }

    [RelayCommand]
    private void SelectPriceField() => ActiveField = ActiveInputField.Price;

    [RelayCommand]
    private void SelectQtyField() => ActiveField = ActiveInputField.Qty;

    [RelayCommand]
    private void SelectRollsField() => ActiveField = ActiveInputField.Rolls;

    [RelayCommand]
    private void Compare()
    {
        ActiveField = ActiveInputField.Price;
        TryStartCalculation();
    }

    [RelayCommand]
    private void PressKey(string? key)
    {
        if (string.IsNullOrEmpty(key) || ActiveCard is null)
        {
            return;
        }

        var card = ActiveCard;

        if (key == "OK")
        {
            if (ActiveField == ActiveInputField.Price)
            {
                ActiveField = ActiveInputField.Qty;
                return;
            }

            if (ActiveField == ActiveInputField.Qty && IsPaperModeVisible)
            {
                ActiveField = ActiveInputField.Rolls;
                return;
            }

            ActiveField = ActiveInputField.Price;
            TryStartCalculation();
            return;
        }

        IsResultRevealed = false;
        ShowCelebrateModal = false;

        if (key == "C")
        {
            switch (ActiveField)
            {
                case ActiveInputField.Price:
                    _session.UpdateCard(card.Id, priceCents: 0);
                    break;
                case ActiveInputField.Qty:
                    if (IsPaperModeVisible)
                    {
                        _session.UpdateCard(card.Id, meters: string.Empty);
                    }
                    else
                    {
                        _session.UpdateCard(card.Id, qty: string.Empty);
                    }
                    break;
                case ActiveInputField.Rolls:
                    _session.UpdateCard(card.Id, rolls: string.Empty);
                    break;
            }
            return;
        }

        if (key is "<" or "⌫")
        {
            switch (ActiveField)
            {
                case ActiveInputField.Price:
                    _session.UpdateCard(card.Id, priceCents: card.PriceCents / 10);
                    break;
                case ActiveInputField.Qty:
                    var currentQty = IsPaperModeVisible ? card.Meters : card.Qty;
                    var trimmed = currentQty.Length > 0 ? currentQty[..^1] : string.Empty;
                    if (IsPaperModeVisible)
                    {
                        _session.UpdateCard(card.Id, meters: trimmed);
                    }
                    else
                    {
                        _session.UpdateCard(card.Id, qty: trimmed);
                    }
                    break;
                case ActiveInputField.Rolls:
                    var currentRolls = card.Rolls;
                    _session.UpdateCard(card.Id, rolls: currentRolls.Length > 0 ? currentRolls[..^1] : string.Empty);
                    break;
            }
            return;
        }

        if (ActiveField == ActiveInputField.Price)
        {
            if (key.Length == 1 && char.IsAsciiDigit(key[0]))
            {
                var raw = (card.PriceCents == 0 ? string.Empty : card.PriceCents.ToString()) + key;
                if (raw.Length > 6)
                {
                    raw = raw[..6];
                }

                if (int.TryParse(raw, out var nextCents))
                {
                    _session.UpdateCard(card.Id, priceCents: nextCents);
                }
            }
            return;
        }

        if (ActiveField == ActiveInputField.Rolls)
        {
            if (key.Length == 1 && char.IsAsciiDigit(key[0]))
            {
                var nextRolls = (card.Rolls + key).TrimStart('0');
                if (nextRolls.Length > 3)
                {
                    nextRolls = nextRolls[..3];
                }

                _session.UpdateCard(card.Id, rolls: nextRolls);
            }
            return;
        }

        // ActiveInputField.Qty (ou Meters no modo Papel)
        var q = IsPaperModeVisible ? card.Meters : card.Qty;
        if (key == ",")
        {
            if (!q.Contains(',', StringComparison.Ordinal))
            {
                q = (string.IsNullOrEmpty(q) ? "0" : q) + ",";
            }
        }
        else if (key.Length == 1 && char.IsAsciiDigit(key[0]))
        {
            q += key;
        }

        if (q.Length > 7)
        {
            q = q[..7];
        }

        if (IsPaperModeVisible)
        {
            _session.UpdateCard(card.Id, meters: q);
        }
        else
        {
            _session.UpdateCard(card.Id, qty: q);
        }
    }

    [RelayCommand]
    private void SelectType(ComparisonType type)
    {
        _rouletteCts?.Cancel();
        ClearRemoveUndoState();
        IsCalculating = false;
        IsResultRevealed = false;
        ShowCelebrateModal = false;
        ActiveField = ActiveInputField.Price;
        _session.SetType(type);
    }

    [RelayCommand]
    private void SetPaperMode(PaperMode mode) => _session.SetPaperMode(mode);

    [RelayCommand]
    private void SetCamadaMode() => _session.SetPaperMode(PaperMode.Camada);

    [RelayCommand]
    private void SetMetroMode() => _session.SetPaperMode(PaperMode.Metro);

    [RelayCommand]
    private void AskClear() => ShowClearConfirmModal = true;

    [RelayCommand]
    private void CancelClear() => ShowClearConfirmModal = false;

    [RelayCommand]
    private void ConfirmClear()
    {
        ShowClearConfirmModal = false;
        ClearAll();
    }

    [RelayCommand]
    private void ClearAll()
    {
        _rouletteCts?.Cancel();
        ClearRemoveUndoState();
        IsCalculating = false;
        IsResultRevealed = false;
        ShowCelebrateModal = false;
        InfoToastMessage = string.Empty;
        _session.ClearAll();
        if (Cards.Count > 0)
        {
            SetActiveCard(Cards[0].Id, ActiveInputField.Price);
        }
    }

    [RelayCommand]
    private void UndoClear()
    {
        if (_removeBackup is not null)
        {
            var backup = _removeBackup;
            var activeId = _removeBackupActiveId;
            ClearRemoveUndoState();
            _session.RestoreCards(backup);
            if (activeId.HasValue && Cards.Any(c => c.Id == activeId.Value))
            {
                SetActiveCard(activeId.Value, ActiveInputField.Price);
            }
            return;
        }

        _session.UndoClear();
    }

    [RelayCommand]
    private void OpenThemeModal() => ShowThemeModal = true;

    [RelayCommand]
    private void CloseThemeModal() => ShowThemeModal = false;

    [RelayCommand]
    private void SelectTheme(AppThemeMode mode)
    {
        _session.SetThemeMode(mode);
        ShowThemeModal = false;
    }

    [RelayCommand]
    private void ToggleTheme() => _session.ToggleTheme();

    [RelayCommand]
    private void CancelSkipIncomplete() => ShowSkipIncompleteModal = false;

    [RelayCommand]
    private void ConfirmSkipIncomplete()
    {
        ShowSkipIncompleteModal = false;
        ClearRemoveUndoState();
        _session.RemoveIncompleteCards();
        StartRoulette();
    }

    [RelayCommand]
    private void CloseCelebrate()
    {
        ShowCelebrateModal = false;
        if (_winnerCardId.HasValue && Cards.Any(c => c.Id == _winnerCardId.Value))
        {
            SetActiveCard(_winnerCardId.Value, ActiveInputField.Price);
        }
    }

    private void TryStartCalculation()
    {
        var incomplete = Cards.Where(c => c.IsIncomplete).ToList();
        var completeCount = Cards.Count - incomplete.Count;

        if (completeCount < 2)
        {
            ShowInfoToast("Preencha preço e quantidade de pelo menos 2 produtos");
            return;
        }

        if (incomplete.Count > 0)
        {
            var names = string.Join(", ", incomplete.Select(c => c.ShortName));
            var verb = incomplete.Count > 1 ? "estão" : "está";
            SkipIncompleteTitle = $"Calcular sem {names}?";
            SkipIncompleteMessage = $"{names} {verb} sem preço ou quantidade. Se continuar, será removido da comparação.";
            ShowSkipIncompleteModal = true;
            return;
        }

        StartRoulette();
    }

    private void StartRoulette()
    {
        _rouletteCts?.Cancel();
        var cts = new CancellationTokenSource();
        _rouletteCts = cts;

        IsCalculating = true;
        IsResultRevealed = false;
        ShowCelebrateModal = false;
        UpdateCardPresentationStates();

        _ = RunRouletteAsync(cts.Token);
    }

    private async Task RunRouletteAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(RouletteDuration, token);
            if (token.IsCancellationRequested)
            {
                return;
            }

            IsCalculating = false;
            IsResultRevealed = HasReadyComparison;
            ShowCelebrateModal = HasReadyComparison;
            UpdateCardPresentationStates();
        }
        catch (OperationCanceledException)
        {
            // Cancelado por nova ação do usuário.
        }
    }

    private void ShowInfoToast(string message)
    {
        _infoToastCts?.Cancel();
        var cts = new CancellationTokenSource();
        _infoToastCts = cts;
        InfoToastMessage = message;

        _ = ClearInfoToastAfterDelayAsync(cts.Token);
    }

    private void RemoveCardWithUndo(int id)
    {
        var card = Cards.FirstOrDefault(c => c.Id == id);
        if (card is null || !card.CanRemove)
        {
            return;
        }

        _session.DismissUndo();
        _infoToastCts?.Cancel();
        InfoToastMessage = string.Empty;

        var backup = _session.Cards.ToList();
        var previousActiveId = ActiveCardId;
        var removedName = card.ShortName;

        IsResultRevealed = false;
        ShowCelebrateModal = false;

        if (!_session.RemoveCard(id))
        {
            return;
        }

        _removeBackup = backup;
        _removeBackupActiveId = previousActiveId;
        ShowRemoveUndoToast($"{removedName} removido");
    }

    private void ShowRemoveUndoToast(string message)
    {
        _removeToastCts?.Cancel();
        var cts = new CancellationTokenSource();
        _removeToastCts = cts;
        RemoveToastMessage = message;

        _ = ClearRemoveUndoToastAfterDelayAsync(cts.Token);
    }

    private async Task ClearRemoveUndoToastAfterDelayAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(RemoveUndoDuration, token);
            if (!token.IsCancellationRequested)
            {
                ClearRemoveUndoState();
            }
        }
        catch (OperationCanceledException)
        {
            // Ignorar.
        }
    }

    private void ClearRemoveUndoState()
    {
        _removeToastCts?.Cancel();
        _removeBackup = null;
        _removeBackupActiveId = null;
        RemoveToastMessage = string.Empty;
        OnPropertyChanged(nameof(TopToastHasUndo));
    }

    private async Task ClearInfoToastAfterDelayAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(InfoToastDuration, token);
            if (!token.IsCancellationRequested)
            {
                InfoToastMessage = string.Empty;
            }
        }
        catch (OperationCanceledException)
        {
            // Ignorar.
        }
    }

    private void SetActiveCard(int cardId, ActiveInputField field)
    {
        ActiveCardId = cardId;
        ActiveField = field;
        UpdateActiveCardBindings();
    }

    private void OnSessionStateChanged(object? sender, EventArgs e) => SyncFromSession();

    private void SyncFromSession()
    {
        var currentType = _session.CurrentType;
        var paperMode = _session.PaperMode == PaperMode.Metro ? PaperMode.Metro : PaperMode.Camada;
        SelectedType = currentType;
        PaperMode = paperMode;
        ThemeMode = _session.ThemeMode;
        UndoVisible = _session.UndoVisible;

        foreach (var option in TypeOptions)
        {
            option.IsSelected = option.Type == currentType;
        }

        var sessionCards = _session.Cards;
        var result = _session.Result;
        var comparisonReady = result?.Ready ?? false;
        HasReadyComparison = comparisonReady;
        CanAdd = _session.CanAdd;

        var byId = Cards.ToDictionary(c => c.Id);
        var desiredIds = new HashSet<int>(sessionCards.Select(c => c.Id));

        for (var i = Cards.Count - 1; i >= 0; i--)
        {
            if (!desiredIds.Contains(Cards[i].Id))
            {
                Cards.RemoveAt(i);
            }
        }

        for (var i = 0; i < sessionCards.Count; i++)
        {
            var card = sessionCards[i];
            var canRemove = _session.CanRemove(i);
            var cardResult = FindCardResult(result, card.Id);

            if (byId.TryGetValue(card.Id, out var existing))
            {
                existing.Index = i;
                existing.CanRemove = canRemove;
                existing.SyncFromModel(card, currentType, cardResult, comparisonReady, paperMode);
                var currentIndex = Cards.IndexOf(existing);
                if (currentIndex != i)
                {
                    Cards.Move(currentIndex, i);
                }
            }
            else
            {
                Cards.Insert(i, new ProductCardViewModel(
                    card.Id,
                    i,
                    canRemove,
                    RemoveCardWithUndo,
                    (id, patch) => _session.UpdateCard(
                        id,
                        priceCents: patch.PriceCents,
                        qty: patch.Qty,
                        unit: patch.Unit,
                        rolls: patch.Rolls,
                        meters: patch.Meters,
                        layers: patch.Layers),
                    currentType,
                    card,
                    cardResult,
                    comparisonReady,
                    paperMode));
            }
        }

        if (Cards.Count > 0 && Cards.All(c => c.Id != ActiveCardId))
        {
            ActiveCardId = Cards[0].Id;
        }

        ComputeSummaryAndHpBars(comparisonReady);
        UpdateCardPresentationStates();
        UpdateActiveCardBindings();
    }

    private void ComputeSummaryAndHpBars(bool comparisonReady)
    {
        var completeCosts = Cards
            .Where(c => c.PrimaryCostValue.HasValue && c.PrimaryCostValue.Value > 0m)
            .OrderBy(c => c.PrimaryCostValue!.Value)
            .ToList();

        if (!comparisonReady || completeCosts.Count < 2)
        {
            _winnerCardId = null;
            WinnerName = string.Empty;
            SaveAmountText = string.Empty;
            SavePctText = string.Empty;
            foreach (var c in Cards)
            {
                c.HpFraction = 1.0;
            }
            return;
        }

        var bestCard = completeCosts[0];
        var worstCard = completeCosts[^1];
        var best = bestCard.PrimaryCostValue!.Value;
        var worst = worstCard.PrimaryCostValue!.Value;

        _winnerCardId = bestCard.Id;
        WinnerName = bestCard.ShortName;

        var suffix = SelectedType switch
        {
            ComparisonType.Peso => "/kg",
            ComparisonType.Liquido => "/L",
            ComparisonType.Unidade => "/un",
            ComparisonType.Papel => "/100 m",
            ComparisonType.Comprimento => "/m",
            _ => string.Empty
        };

        SaveAmountText = $"{CostFormatter.FormatBrl(worst - best)}{suffix}";
        var savePct = worst > 0m ? (worst - best) / worst * 100m : 0m;
        SavePctText = $"{CostFormatter.FormatNumber(savePct, 1)}% mais barato que o mais caro";

        foreach (var c in Cards)
        {
            if (c.PrimaryCostValue.HasValue && c.PrimaryCostValue.Value > 0m)
            {
                var ratio = (double)(best / c.PrimaryCostValue.Value);
                c.HpFraction = Math.Clamp(ratio, 0.08, 1.0);
            }
            else
            {
                c.HpFraction = 1.0;
            }
        }
    }

    private void UpdateCardPresentationStates()
    {
        foreach (var card in Cards)
        {
            card.IsCalculating = IsCalculating;
            card.IsResultRevealed = IsResultRevealed;
            card.IsActiveCard = card.Id == ActiveCardId;
        }
    }

    private void UpdateActiveCardBindings()
    {
        OnPropertyChanged(nameof(ActiveCard));
        OnPropertyChanged(nameof(ActiveIndex));
        OnPropertyChanged(nameof(ActiveLetter));
        OnPropertyChanged(nameof(ActiveRemovable));
        OnPropertyChanged(nameof(ActiveRemoveLabel));
        OnPropertyChanged(nameof(VisorPriceText));
        OnPropertyChanged(nameof(VisorQtyText));
        OnPropertyChanged(nameof(VisorRollsText));
        OnPropertyChanged(nameof(VisorPriceInput));
        OnPropertyChanged(nameof(VisorQtyInput));
        OnPropertyChanged(nameof(VisorQtyUnit));
        OnPropertyChanged(nameof(VisorRollsInput));
        UpdateCardPresentationStates();
        CarouselChanged?.Invoke(this, EventArgs.Empty);
    }

    private static CardResult? FindCardResult(ComparisonResult? result, int cardId)
    {
        if (result?.Cards is null)
        {
            return null;
        }

        for (var i = 0; i < result.Cards.Count; i++)
        {
            if (result.Cards[i].Id == cardId)
            {
                return result.Cards[i];
            }
        }

        return null;
    }
}
