namespace MaoDeVaca.Domain;

/// <summary>
/// Regras numéricas fixas de comparação do domínio.
/// </summary>
public static class ComparisonConstants
{
    public const int MinCards = 2;
    public const int MaxCards = 20;
    public const decimal TieThresholdPct = 1m;
}
