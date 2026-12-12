using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain.Enums;
using MaoDeVaca.Infrastructure;
using MaoDeVaca.Infrastructure.Persistence;
using MaoDeVaca.Infrastructure.Timers;
using Microsoft.Extensions.DependencyInjection;

namespace MaoDeVaca.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_WithoutPath_ShouldRegisterInMemoryRepositoryTimerAndSession()
    {
        var services = new ServiceCollection();

        services.AddInfrastructure();
        using var provider = services.BuildServiceProvider();

        var repository = provider.GetService<IStateRepository>();
        var undoTimer = provider.GetService<IUndoTimer>();
        var session = provider.GetService<IComparatorSession>();

        Assert.IsType<InMemoryStateRepository>(repository);
        Assert.IsType<SystemUndoTimer>(undoTimer);
        Assert.NotNull(session);
        Assert.Equal(2, session.Cards.Count);
    }

    [Fact]
    public void AddInfrastructure_WithSqlitePath_ShouldRegisterSqliteStateRepository()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "maodevaca-di-tests", Guid.NewGuid().ToString("N"));
        var dbPath = Path.Combine(tempDir, "maodevaca.db3");
        try
        {
            var services = new ServiceCollection();
            services.AddInfrastructure(dbPath);
            using var provider = services.BuildServiceProvider();

            var repository = provider.GetService<IStateRepository>();
            var session = provider.GetService<IComparatorSession>();

            Assert.IsType<SqliteStateRepository>(repository);
            Assert.NotNull(session);
            Assert.True(File.Exists(dbPath));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public void InMemoryStateRepository_ShouldPersistPaperMode()
    {
        var repo = new InMemoryStateRepository();

        Assert.Equal(PaperMode.Camada, repo.LoadPaperMode());

        repo.SavePaperMode(PaperMode.Metro);

        Assert.Equal(PaperMode.Metro, repo.LoadPaperMode());
    }
}
