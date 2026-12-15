using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Application.Sessions;

/// <summary>
/// Gerencia a sessão ativa de comparação, o tipo selecionado e os cartões.
/// </summary>
public interface IComparatorSession
{
    ComparisonType CurrentType { get; }
    PaperMode PaperMode { get; }
    AppThemeMode ThemeMode { get; }
    IReadOnlyList<ProductInput> Cards { get; }
    ComparisonResult Result { get; }
    bool CanAdd { get; }
    bool UndoVisible { get; }
    event EventHandler? StateChanged;

    void Initialize();
    bool CanRemove(int index);
    bool AddCard();
    bool RemoveCard(int id);
    bool RemoveIncompleteCards();
    void SetType(ComparisonType type);
    void SetPaperMode(PaperMode mode);
    void ToggleTheme();
    void SetThemeMode(AppThemeMode mode);
    void ClearAll();
    void UndoClear();
    void DismissUndo();
    void RestoreCards(IReadOnlyList<ProductInput> cards);
    void UpdateCard(
        int id,
        int? priceCents = null,
        string? qty = null,
        string? unit = null,
        string? rolls = null,
        string? meters = null,
        int? layers = null);
}
