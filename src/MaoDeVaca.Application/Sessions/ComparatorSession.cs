using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Helpers;

namespace MaoDeVaca.Application.Sessions;

/// <summary>
/// Implementação da sessão de comparação garantindo de 2 a 20 cartões.
/// </summary>
public sealed class ComparatorSession : IComparatorSession
{
    private readonly IStateRepository _stateRepository;
    private readonly List<ProductInput> _cards = [];
    private int _nextId = 1;

    public ComparatorSession(IStateRepository stateRepository)
    {
        ArgumentNullException.ThrowIfNull(stateRepository);
        _stateRepository = stateRepository;
        Initialize();
    }

    public IReadOnlyList<ProductInput> Cards => _cards.AsReadOnly();

    public bool CanAdd => ComparisonHelpers.CanAddCard(_cards.Count);

    public event EventHandler? StateChanged;

    public void Initialize()
    {
        _cards.Clear();
        var loaded = _stateRepository.LoadCards();

        if (loaded.Count >= ComparisonConstants.MinCards)
        {
            foreach (var card in loaded.Take(ComparisonConstants.MaxCards))
            {
                _cards.Add(card);
            }

            _nextId = _cards.Max(c => c.Id) + 1;
        }
        else
        {
            _nextId = 1;
            for (var i = 0; i < ComparisonConstants.MinCards; i++)
            {
                _cards.Add(new ProductInput { Id = _nextId++ });
            }

            _stateRepository.SaveCards(_cards.AsReadOnly());
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool CanRemove(int index)
        => ComparisonHelpers.CanRemoveCard(_cards.Count, index);

    public bool AddCard()
    {
        if (!CanAdd)
        {
            return false;
        }

        _cards.Add(new ProductInput { Id = _nextId++ });
        _stateRepository.SaveCards(_cards.AsReadOnly());
        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public bool RemoveCard(int id)
    {
        var index = _cards.FindIndex(card => card.Id == id);
        if (!ComparisonHelpers.CanRemoveCard(_cards.Count, index))
        {
            return false;
        }

        _cards.RemoveAt(index);
        _stateRepository.SaveCards(_cards.AsReadOnly());
        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }
}
