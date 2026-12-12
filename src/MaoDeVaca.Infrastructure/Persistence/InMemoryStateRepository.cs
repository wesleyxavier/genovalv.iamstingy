using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Infrastructure.Persistence;

/// <summary>
/// Repositório em memória temporário até a introdução do SQLite na change UC06.
/// </summary>
public sealed class InMemoryStateRepository : IStateRepository
{
    private List<ProductInput> _cards = [];
    private ComparisonType _comparisonType = ComparisonType.Weight;
    private AppThemeMode _themeMode = AppThemeMode.System;

    public IReadOnlyList<ProductInput> LoadCards() => _cards.ToList().AsReadOnly();

    public void SaveCards(IReadOnlyList<ProductInput> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        _cards = [.. cards];
    }

    public ComparisonType LoadComparisonType() => _comparisonType;

    public void SaveComparisonType(ComparisonType comparisonType) => _comparisonType = comparisonType;

    public AppThemeMode LoadThemeMode() => _themeMode;

    public void SaveThemeMode(AppThemeMode themeMode) => _themeMode = themeMode;
}
