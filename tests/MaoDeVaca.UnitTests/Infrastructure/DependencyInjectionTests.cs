using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace MaoDeVaca.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_ShouldRegisterRepositoryAndSession()
    {
        var services = new ServiceCollection();

        services.AddInfrastructure();
        using var provider = services.BuildServiceProvider();

        var repository = provider.GetService<IStateRepository>();
        var session = provider.GetService<IComparatorSession>();

        Assert.NotNull(repository);
        Assert.NotNull(session);
        Assert.Equal(2, session.Cards.Count);
    }
}
