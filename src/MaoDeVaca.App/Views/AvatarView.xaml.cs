using Microsoft.Maui.Graphics;

namespace MaoDeVaca.App.Views;

/// <summary>
/// Renderiza o avatar SVG do usuário nos estados ocioso, pensando, vencedor e comemoração.
/// </summary>
public partial class AvatarView : ContentView
{
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(string),
        typeof(AvatarView),
        "idle",
        propertyChanged: (bindable, _, _) => ((AvatarView)bindable).Invalidate());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor),
        typeof(Color),
        typeof(AvatarView),
        Color.FromArgb("#C4B5E8"),
        propertyChanged: (bindable, _, _) => ((AvatarView)bindable).Invalidate());

    public static readonly BindableProperty IsCelebrateProperty = BindableProperty.Create(
        nameof(IsCelebrate),
        typeof(bool),
        typeof(AvatarView),
        false,
        propertyChanged: (bindable, _, _) => ((AvatarView)bindable).Invalidate());

    private readonly AvatarDrawable _drawable;

    public AvatarView()
    {
        InitializeComponent();
        _drawable = new AvatarDrawable(this);
        AvatarCanvas.Drawable = _drawable;
    }

    public string State
    {
        get => (string)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public Color AccentColor
    {
        get => (Color)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    public bool IsCelebrate
    {
        get => (bool)GetValue(IsCelebrateProperty);
        set => SetValue(IsCelebrateProperty, value);
    }

    private void Invalidate() => AvatarCanvas.Invalidate();

    private sealed class AvatarDrawable(AvatarView owner) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (dirtyRect.Width <= 0 || dirtyRect.Height <= 0)
            {
                return;
            }

            canvas.SaveState();

            var celebrate = owner.IsCelebrate;
            var vbX = celebrate ? -14f : 0f;
            var vbY = celebrate ? -14f : 0f;
            var vbW = celebrate ? 148f : 120f;
            var vbH = celebrate ? 158f : 130f;

            var scale = Math.Min(dirtyRect.Width / vbW, dirtyRect.Height / vbH);
            var offsetX = (dirtyRect.Width - vbW * scale) / 2f - vbX * scale;
            var offsetY = (dirtyRect.Height - vbH * scale) / 2f - vbY * scale;

            canvas.Translate(offsetX, offsetY);
            canvas.Scale(scale, scale);

            if (celebrate)
            {
                DrawCelebrateArmsAndStars(canvas);
            }

            // Ombros e camisa
            var shirt = new PathF();
            shirt.MoveTo(6, 130);
            shirt.CurveTo(6, 104, 32, 96, 60, 96);
            shirt.CurveTo(88, 96, 114, 104, 114, 130);
            shirt.Close();
            canvas.FillColor = Color.FromArgb("#F3C9B0");
            canvas.FillPath(shirt);

            var collar = new PathF();
            collar.MoveTo(44, 97);
            collar.LineTo(60, 115);
            collar.LineTo(76, 97);
            canvas.FillColor = Color.FromArgb("#FBE3D2");
            canvas.FillPath(collar);
            canvas.StrokeColor = Color.FromArgb("#E5B093");
            canvas.StrokeSize = 2f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.DrawPath(collar);

            // Pescoço
            canvas.FillColor = Color.FromArgb("#7A4E33");
            canvas.FillRoundedRectangle(48, 80, 24, 20, 8);

            // Orelhas
            canvas.FillColor = Color.FromArgb("#8E5E40");
            canvas.FillCircle(26, 58, 6.5f);
            canvas.FillCircle(94, 58, 6.5f);

            // Rosto
            canvas.FillColor = Color.FromArgb("#9A6646");
            canvas.FillEllipse(26, 16, 68, 76);

            // Cabelo topo
            var hair = new PathF();
            hair.MoveTo(27, 46);
            hair.CurveTo(25, 18, 45, 8, 60, 8);
            hair.CurveTo(75, 8, 95, 18, 93, 46);
            hair.CurveTo(88, 34, 76, 28, 60, 28);
            hair.CurveTo(44, 28, 32, 34, 27, 46);
            hair.Close();
            canvas.FillColor = Color.FromArgb("#1F1612");
            canvas.FillPath(hair);

            // Mechas espetadas
            canvas.StrokeColor = Color.FromArgb("#1F1612");
            canvas.StrokeSize = 7f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawLine(34, 24, 29, 11);
            canvas.DrawLine(46, 17, 44, 3);
            canvas.DrawLine(60, 13, 60, 0);
            canvas.DrawLine(74, 17, 76, 3);
            canvas.DrawLine(86, 24, 91, 11);
            canvas.DrawLine(25, 36, 16, 28);
            canvas.DrawLine(95, 36, 104, 28);

            canvas.FillColor = Color.FromArgb("#3A2A22");
            canvas.FillCircle(29, 11, 2);
            canvas.FillCircle(44, 3, 2);
            canvas.FillCircle(60, 0.5f, 2);
            canvas.FillCircle(76, 3, 2);
            canvas.FillCircle(91, 11, 2);

            // Sobrancelhas
            canvas.StrokeColor = Color.FromArgb("#1F1612");
            canvas.StrokeSize = 3.2f;
            var browL = new PathF();
            browL.MoveTo(36, 44);
            browL.QuadTo(46, 38, 56, 42);
            canvas.DrawPath(browL);
            var browR = new PathF();
            browR.MoveTo(64, 42);
            browR.QuadTo(74, 38, 84, 44);
            canvas.DrawPath(browR);

            var state = celebrate ? "win" : owner.State;
            if (state == "think")
            {
                DrawThinkEyesAndMouth(canvas, owner.AccentColor);
            }
            else if (state == "win")
            {
                DrawWinEyesAndMouth(canvas);
            }
            else
            {
                DrawIdleEyesAndMouth(canvas);
            }

            // Nariz
            canvas.StrokeColor = Color.FromArgb("#5E3A26");
            canvas.StrokeSize = 2.5f;
            var nose = new PathF();
            nose.MoveTo(57, 60);
            nose.QuadTo(60, 65, 63, 60);
            canvas.DrawPath(nose);

            // Bigode e barba
            var stache = new PathF();
            stache.MoveTo(44, 71);
            stache.QuadTo(52, 65, 60, 69);
            stache.QuadTo(68, 65, 76, 71);
            stache.QuadTo(68, 74, 60, 71);
            stache.QuadTo(52, 74, 44, 71);
            stache.Close();
            canvas.FillColor = Color.FromArgb("#1F1612");
            canvas.FillPath(stache);

            var beard = new PathF();
            beard.MoveTo(36, 70);
            beard.QuadTo(34, 92, 60, 96);
            beard.QuadTo(86, 92, 84, 70);
            beard.QuadTo(80, 82, 72, 84);
            beard.QuadTo(66, 86, 60, 86);
            beard.QuadTo(54, 86, 48, 84);
            beard.QuadTo(40, 82, 36, 70);
            beard.Close();
            canvas.FillColor = Color.FromArgb("#1F1612").WithAlpha(0.92f);
            canvas.FillPath(beard);

            canvas.FillColor = Color.FromArgb("#C9705F").WithAlpha(0.25f);
            canvas.FillEllipse(33, 63, 10, 6);
            canvas.FillEllipse(77, 63, 10, 6);

            canvas.RestoreState();
        }

        private static void DrawIdleEyesAndMouth(ICanvas canvas)
        {
            canvas.FillColor = Color.FromArgb("#1F1612");
            canvas.FillEllipse(42, 48, 8, 10);
            canvas.FillEllipse(70, 48, 8, 10);
            canvas.FillColor = Colors.White;
            canvas.FillCircle(47.5f, 51, 1.4f);
            canvas.FillCircle(75.5f, 51, 1.4f);

            var smile = new PathF();
            smile.MoveTo(45, 78);
            smile.QuadTo(60, 94, 75, 78);
            smile.QuadTo(60, 82, 45, 78);
            smile.Close();
            canvas.FillColor = Colors.White;
            canvas.FillPath(smile);
            canvas.StrokeColor = Color.FromArgb("#2B1710");
            canvas.StrokeSize = 2.5f;
            canvas.DrawPath(smile);
        }

        private static void DrawThinkEyesAndMouth(ICanvas canvas, Color accent)
        {
            canvas.FillColor = Color.FromArgb("#1F1612");
            canvas.FillEllipse(44, 44, 8, 10);
            canvas.FillEllipse(74, 44, 8, 10);
            canvas.FillColor = Colors.White;
            canvas.FillCircle(49.5f, 47, 1.4f);
            canvas.FillCircle(79.5f, 47, 1.4f);

            canvas.StrokeColor = Color.FromArgb("#2B1710");
            canvas.StrokeSize = 3f;
            var mouth = new PathF();
            mouth.MoveTo(52, 80);
            mouth.QuadTo(60, 83, 68, 80);
            canvas.DrawPath(mouth);

            canvas.FillColor = accent;
            canvas.FillCircle(100, 30, 3);
            canvas.FillCircle(108, 20, 4.5f);
        }

        private static void DrawWinEyesAndMouth(ICanvas canvas)
        {
            canvas.StrokeColor = Color.FromArgb("#1F1612");
            canvas.StrokeSize = 4f;
            var eyeL = new PathF();
            eyeL.MoveTo(37, 50);
            eyeL.QuadTo(45, 39, 54, 50);
            canvas.DrawPath(eyeL);

            var eyeR = new PathF();
            eyeR.MoveTo(66, 50);
            eyeR.QuadTo(75, 39, 83, 50);
            canvas.DrawPath(eyeR);

            var mouth = new PathF();
            mouth.MoveTo(38, 72);
            mouth.QuadTo(60, 116, 82, 72);
            mouth.Close();
            canvas.FillColor = Color.FromArgb("#5B1F1F");
            canvas.FillPath(mouth);
            canvas.StrokeColor = Color.FromArgb("#2B1710");
            canvas.StrokeSize = 2.8f;
            canvas.DrawPath(mouth);

            var teeth = new PathF();
            teeth.MoveTo(40, 73);
            teeth.QuadTo(60, 80, 80, 73);
            teeth.LineTo(78.5f, 80);
            teeth.QuadTo(60, 85, 41.5f, 80);
            teeth.Close();
            canvas.FillColor = Colors.White;
            canvas.FillPath(teeth);

            canvas.FillColor = Color.FromArgb("#E8837A");
            canvas.FillEllipse(50, 86.5f, 20, 11);

            canvas.FillColor = Color.FromArgb("#E8837A").WithAlpha(0.5f);
            canvas.FillEllipse(28, 62.5f, 12, 7);
            canvas.FillEllipse(80, 62.5f, 12, 7);
        }

        private static void DrawCelebrateArmsAndStars(ICanvas canvas)
        {
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeLineJoin = LineJoin.Round;

            canvas.StrokeColor = Color.FromArgb("#9A6646");
            canvas.StrokeSize = 15f;
            var armL = new PathF();
            armL.MoveTo(24, 106);
            armL.LineTo(10, 56);
            armL.LineTo(8, 6);
            canvas.DrawPath(armL);

            var armR = new PathF();
            armR.MoveTo(96, 106);
            armR.LineTo(110, 56);
            armR.LineTo(112, 6);
            canvas.DrawPath(armR);

            canvas.StrokeColor = Color.FromArgb("#F3C9B0");
            canvas.StrokeSize = 19f;
            canvas.DrawLine(26, 112, 19, 86);
            canvas.DrawLine(94, 112, 101, 86);

            canvas.FillColor = Color.FromArgb("#9A6646");
            canvas.FillCircle(8, 0, 11);
            canvas.FillCircle(112, 0, 11);

            DrawStar(canvas, -8, 30);
            DrawStar(canvas, 128, 28);
        }

        private static void DrawStar(ICanvas canvas, float x, float y)
        {
            var star = new PathF();
            star.MoveTo(x, y);
            star.LineTo(x + 3, y + 6);
            star.LineTo(x + 9, y + 7);
            star.LineTo(x + 4, y + 11);
            star.LineTo(x + 6, y + 17);
            star.LineTo(x, y + 14);
            star.LineTo(x - 6, y + 17);
            star.LineTo(x - 4, y + 11);
            star.LineTo(x - 9, y + 7);
            star.LineTo(x - 3, y + 6);
            star.Close();
            canvas.FillColor = Color.FromArgb("#FFD76A");
            canvas.FillPath(star);
            canvas.StrokeColor = Color.FromArgb("#B9822A");
            canvas.StrokeSize = 1.5f;
            canvas.DrawPath(star);
        }
    }
}
