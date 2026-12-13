using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.Domain;

/// <summary>
/// Opção de unidade de medida associada a um tipo de comparação.
/// </summary>
public sealed record UnitOption(string Value, string Label);

/// <summary>
/// Metadados de exibição e unidade padrão de um tipo de comparação.
/// </summary>
public sealed record ComparisonTypeMetadata(
    ComparisonType Type,
    string Label,
    IReadOnlyList<UnitOption> Units,
    string DefaultUnit);

/// <summary>
/// Catálogo único dos tipos de comparação suportados em ordem fixa.
/// </summary>
public static class ComparisonTypeCatalog
{
    private static readonly IReadOnlyList<ComparisonTypeMetadata> Entries =
    [
        new(
            ComparisonType.Peso,
            "Peso",
            [new UnitOption("g", "g"), new UnitOption("kg", "kg")],
            "g"),
        new(
            ComparisonType.Liquido,
            "Líquido",
            [new UnitOption("ml", "ml"), new UnitOption("L", "L")],
            "ml"),
        new(
            ComparisonType.Unidade,
            "Unidade",
            [new UnitOption("un", "un"), new UnitOption("dúzia", "dúzia")],
            "un"),
        new(
            ComparisonType.Papel,
            "Papel",
            [],
            "m"),
        new(
            ComparisonType.Comprimento,
            "Compr.",
            [new UnitOption("cm", "cm"), new UnitOption("m", "m")],
            "m")
    ];

    private static readonly Dictionary<ComparisonType, ComparisonTypeMetadata> ByType =
        Entries.ToDictionary(entry => entry.Type);

    public static IReadOnlyList<ComparisonTypeMetadata> All => Entries;

    public static ComparisonTypeMetadata Get(ComparisonType type)
    {
        if (!ByType.TryGetValue(type, out var metadata))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Tipo de comparação inválido.");
        }

        return metadata;
    }
}
