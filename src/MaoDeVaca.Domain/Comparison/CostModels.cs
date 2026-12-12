using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Domain.Comparison;

/// <summary>
/// Linha de custo formatável com valor decimal exato e sufixo de unidade.
/// </summary>
public sealed record CostLine(decimal Value, string Suffix);

/// <summary>
/// Custo normalizado de um produto com linha primária (ranking) e secundária opcional (exibição).
/// </summary>
public sealed record Cost(CostLine Primary, CostLine? Secondary);

/// <summary>
/// Resultado calculado para um cartão individual mantendo seu identificador original.
/// </summary>
public sealed record CardResult(
    int Id,
    CardStatus Status,
    int? Position,
    Cost? Cost,
    decimal? DiffPct);

/// <summary>
/// Resultado consolidado da comparação entre todos os cartões da sessão.
/// </summary>
public sealed record ComparisonResult(
    bool Ready,
    int CompleteCount,
    IReadOnlyList<CardResult> Cards);

/// <summary>
/// Opções de cálculo aplicadas pelas regras de custo.
/// </summary>
public sealed record RuleOptions(PaperMode PaperMode = PaperMode.Camada);
