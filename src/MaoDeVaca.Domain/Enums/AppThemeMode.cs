namespace MaoDeVaca.Domain.Enums;

/// <summary>
/// Preferência de tema visual do aplicativo.
/// Valores legados (0, 1, 2) são mapeados para Lavanda.
/// </summary>
public enum AppThemeMode
{
    System = 0,
    Light = 1,
    Dark = 2,
    Lavanda = 10,
    LavandaLaranja = 11,
    Vivo = 12,
    Terracota = 13
}
