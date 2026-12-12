namespace MaoDeVaca.Domain.Entities;

/// <summary>
/// Dados de entrada de um produto em comparação.
/// </summary>
public sealed record ProductInput
{
    public int Id { get; init; }
    public string? CustomName { get; init; }
    public int PriceCents { get; init; }
    public string Qty { get; init; } = string.Empty;
    public string Unit { get; init; } = "g";
    public string Rolls { get; init; } = string.Empty;
    public string Meters { get; init; } = string.Empty;
    public int Layers { get; init; } = 1;
}
