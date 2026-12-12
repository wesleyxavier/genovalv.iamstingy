using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Application.Abstractions;

/// <summary>
/// Porta de persistência do estado atual da comparação.
/// </summary>
public interface IStateRepository
{
    IReadOnlyList<ProductInput> LoadCards();
    void SaveCards(IReadOnlyList<ProductInput> cards);
    ComparisonType LoadComparisonType();
    void SaveComparisonType(ComparisonType comparisonType);
    PaperMode LoadPaperMode();
    void SavePaperMode(PaperMode paperMode);
    AppThemeMode LoadThemeMode();
    void SaveThemeMode(AppThemeMode themeMode);
}
