using System.Diagnostics.CodeAnalysis;
using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using SQLite;

namespace MaoDeVaca.Infrastructure.Persistence;

/// <summary>
/// Repositório SQLite offline-first usando sqlite-net-pcl com suporte a Native AOT/linker.
/// </summary>
public sealed class SqliteStateRepository : IStateRepository, IDisposable
{
    private const int SettingsRowId = 1;
    private readonly object _syncLock = new();
    private readonly SQLiteConnection _connection;
    private bool _disposed;

    public SqliteStateRepository(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("O caminho do banco SQLite não pode ser vazio.", nameof(databasePath));
        }

        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connection = new SQLiteConnection(databasePath);
        _connection.CreateTable<AppSettingsRecord>();
        _connection.CreateTable<ProductCardRecord>();
    }

    public IReadOnlyList<ProductInput> LoadCards()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            return _connection.Table<ProductCardRecord>()
                .OrderBy(record => record.OrderIndex)
                .Select(record => new ProductInput
                {
                    Id = record.CardId,
                    CustomName = record.CustomName,
                    PriceCents = Math.Max(0, record.PriceCents),
                    Qty = record.Qty ?? string.Empty,
                    Unit = record.Unit ?? string.Empty,
                    Rolls = record.Rolls ?? string.Empty,
                    Meters = record.Meters ?? string.Empty,
                    Layers = record.Layers == 2 ? 2 : 1
                })
                .ToList()
                .AsReadOnly();
        }
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2026:RequiresUnreferencedCode",
        Justification = "ProductCardRecord possui DynamicallyAccessedMembers(All) e seu tipo em runtime é conhecido estaticamente.")]
    public void SaveCards(IReadOnlyList<ProductInput> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);

        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            _connection.RunInTransaction(() =>
            {
                _connection.DeleteAll<ProductCardRecord>();

                for (var index = 0; index < cards.Count; index++)
                {
                    var card = cards[index];
                    _connection.Insert(new ProductCardRecord
                    {
                        OrderIndex = index,
                        CardId = card.Id,
                        CustomName = card.CustomName,
                        PriceCents = Math.Max(0, card.PriceCents),
                        Qty = card.Qty ?? string.Empty,
                        Unit = card.Unit ?? string.Empty,
                        Rolls = card.Rolls ?? string.Empty,
                        Meters = card.Meters ?? string.Empty,
                        Layers = card.Layers == 2 ? 2 : 1
                    });
                }
            });
        }
    }

    public ComparisonType LoadComparisonType()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var settings = _connection.Find<AppSettingsRecord>(SettingsRowId);
            if (settings is null)
            {
                return ComparisonType.Peso;
            }

            var value = (ComparisonType)settings.ComparisonType;
            return Enum.IsDefined(value) ? value : ComparisonType.Peso;
        }
    }

    public void SaveComparisonType(ComparisonType comparisonType)
    {
        var normalized = Enum.IsDefined(comparisonType) ? comparisonType : ComparisonType.Peso;
        UpdateSettings(settings => settings.ComparisonType = (int)normalized);
    }

    public PaperMode LoadPaperMode()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var settings = _connection.Find<AppSettingsRecord>(SettingsRowId);
            if (settings is null)
            {
                return PaperMode.Camada;
            }

            return (PaperMode)settings.PaperMode == PaperMode.Metro
                ? PaperMode.Metro
                : PaperMode.Camada;
        }
    }

    public void SavePaperMode(PaperMode paperMode)
    {
        var normalized = paperMode == PaperMode.Metro ? PaperMode.Metro : PaperMode.Camada;
        UpdateSettings(settings => settings.PaperMode = (int)normalized);
    }

    public AppThemeMode LoadThemeMode()
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var settings = _connection.Find<AppSettingsRecord>(SettingsRowId);
            if (settings is null)
            {
                return AppThemeMode.Lavanda;
            }

            var value = (AppThemeMode)settings.ThemeMode;
            return value is AppThemeMode.Lavanda or AppThemeMode.LavandaLaranja or AppThemeMode.Vivo or AppThemeMode.Terracota
                ? value
                : AppThemeMode.Lavanda;
        }
    }

    public void SaveThemeMode(AppThemeMode themeMode)
    {
        var normalized = themeMode is AppThemeMode.Lavanda or AppThemeMode.LavandaLaranja or AppThemeMode.Vivo or AppThemeMode.Terracota
            ? themeMode
            : AppThemeMode.Lavanda;
        UpdateSettings(settings => settings.ThemeMode = (int)normalized);
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _connection.Close();
            _connection.Dispose();
        }
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2026:RequiresUnreferencedCode",
        Justification = "AppSettingsRecord possui DynamicallyAccessedMembers(All) e seu tipo em runtime é conhecido estaticamente.")]
    private void UpdateSettings(Action<AppSettingsRecord> mutate)
    {
        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var settings = _connection.Find<AppSettingsRecord>(SettingsRowId) ?? new AppSettingsRecord
            {
                Id = SettingsRowId
            };

            mutate(settings);
            _connection.InsertOrReplace(settings);
        }
    }

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    [Table("app_settings")]
    internal sealed class AppSettingsRecord
    {
        [PrimaryKey]
        public int Id { get; set; } = SettingsRowId;
        public int ComparisonType { get; set; } = (int)Domain.Enums.ComparisonType.Peso;
        public int PaperMode { get; set; } = (int)Domain.Enums.PaperMode.Camada;
        public int ThemeMode { get; set; } = (int)AppThemeMode.Light;
    }

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    [Table("product_cards")]
    internal sealed class ProductCardRecord
    {
        [PrimaryKey]
        public int OrderIndex { get; set; }
        public int CardId { get; set; }
        public string? CustomName { get; set; }
        public int PriceCents { get; set; }
        public string Qty { get; set; } = string.Empty;
        public string Unit { get; set; } = "g";
        public string Rolls { get; set; } = string.Empty;
        public string Meters { get; set; } = string.Empty;
        public int Layers { get; set; } = 1;
    }
}
