using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Infrastructure;
using MaoDeVaca.Presentation.ViewModels;
using Microsoft.Extensions.Logging;

namespace MaoDeVaca.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddInfrastructure();
        builder.Services.AddSingleton(
            sp => new ComparatorViewModel(sp.GetRequiredService<IComparatorSession>()));
        builder.Services.AddSingleton(
            sp => new MainPage(sp.GetRequiredService<ComparatorViewModel>()));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
