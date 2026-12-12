namespace MaoDeVaca.Domain.Entities;

/// <summary>
/// Dados de entrada de um produto em comparação.
/// </summary>
public sealed record ProductInput
{
    public int Id { get; init; }
    public string? CustomName { get; init; }
    public decimal? Price { get; init; }
    public decimal? Quantity { get; init; }
    public string? Unit { get; init; }
    public int? Rolls { get; init; }
    public decimal? MetersPerRoll { get; init; }
    public int? Layers { get; init; }
}
