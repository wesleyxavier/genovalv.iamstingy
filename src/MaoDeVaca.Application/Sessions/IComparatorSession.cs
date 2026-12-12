using MaoDeVaca.Domain.Entities;

namespace MaoDeVaca.Application.Sessions;

/// <summary>
/// Gerencia a sessão ativa de comparação e as regras de adição/remoção de cartões.
/// </summary>
public interface IComparatorSession
{
    IReadOnlyList<ProductInput> Cards { get; }
    bool CanAdd { get; }
    event EventHandler? StateChanged;

    void Initialize();
    bool CanRemove(int index);
    bool AddCard();
    bool RemoveCard(int id);
}
