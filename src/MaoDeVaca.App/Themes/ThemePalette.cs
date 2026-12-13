using MaoDeVaca.Domain.Enums;

namespace MaoDeVaca.App.Themes;

/// <summary>
/// Definição completa dos tokens visuais de um tema do aplicativo Mão de Vaca.
/// </summary>
public sealed record ThemePalette(
    AppThemeMode Mode,
    string Name,
    string Swatch1,
    string Swatch2,
    string Swatch3,
    Brush BgBrush,
    Color Blob1,
    Color Blob2,
    Color Wm,
    double WmOpacity,
    Color Ink,
    Color Muted,
    Color Line,
    Color Line2,
    Color Line3,
    Color Track,
    Color Acc,
    Color Win,
    Color WinInk,
    Color WinBg,
    Color WinSh,
    Color WinTone,
    Color Btn,
    Color BtnInk,
    Color BtnSh,
    Color Cta,
    Color CtaInk,
    Color CtaSh,
    Color Cel,
    Color CelBg,
    Color Save,
    Color SaveInk,
    Color SaveSh,
    Color Bad,
    Color BadTxt,
    Color BadSh,
    Color Nav,
    Color NavBd,
    Color NavInk,
    Color NavOn,
    Color NavOnInk,
    Color NavLine,
    Color VisorLabel,
    Color VisorTxt,
    Color KeyAlt,
    Color KeySh,
    Color Card,
    Color Ov,
    Color Ov2,
    Color Wheel)
{
    public static ThemePalette Lavanda { get; } = new(
        Mode: AppThemeMode.Lavanda,
        Name: "Lavanda",
        Swatch1: "#E6DFF5",
        Swatch2: "#C4B5E8",
        Swatch3: "#6D58B5",
        BgBrush: new SolidColorBrush(Color.FromArgb("#F7F3EE")),
        Blob1: Color.FromArgb("#E6DFF5"),
        Blob2: Color.FromArgb("#B3F3DAD8"),
        Wm: Color.FromArgb("#6D58B5"),
        WmOpacity: 0.13,
        Ink: Color.FromArgb("#2B2540"),
        Muted: Color.FromArgb("#675F80"),
        Line: Color.FromArgb("#DDD3F2"),
        Line2: Color.FromArgb("#CFC3EE"),
        Line3: Color.FromArgb("#E2DAF0"),
        Track: Color.FromArgb("#E8E1F3"),
        Acc: Color.FromArgb("#C4B5E8"),
        Win: Color.FromArgb("#6D58B5"),
        WinInk: Color.FromArgb("#FFFFFF"),
        WinBg: Color.FromArgb("#E6DFF5"),
        WinSh: Color.FromArgb("#B5A5E3"),
        WinTone: Color.FromArgb("#6D58B5"),
        Btn: Color.FromArgb("#C93B3B"),
        BtnInk: Color.FromArgb("#FFFFFF"),
        BtnSh: Color.FromArgb("#8F2424"),
        Cta: Color.FromArgb("#6D58B5"),
        CtaInk: Color.FromArgb("#FFFFFF"),
        CtaSh: Color.FromArgb("#463685"),
        Cel: Color.FromArgb("#6D58B5"),
        CelBg: Color.FromArgb("#F7F3EE"),
        Save: Color.FromArgb("#C93B3B"),
        SaveInk: Color.FromArgb("#FFFFFF"),
        SaveSh: Color.FromArgb("#8F2424"),
        Bad: Color.FromArgb("#C93B3B"),
        BadTxt: Color.FromArgb("#B33030"),
        BadSh: Color.FromArgb("#8F2424"),
        Nav: Color.FromArgb("#FFFFFF"),
        NavBd: Color.FromArgb("#E2DAF0"),
        NavInk: Color.FromArgb("#675F80"),
        NavOn: Color.FromArgb("#E6DFF5"),
        NavOnInk: Color.FromArgb("#2B2540"),
        NavLine: Color.FromArgb("#6D58B5"),
        VisorLabel: Color.FromArgb("#B5A8E0"),
        VisorTxt: Color.FromArgb("#EDE7FF"),
        KeyAlt: Color.FromArgb("#DDD3F2"),
        KeySh: Color.FromArgb("#D6CCEB"),
        Card: Color.FromArgb("#FFFFFF"),
        Ov: Color.FromArgb("#8C2B2540"),
        Ov2: Color.FromArgb("#732B2540"),
        Wheel: Color.FromArgb("#C93B3B"));

    public static ThemePalette LavandaLaranja { get; } = Lavanda with
    {
        Mode = AppThemeMode.LavandaLaranja,
        Name = "Lavanda + laranja",
        Swatch1 = "#E6DFF5",
        Swatch2 = "#C4B5E8",
        Swatch3 = "#F5821F",
        Win = Color.FromArgb("#F5821F"),
        WinInk = Color.FromArgb("#2B2540"),
        WinBg = Color.FromArgb("#FFE9C7"),
        WinSh = Color.FromArgb("#F2B879"),
        WinTone = Color.FromArgb("#A04D00"),
        Btn = Color.FromArgb("#F5821F"),
        BtnInk = Color.FromArgb("#2B2540"),
        BtnSh = Color.FromArgb("#B85A0B"),
        Cta = Color.FromArgb("#F5821F"),
        CtaInk = Color.FromArgb("#2B2540"),
        CtaSh = Color.FromArgb("#B85A0B"),
        Cel = Color.FromArgb("#F5821F"),
        Save = Color.FromArgb("#FFC93C"),
        SaveInk = Color.FromArgb("#2B2540"),
        SaveSh = Color.FromArgb("#C99A1C"),
        Wheel = Color.FromArgb("#F5821F")
    };

    public static ThemePalette Vivo { get; } = new(
        Mode: AppThemeMode.Vivo,
        Name: "Vivo",
        Swatch1: "#FFD23F",
        Swatch2: "#F5821F",
        Swatch3: "#E53935",
        BgBrush: new LinearGradientBrush(
            new GradientStopCollection
            {
                new(Color.FromArgb("#FF7A1A"), 0.0f),
                new(Color.FromArgb("#FFA928"), 0.42f),
                new(Color.FromArgb("#FFD23F"), 1.0f)
            },
            new Point(0, 0),
            new Point(0.36, 1)),
        Blob1: Color.FromArgb("#8CFFE066"),
        Blob2: Color.FromArgb("#59FF5A36"),
        Wm: Color.FromArgb("#FFFFFF"),
        WmOpacity: 0.38,
        Ink: Color.FromArgb("#2B1A12"),
        Muted: Color.FromArgb("#6B3A1E"),
        Line: Color.FromArgb("#FFD9A0"),
        Line2: Color.FromArgb("#FFB347"),
        Line3: Color.FromArgb("#FFE2B0"),
        Track: Color.FromArgb("#FFE9C7"),
        Acc: Color.FromArgb("#FFD23F"),
        Win: Color.FromArgb("#F5821F"),
        WinInk: Color.FromArgb("#2B1A12"),
        WinBg: Color.FromArgb("#FFE9C7"),
        WinSh: Color.FromArgb("#F2B879"),
        WinTone: Color.FromArgb("#A04D00"),
        Btn: Color.FromArgb("#E53935"),
        BtnInk: Color.FromArgb("#FFFFFF"),
        BtnSh: Color.FromArgb("#A82320"),
        Cta: Color.FromArgb("#F5821F"),
        CtaInk: Color.FromArgb("#2B1A12"),
        CtaSh: Color.FromArgb("#B85A0B"),
        Cel: Color.FromArgb("#E53935"),
        CelBg: Color.FromArgb("#FFF3D6"),
        Save: Color.FromArgb("#FFC93C"),
        SaveInk: Color.FromArgb("#2B1A12"),
        SaveSh: Color.FromArgb("#C99A1C"),
        Bad: Color.FromArgb("#E53935"),
        BadTxt: Color.FromArgb("#B33030"),
        BadSh: Color.FromArgb("#A82320"),
        Nav: Color.FromArgb("#E53935"),
        NavBd: Color.FromArgb("#E53935"),
        NavInk: Color.FromArgb("#FFFFFF"),
        NavOn: Color.FromArgb("#FFD23F"),
        NavOnInk: Color.FromArgb("#2B1A12"),
        NavLine: Color.FromArgb("#E0A800"),
        VisorLabel: Color.FromArgb("#FFC77A"),
        VisorTxt: Color.FromArgb("#FFE9B0"),
        KeyAlt: Color.FromArgb("#FFD23F"),
        KeySh: Color.FromArgb("#E0A25A"),
        Card: Color.FromArgb("#FFFFFF"),
        Ov: Color.FromArgb("#99461408"),
        Ov2: Color.FromArgb("#80461408"),
        Wheel: Color.FromArgb("#F5821F"));

    public static ThemePalette Terracota { get; } = new(
        Mode: AppThemeMode.Terracota,
        Name: "Terracota",
        Swatch1: "#F1EBDD",
        Swatch2: "#E3B04F",
        Swatch3: "#B83A22",
        BgBrush: new SolidColorBrush(Color.FromArgb("#F1EBDD")),
        Blob1: Color.FromArgb("#80B7B56A"),
        Blob2: Color.FromArgb("#38C8442A"),
        Wm: Color.FromArgb("#1F4D3A"),
        WmOpacity: 0.10,
        Ink: Color.FromArgb("#17261F"),
        Muted: Color.FromArgb("#4A5A50"),
        Line: Color.FromArgb("#E2D7BC"),
        Line2: Color.FromArgb("#D9B88A"),
        Line3: Color.FromArgb("#E8DEC6"),
        Track: Color.FromArgb("#EFE6D2"),
        Acc: Color.FromArgb("#E3B04F"),
        Win: Color.FromArgb("#E2733F"),
        WinInk: Color.FromArgb("#17261F"),
        WinBg: Color.FromArgb("#F6DCCB"),
        WinSh: Color.FromArgb("#E3A987"),
        WinTone: Color.FromArgb("#8A3A14"),
        Btn: Color.FromArgb("#B83A22"),
        BtnInk: Color.FromArgb("#FFFFFF"),
        BtnSh: Color.FromArgb("#852716"),
        Cta: Color.FromArgb("#E2733F"),
        CtaInk: Color.FromArgb("#17261F"),
        CtaSh: Color.FromArgb("#A8501F"),
        Cel: Color.FromArgb("#B83A22"),
        CelBg: Color.FromArgb("#FBF3E4"),
        Save: Color.FromArgb("#E3B04F"),
        SaveInk: Color.FromArgb("#17261F"),
        SaveSh: Color.FromArgb("#A87E26"),
        Bad: Color.FromArgb("#B83A22"),
        BadTxt: Color.FromArgb("#B33030"),
        BadSh: Color.FromArgb("#852716"),
        Nav: Color.FromArgb("#1F4D3A"),
        NavBd: Color.FromArgb("#1F4D3A"),
        NavInk: Color.FromArgb("#FFFFFF"),
        NavOn: Color.FromArgb("#E3B04F"),
        NavOnInk: Color.FromArgb("#17261F"),
        NavLine: Color.FromArgb("#B88A2E"),
        VisorLabel: Color.FromArgb("#B7C27A"),
        VisorTxt: Color.FromArgb("#F1EBDD"),
        KeyAlt: Color.FromArgb("#E3B04F"),
        KeySh: Color.FromArgb("#CDBE9A"),
        Card: Color.FromArgb("#FFFFFF"),
        Ov: Color.FromArgb("#990F281E"),
        Ov2: Color.FromArgb("#800F281E"),
        Wheel: Color.FromArgb("#E2733F"));

    public static IReadOnlyList<ThemePalette> All { get; } =
        [Lavanda, LavandaLaranja, Vivo, Terracota];

    public static ThemePalette ForMode(AppThemeMode mode) => mode switch
    {
        AppThemeMode.LavandaLaranja => LavandaLaranja,
        AppThemeMode.Vivo => Vivo,
        AppThemeMode.Terracota => Terracota,
        _ => Lavanda
    };

    public static void ApplyToResources(ResourceDictionary resources, AppThemeMode mode)
    {
        var p = ForMode(mode);
        resources["ThemeBgBrush"] = p.BgBrush;
        resources["ThemeBlob1"] = p.Blob1;
        resources["ThemeBlob2"] = p.Blob2;
        resources["ThemeWm"] = p.Wm;
        resources["ThemeWmOpacity"] = p.WmOpacity;
        resources["ThemeInk"] = p.Ink;
        resources["ThemeMuted"] = p.Muted;
        resources["ThemeLine"] = p.Line;
        resources["ThemeLine2"] = p.Line2;
        resources["ThemeLine3"] = p.Line3;
        resources["ThemeTrack"] = p.Track;
        resources["ThemeAcc"] = p.Acc;
        resources["ThemeWin"] = p.Win;
        resources["ThemeWinInk"] = p.WinInk;
        resources["ThemeWinBg"] = p.WinBg;
        resources["ThemeWinSh"] = p.WinSh;
        resources["ThemeWinTone"] = p.WinTone;
        resources["ThemeBtn"] = p.Btn;
        resources["ThemeBtnInk"] = p.BtnInk;
        resources["ThemeBtnSh"] = p.BtnSh;
        resources["ThemeCta"] = p.Cta;
        resources["ThemeCtaInk"] = p.CtaInk;
        resources["ThemeCtaSh"] = p.CtaSh;
        resources["ThemeCel"] = p.Cel;
        resources["ThemeCelBg"] = p.CelBg;
        resources["ThemeSave"] = p.Save;
        resources["ThemeSaveInk"] = p.SaveInk;
        resources["ThemeSaveSh"] = p.SaveSh;
        resources["ThemeBad"] = p.Bad;
        resources["ThemeBadTxt"] = p.BadTxt;
        resources["ThemeBadSh"] = p.BadSh;
        resources["ThemeNav"] = p.Nav;
        resources["ThemeNavBd"] = p.NavBd;
        resources["ThemeNavInk"] = p.NavInk;
        resources["ThemeNavOn"] = p.NavOn;
        resources["ThemeNavOnInk"] = p.NavOnInk;
        resources["ThemeNavLine"] = p.NavLine;
        resources["ThemeVisorLabel"] = p.VisorLabel;
        resources["ThemeVisorTxt"] = p.VisorTxt;
        resources["ThemeKeyAlt"] = p.KeyAlt;
        resources["ThemeKeySh"] = p.KeySh;
        resources["ThemeCard"] = p.Card;
        resources["ThemeOv"] = p.Ov;
        resources["ThemeOv2"] = p.Ov2;
        resources["ThemeWheel"] = p.Wheel;
    }
}
