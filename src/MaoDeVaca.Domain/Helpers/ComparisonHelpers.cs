namespace MaoDeVaca.Domain.Helpers;

/// <summary>
/// Regras puras para validar adição e remoção de cartões.
/// </summary>
public static class ComparisonHelpers
{
    public static bool CanAddCard(int currentCount)
        => currentCount >= 0 && currentCount < ComparisonConstants.MaxCards;

    public static bool CanRemoveCard(int currentCount, int index)
        => currentCount > ComparisonConstants.MinCards
           && index >= ComparisonConstants.MinCards
           && index < currentCount;
}
