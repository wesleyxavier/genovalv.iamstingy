using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain.Entities;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Infrastructure.Persistence;
using SQLite;

namespace MaoDeVaca.UnitTests.Infrastructure;

public sealed class SqliteStateRepositoryTests : IDisposable
{
    private readonly string _tempDir;

    public SqliteStateRepositoryTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "maodevaca-sqlite-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    private string CreateDbPath(string name = "state.db3")
        => Path.Combine(_tempDir, name);

    [Fact]
    public void BundledSqlite_ShouldIncludeCve20256965Fix()
    {
        using var connection = new SQLiteConnection(CreateDbPath());

        var version = new Version(connection.ExecuteScalar<string>("select sqlite_version()"));

        Assert.True(version >= new Version(3, 50, 2), $"SQLite {version} é vulnerável a CVE-2025-6965.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidPath_ShouldThrow(string? path)
    {
        Assert.ThrowsAny<ArgumentException>(() => new SqliteStateRepository(path!));
    }

    [Fact]
    public void FreshDatabase_ShouldReturnDefaults()
    {
        var dbPath = CreateDbPath("nested/folder/maodevaca.db3");
        using var repo = new SqliteStateRepository(dbPath);

        Assert.True(File.Exists(dbPath));
        Assert.Empty(repo.LoadCards());
        Assert.Equal(ComparisonType.Peso, repo.LoadComparisonType());
        Assert.Equal(PaperMode.Camada, repo.LoadPaperMode());
        Assert.Equal(AppThemeMode.MvpLaranja, repo.LoadThemeMode());
    }

    [Fact]
    public void SaveAndReload_AcrossNewRepositoryInstance_ShouldPersistAllState()
    {
        var dbPath = CreateDbPath();
        var cards = new List<ProductInput>
        {
            new() { Id = 10, CustomName = "Marca A", PriceCents = 590, Qty = "2", Unit = "L", Rolls = "", Meters = "", Layers = 1 },
            new() { Id = 12, CustomName = null, PriceCents = 1590, Qty = "", Unit = "m", Rolls = "4", Meters = "60", Layers = 2 }
        };

        using (var writer = new SqliteStateRepository(dbPath))
        {
            writer.SaveComparisonType(ComparisonType.Liquido);
            writer.SavePaperMode(PaperMode.Metro);
            writer.SaveThemeMode(AppThemeMode.Vivo);
            writer.SaveCards(cards);
        }

        using var reader = new SqliteStateRepository(dbPath);

        Assert.Equal(ComparisonType.Liquido, reader.LoadComparisonType());
        Assert.Equal(PaperMode.Metro, reader.LoadPaperMode());
        Assert.Equal(AppThemeMode.MvpLaranja, reader.LoadThemeMode());

        var reloaded = reader.LoadCards();
        Assert.Equal(2, reloaded.Count);
        Assert.Equal(10, reloaded[0].Id);
        Assert.Equal("Marca A", reloaded[0].CustomName);
        Assert.Equal(590, reloaded[0].PriceCents);
        Assert.Equal("2", reloaded[0].Qty);
        Assert.Equal("L", reloaded[0].Unit);
        Assert.Equal(1, reloaded[0].Layers);

        Assert.Equal(12, reloaded[1].Id);
        Assert.Null(reloaded[1].CustomName);
        Assert.Equal(1590, reloaded[1].PriceCents);
        Assert.Equal("4", reloaded[1].Rolls);
        Assert.Equal("60", reloaded[1].Meters);
        Assert.Equal(2, reloaded[1].Layers);
    }

    [Fact]
    public void SaveSettingsIndividually_ShouldNotOverwriteOtherSettings()
    {
        var dbPath = CreateDbPath();
        using var repo = new SqliteStateRepository(dbPath);

        repo.SaveComparisonType(ComparisonType.Papel);
        repo.SavePaperMode(PaperMode.Metro);
        repo.SaveThemeMode(AppThemeMode.Terracota);
        repo.SaveComparisonType(ComparisonType.Comprimento);

        Assert.Equal(ComparisonType.Comprimento, repo.LoadComparisonType());
        Assert.Equal(PaperMode.Metro, repo.LoadPaperMode());
        Assert.Equal(AppThemeMode.MvpLaranja, repo.LoadThemeMode());
    }

    [Fact]
    public void SaveCards_Twice_ShouldReplacePreviousRowsWithoutLeftovers()
    {
        var dbPath = CreateDbPath();
        using var repo = new SqliteStateRepository(dbPath);

        repo.SaveCards(
        [
            new ProductInput { Id = 1, PriceCents = 100, Qty = "1", Unit = "g" },
            new ProductInput { Id = 2, PriceCents = 200, Qty = "2", Unit = "g" },
            new ProductInput { Id = 3, PriceCents = 300, Qty = "3", Unit = "g" }
        ]);

        repo.SaveCards(
        [
            new ProductInput { Id = 9, PriceCents = 999, Qty = "500", Unit = "ml" }
        ]);

        var loaded = repo.LoadCards();
        Assert.Single(loaded);
        Assert.Equal(9, loaded[0].Id);
        Assert.Equal(999, loaded[0].PriceCents);
        Assert.Equal("500", loaded[0].Qty);
        Assert.Equal("ml", loaded[0].Unit);
    }

    [Fact]
    public void LoadMethods_WithCorruptedRawSqliteValues_ShouldSanitizeSafely()
    {
        var dbPath = CreateDbPath();
        using (var repo = new SqliteStateRepository(dbPath))
        {
            // Ensure schema is created first.
            repo.SaveComparisonType(ComparisonType.Peso);
        }

        using (var raw = new SQLiteConnection(dbPath))
        {
            raw.Execute("UPDATE app_settings SET ComparisonType = 999, PaperMode = 888, ThemeMode = 777 WHERE Id = 1");
            raw.Execute(
                "INSERT INTO product_cards (OrderIndex, CardId, PriceCents, Qty, Unit, Rolls, Meters, Layers) VALUES (0, 5, -500, NULL, NULL, NULL, NULL, 9)");
        }

        using var reader = new SqliteStateRepository(dbPath);

        Assert.Equal(ComparisonType.Peso, reader.LoadComparisonType());
        Assert.Equal(PaperMode.Camada, reader.LoadPaperMode());
        Assert.Equal(AppThemeMode.MvpLaranja, reader.LoadThemeMode());

        var cards = reader.LoadCards();
        Assert.Single(cards);
        Assert.Equal(5, cards[0].Id);
        Assert.Equal(0, cards[0].PriceCents);
        Assert.Equal(string.Empty, cards[0].Qty);
        Assert.Equal(string.Empty, cards[0].Rolls);
        Assert.Equal(string.Empty, cards[0].Meters);
        Assert.Equal(1, cards[0].Layers);
    }

    [Fact]
    public void Operations_AfterDispose_ShouldThrowObjectDisposedException()
    {
        var dbPath = CreateDbPath();
        var repo = new SqliteStateRepository(dbPath);
        repo.Dispose();

        Assert.Throws<ObjectDisposedException>(() => repo.LoadCards());
        Assert.Throws<ObjectDisposedException>(() => repo.SaveThemeMode(AppThemeMode.Dark));
    }

    [Fact]
    public void ComparatorSession_WithSqliteRepository_ShouldPersistAndRestoreFullSessionAcrossRestart()
    {
        var dbPath = CreateDbPath("session_restart.db3");

        using (var repo1 = new SqliteStateRepository(dbPath))
        {
            var session1 = new ComparatorSession(repo1);
            session1.SetType(ComparisonType.Liquido);
            session1.UpdateCard(session1.Cards[0].Id, priceCents: 590, qty: "2", unit: "L");
            session1.UpdateCard(session1.Cards[1].Id, priceCents: 350, qty: "1000", unit: "ml");
            session1.ToggleTheme();
        }

        using var repo2 = new SqliteStateRepository(dbPath);
        var session2 = new ComparatorSession(repo2);

        Assert.Equal(ComparisonType.Liquido, session2.CurrentType);
        Assert.Equal(AppThemeMode.MvpLaranja, session2.ThemeMode);
        Assert.Equal(2, session2.Cards.Count);
        Assert.Equal(590, session2.Cards[0].PriceCents);
        Assert.Equal("2", session2.Cards[0].Qty);
        Assert.Equal("L", session2.Cards[0].Unit);
        Assert.True(session2.Result.Ready);
        Assert.Equal(CardStatus.Winner, session2.Result.Cards[0].Status);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
