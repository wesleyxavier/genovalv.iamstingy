using MaoDeVaca.Application.Sessions;
using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.App;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly IComparatorSession _session;

    public App(IComparatorSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        InitializeComponent();
        ApplyTheme(_session.ThemeMode);
        _session.StateChanged += OnSessionStateChanged;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    private void OnSessionStateChanged(object? sender, EventArgs e)
    {
        var mode = _session.ThemeMode;
        if (Dispatcher.IsDispatchRequired)
        {
            Dispatcher.Dispatch(() => ApplyTheme(mode));
        }
        else
        {
            ApplyTheme(mode);
        }
    }

    private void ApplyTheme(AppThemeMode mode)
    {
        UserAppTheme = mode switch
        {
            AppThemeMode.Dark => AppTheme.Dark,
            AppThemeMode.Light => AppTheme.Light,
            _ => AppTheme.Unspecified
        };
    }
}
