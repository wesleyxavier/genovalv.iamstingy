using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// ViewModel principal da tela de comparação de produtos.
/// </summary>
public sealed partial class ComparatorViewModel : ObservableObject
{
    private readonly IComparatorSession _session;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCardCommand))]
    private bool _canAdd;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPaperModeVisible))]
    private ComparisonType _selectedType;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCamadaMode))]
    [NotifyPropertyChangedFor(nameof(IsMetroMode))]
    private PaperMode _paperMode = PaperMode.Camada;

    [ObservableProperty]
    private bool _undoVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDarkTheme))]
    [NotifyPropertyChangedFor(nameof(ThemeButtonText))]
    [NotifyPropertyChangedFor(nameof(ThemeAccessibilityLabel))]
    [NotifyPropertyChangedFor(nameof(ThemeToggleAccessibilityLabel))]
    private AppThemeMode _themeMode = AppThemeMode.Light;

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

    public string ThemeButtonText => IsDarkTheme ? "Claro" : "Escuro";

    public string ThemeAccessibilityLabel => IsDarkTheme ? "Ativar tema claro" : "Ativar tema escuro";

    public string ThemeToggleAccessibilityLabel => ThemeAccessibilityLabel;

    public ObservableCollection<ComparisonTypeOptionViewModel> TypeOptions { get; } = [];

    public ObservableCollection<ProductCardViewModel> Cards { get; } = [];

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void AddCard() => _session.AddCard();

    [RelayCommand]
    private void SelectType(ComparisonType type) => _session.SetType(type);

    [RelayCommand]
    private void SetPaperMode(PaperMode mode) => _session.SetPaperMode(mode);

    [RelayCommand]
    private void SetCamadaMode() => _session.SetPaperMode(PaperMode.Camada);

    [RelayCommand]
    private void SetMetroMode() => _session.SetPaperMode(PaperMode.Metro);

    [RelayCommand]
    private void ClearAll() => _session.ClearAll();

    [RelayCommand]
    private void UndoClear() => _session.UndoClear();

    [RelayCommand]
    private void ToggleTheme() => _session.ToggleTheme();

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
                    id => _session.RemoveCard(id),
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
