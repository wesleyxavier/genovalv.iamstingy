using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Infrastructure;
using MaoDeVaca.Infrastructure.Timers;
using Microsoft.Extensions.DependencyInjection;

namespace MaoDeVaca.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_ShouldRegisterRepositoryTimerAndSession()
    {
        var services = new ServiceCollection();

        services.AddInfrastructure();
        using var provider = services.BuildServiceProvider();

        var repository = provider.GetService<IStateRepository>();
        var undoTimer = provider.GetService<IUndoTimer>();
        var session = provider.GetService<IComparatorSession>();

        Assert.NotNull(repository);
        Assert.IsType<SystemUndoTimer>(undoTimer);
        Assert.NotNull(session);
        Assert.Equal(2, session.Cards.Count);
    }
}
