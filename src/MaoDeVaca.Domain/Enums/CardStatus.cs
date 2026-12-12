namespace MaoDeVaca.Domain.Enums;

/// <summary>
/// Estado visual e de cálculo de um cartão de produto.
/// </summary>
public enum CardStatus
{
    Incomplete = 0,
    Valid = 1,
    Winner = 2,
    Tied = 3,
    Invalid = 4,
    Pending = 5,
    Tie = 6,
    Worse = 7
}
