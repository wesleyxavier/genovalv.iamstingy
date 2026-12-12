using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Domain;
using MaoDeVaca.Domain.Comparison;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Domain.Helpers;

namespace MaoDeVaca.Application.Sessions;

/// <summary>
/// Implementação da sessão de comparação garantindo de 2 a 20 cartões e regras de troca de tipo.
/// </summary>
public sealed class ComparatorSession : IComparatorSession
{
    private static readonly TimeSpan UndoWindow = TimeSpan.FromSeconds(5);

    private readonly IStateRepository _stateRepository;
    private readonly IUndoTimer? _undoTimer;
    private readonly List<ProductInput> _cards = [];
    private ClearSnapshot? _snapshot;
    private int _nextId = 1;

    public ComparatorSession(IStateRepository stateRepository, IUndoTimer? undoTimer = null)
    {
        ArgumentNullException.ThrowIfNull(stateRepository);
        _stateRepository = stateRepository;
        _undoTimer = undoTimer;
        Initialize();
    }

    public ComparisonType CurrentType { get; private set; } = ComparisonType.Peso;

    public PaperMode PaperMode { get; private set; } = PaperMode.Camada;

    public IReadOnlyList<ProductInput> Cards => _cards.AsReadOnly();

    public ComparisonResult Result { get; private set; } = new(false, 0, []);

    public bool CanAdd => ComparisonHelpers.CanAddCard(_cards.Count);

    public bool UndoVisible { get; private set; }

    public event EventHandler? StateChanged;

    public void Initialize()
    {
        _undoTimer?.Cancel();
        _snapshot = null;
        UndoVisible = false;
        _cards.Clear();
        CurrentType = _stateRepository.LoadComparisonType();
        var defaultUnit = ComparisonTypeCatalog.Get(CurrentType).DefaultUnit;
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
                _cards.Add(CreateEmptyCard(_nextId++, defaultUnit));
            }

            _stateRepository.SaveCards([.. _cards]);
        }

        RecalculateAndNotify();
    }

    public bool CanRemove(int index)
        => ComparisonHelpers.CanRemoveCard(_cards.Count, index);

    public bool AddCard()
    {
        if (!CanAdd)
        {
            return false;
        }

        var defaultUnit = ComparisonTypeCatalog.Get(CurrentType).DefaultUnit;
        _cards.Add(CreateEmptyCard(_nextId++, defaultUnit));
        _stateRepository.SaveCards([.. _cards]);
        RecalculateAndNotify();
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
        _stateRepository.SaveCards([.. _cards]);
        RecalculateAndNotify();
        return true;
    }

    public void SetType(ComparisonType type)
    {
        if (type == CurrentType)
        {
            return;
        }

        var metadata = ComparisonTypeCatalog.Get(type);
        CurrentType = type;

        for (var i = 0; i < _cards.Count; i++)
        {
            _cards[i] = _cards[i] with
            {
                Qty = string.Empty,
                Rolls = string.Empty,
                Meters = string.Empty,
                Unit = metadata.DefaultUnit,
                Layers = 1
            };
        }

        _stateRepository.SaveComparisonType(CurrentType);
        _stateRepository.SaveCards([.. _cards]);
        RecalculateAndNotify();
    }

    public void SetPaperMode(PaperMode mode)
    {
        var normalized = mode == PaperMode.Metro ? PaperMode.Metro : PaperMode.Camada;
        if (normalized == PaperMode)
        {
            return;
        }

        PaperMode = normalized;
        RecalculateAndNotify();
    }

    public void UpdateCard(
        int id,
        int? priceCents = null,
        string? qty = null,
        string? unit = null,
        string? rolls = null,
        string? meters = null,
        int? layers = null)
    {
        var index = _cards.FindIndex(card => card.Id == id);
        if (index < 0)
        {
            return;
        }

        var existing = _cards[index];
        var updated = existing with
        {
            PriceCents = priceCents.HasValue ? Math.Max(0, priceCents.Value) : existing.PriceCents,
            Qty = qty ?? existing.Qty,
            Unit = unit ?? existing.Unit,
            Rolls = rolls ?? existing.Rolls,
            Meters = meters ?? existing.Meters,
            Layers = layers ?? existing.Layers
        };

        if (updated == existing)
        {
            return;
        }

        _cards[index] = updated;
        _stateRepository.SaveCards([.. _cards]);
        RecalculateAndNotify();
    }

    public void ClearAll()
    {
        _undoTimer?.Cancel();
        _snapshot = new ClearSnapshot(CurrentType, PaperMode, [.. _cards], _nextId);

        var defaultUnit = ComparisonTypeCatalog.Get(CurrentType).DefaultUnit;
        _cards.Clear();
        _nextId = 1;
        for (var i = 0; i < ComparisonConstants.MinCards; i++)
        {
            _cards.Add(CreateEmptyCard(_nextId++, defaultUnit));
        }

        UndoVisible = true;
        _stateRepository.SaveCards([.. _cards]);
        RecalculateAndNotify();
        _undoTimer?.Schedule(UndoWindow, DismissUndo);
    }

    public void UndoClear()
    {
        if (_snapshot is null)
        {
            return;
        }

        var snapshot = _snapshot;
        CurrentType = snapshot.Type;
        PaperMode = snapshot.PaperMode;
        _cards.Clear();
        _cards.AddRange(snapshot.Cards);
        _nextId = snapshot.NextId;

        _stateRepository.SaveComparisonType(CurrentType);
        _stateRepository.SaveCards([.. _cards]);
        Result = ComparisonEngine.Compare(CurrentType, _cards, new RuleOptions(PaperMode));
        DismissUndo();
    }

    public void DismissUndo()
    {
        _undoTimer?.Cancel();
        var hadState = UndoVisible || _snapshot is not null;
        _snapshot = null;
        UndoVisible = false;
        if (hadState)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void RecalculateAndNotify()
    {
        Result = ComparisonEngine.Compare(CurrentType, _cards, new RuleOptions(PaperMode));
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    private static ProductInput CreateEmptyCard(int id, string defaultUnit)
        => new()
        {
            Id = id,
            Unit = defaultUnit,
            Layers = 1
        };

    private sealed record ClearSnapshot(
        ComparisonType Type,
        PaperMode PaperMode,
        IReadOnlyList<ProductInput> Cards,
        int NextId);
}
