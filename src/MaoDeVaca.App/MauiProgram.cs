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
                fonts.AddFont("Baloo2.ttf", "Baloo2");
                fonts.AddFont("Nunito.ttf", "Nunito");
            });

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "maodevaca.db3");
        builder.Services.AddInfrastructure(databasePath);
        builder.Services.AddSingleton(
            sp => new ComparatorViewModel(sp.GetRequiredService<IComparatorSession>()));
        builder.Services.AddSingleton(
            sp => new MainPage(sp.GetRequiredService<ComparatorViewModel>()));

#if ANDROID
        // O EmojiTextWatcher derruba o app quando o campo reformata o texto durante a digitação.
        // Campos numéricos não precisam de emoji.
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NumericEntryWithoutEmoji", (handler, view) =>
        {
            if (view.Keyboard == Keyboard.Numeric)
            {
                handler.PlatformView.EmojiCompatEnabled = false;
            }
        });
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
