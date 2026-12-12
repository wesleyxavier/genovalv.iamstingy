using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaoDeVaca.Application.Sessions;

namespace MaoDeVaca.Presentation.ViewModels;

/// <summary>
/// ViewModel principal da tela de comparação de produtos (UC01).
/// </summary>
public sealed partial class ComparatorViewModel : ObservableObject
{
    private readonly IComparatorSession _session;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCardCommand))]
    private bool _canAdd;

    public ComparatorViewModel(IComparatorSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        _session.StateChanged += OnSessionStateChanged;
        SyncFromSession();
    }

    public string BrandTitle => "Mão de Vaca";

    public ObservableCollection<ProductCardViewModel> Cards { get; } = [];

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void AddCard() => _session.AddCard();

    private void OnSessionStateChanged(object? sender, EventArgs e) => SyncFromSession();

    private void SyncFromSession()
    {
        var sessionCards = _session.Cards;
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

            if (byId.TryGetValue(card.Id, out var existing))
            {
                existing.Index = i;
                existing.CanRemove = canRemove;
                var currentIndex = Cards.IndexOf(existing);
                if (currentIndex != i)
                {
                    Cards.Move(currentIndex, i);
                }
            }
            else
            {
                Cards.Insert(i, new ProductCardViewModel(card.Id, i, canRemove, id => _session.RemoveCard(id)));
            }
        }
    }
}
