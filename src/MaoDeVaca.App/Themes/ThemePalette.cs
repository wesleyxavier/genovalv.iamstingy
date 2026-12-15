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
    public static ThemePalette MvpLaranja { get; } = new(
        Mode: AppThemeMode.MvpLaranja,
        Name: "MVP laranja",
        Swatch1: "#FFF2D9",
        Swatch2: "#F5A623",
        Swatch3: "#231A14",
        BgBrush: new SolidColorBrush(Color.FromArgb("#FFF2D9")),
        Blob1: Color.FromArgb("#47F5A623"),
        Blob2: Color.FromArgb("#73E7C896"),
        Wm: Color.FromArgb("#231A14"),
        WmOpacity: 0.07,
        Ink: Color.FromArgb("#231A14"),
        Muted: Color.FromArgb("#6B5A4A"),
        Line: Color.FromArgb("#E8D9BE"),
        Line2: Color.FromArgb("#E0CBA6"),
        Line3: Color.FromArgb("#EFE2C8"),
        Track: Color.FromArgb("#F3E7D0"),
        Acc: Color.FromArgb("#F5A623"),
        Win: Color.FromArgb("#F5A623"),
        WinInk: Color.FromArgb("#231A14"),
        WinBg: Color.FromArgb("#FFE9C2"),
        WinSh: Color.FromArgb("#E0B25C"),
        WinTone: Color.FromArgb("#8A5A0B"),
        Btn: Color.FromArgb("#F5A623"),
        BtnInk: Color.FromArgb("#231A14"),
        BtnSh: Color.FromArgb("#C7851B"),
        Cta: Color.FromArgb("#F5A623"),
        CtaInk: Color.FromArgb("#231A14"),
        CtaSh: Color.FromArgb("#C7851B"),
        Cel: Color.FromArgb("#F5A623"),
        CelBg: Color.FromArgb("#FFF2D9"),
        Save: Color.FromArgb("#F5A623"),
        SaveInk: Color.FromArgb("#231A14"),
        SaveSh: Color.FromArgb("#C7851B"),
        Bad: Color.FromArgb("#C93B3B"),
        BadTxt: Color.FromArgb("#B33030"),
        BadSh: Color.FromArgb("#8F2424"),
        Nav: Color.FromArgb("#FFFFFF"),
        NavBd: Color.FromArgb("#EFE2C8"),
        NavInk: Color.FromArgb("#6B5A4A"),
        NavOn: Color.FromArgb("#F5A623"),
        NavOnInk: Color.FromArgb("#231A14"),
        NavLine: Color.FromArgb("#C7851B"),
        VisorLabel: Color.FromArgb("#E0B25C"),
        VisorTxt: Color.FromArgb("#FFF2D9"),
        KeyAlt: Color.FromArgb("#F3E7D0"),
        KeySh: Color.FromArgb("#E0CBA6"),
        Card: Color.FromArgb("#FFFFFF"),
        Ov: Color.FromArgb("#8C231A14"),
        Ov2: Color.FromArgb("#73231A14"),
        Wheel: Color.FromArgb("#F5A623"));

    public static IReadOnlyList<ThemePalette> All { get; } = [MvpLaranja];

    public static ThemePalette ForMode(AppThemeMode mode) => MvpLaranja;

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
