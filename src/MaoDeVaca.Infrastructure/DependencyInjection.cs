using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Infrastructure.Persistence;
using MaoDeVaca.Infrastructure.Timers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MaoDeVaca.Infrastructure;

/// <summary>
/// Registra serviços de infraestrutura e sessão no container de DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IStateRepository>(_ => new InMemoryStateRepository());
        services.TryAddSingleton<IUndoTimer, SystemUndoTimer>();
        services.TryAddSingleton<IComparatorSession>(
            sp => new ComparatorSession(
                sp.GetRequiredService<IStateRepository>(),
                sp.GetRequiredService<IUndoTimer>()));
        return services;
    }
}
