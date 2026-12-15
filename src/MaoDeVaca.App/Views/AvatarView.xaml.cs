using Microsoft.Maui.Graphics;

namespace MaoDeVaca.App.Views;

/// <summary>
/// Renderiza o mascote Vaca nos estados ocioso, pensando, vencedor e comemoração.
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
        private static readonly Color Cream = Color.FromArgb("#FFFBF3");
        private static readonly Color Ink = Color.FromArgb("#3A2F36");
        private static readonly Color Horn = Color.FromArgb("#F3D9A4");
        private static readonly Color Snout = Color.FromArgb("#F4A6A0");
        private static readonly Color Blush = Color.FromArgb("#E8837A");
        private static readonly Color MouthInside = Color.FromArgb("#5B1F1F");
        private static readonly Color BillFill = Color.FromArgb("#8FD18F");
        private static readonly Color BillStroke = Color.FromArgb("#3E8E4A");
        private static readonly Color GoldFill = Color.FromArgb("#FFD76A");
        private static readonly Color GoldStroke = Color.FromArgb("#B9822A");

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

            DrawBodyAndHead(canvas);

            if (celebrate)
            {
                DrawWinFace(canvas);
            }
            else if (owner.State == "think")
            {
                DrawThinkState(canvas, owner.AccentColor);
            }
            else if (owner.State == "win")
            {
                DrawWinFace(canvas);
                DrawBanknote(canvas, 14f, 40f, -24f, 0.9f);
                DrawBanknote(canvas, 106f, 40f, 24f, 0.9f);
                DrawHoof(canvas, 22f, 52f);
                DrawHoof(canvas, 98f, 52f);
            }
            else
            {
                DrawIdleState(canvas);
            }

            canvas.RestoreState();
        }

        private static void DrawBodyAndHead(ICanvas canvas)
        {
            // Corpo
            var body = new PathF();
            body.MoveTo(8f, 130f);
            body.CurveTo(8f, 104f, 34f, 96f, 60f, 96f);
            body.CurveTo(86f, 96f, 112f, 104f, 112f, 130f);
            body.Close();
            canvas.FillColor = Cream;
            canvas.FillPath(body);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.DrawPath(body);

            // Mancha no corpo
            var bodySpot = new PathF();
            bodySpot.MoveTo(12f, 118f);
            bodySpot.CurveTo(16f, 108f, 24f, 104f, 32f, 104f);
            bodySpot.CurveTo(30f, 114f, 26f, 124f, 20f, 130f);
            bodySpot.LineTo(12f, 130f);
            bodySpot.Close();
            canvas.FillColor = Ink;
            canvas.FillPath(bodySpot);

            // Chifres
            DrawHorn(canvas, isRight: false);
            DrawHorn(canvas, isRight: true);

            // Orelhas externas e internas
            DrawEar(canvas, cx: 22f, cy: 42f, angle: -22f, innerCx: 24f);
            DrawEar(canvas, cx: 98f, cy: 42f, angle: 22f, innerCx: 96f);

            // Cabeça
            canvas.FillColor = Cream;
            canvas.FillEllipse(25f, 17f, 70f, 70f);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.DrawEllipse(25f, 17f, 70f, 70f);

            // Mancha na cabeça
            var headSpot = new PathF();
            headSpot.MoveTo(62f, 20f);
            headSpot.CurveTo(74f, 16f, 90f, 24f, 93f, 38f);
            headSpot.CurveTo(90f, 44f, 80f, 42f, 74f, 36f);
            headSpot.CurveTo(68f, 32f, 62f, 30f, 62f, 20f);
            headSpot.Close();
            canvas.FillColor = Ink;
            canvas.FillPath(headSpot);

            // Focinho
            canvas.FillColor = Snout;
            canvas.FillEllipse(38f, 57f, 44f, 30f);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.DrawEllipse(38f, 57f, 44f, 30f);

            // Narinas
            canvas.FillColor = Ink;
            canvas.FillEllipse(48.4f, 67.4f, 5.2f, 7.2f);
            canvas.FillEllipse(66.4f, 67.4f, 5.2f, 7.2f);

            // Bochechas
            canvas.FillColor = Blush.WithAlpha(0.45f);
            canvas.FillEllipse(24f, 58.5f, 12f, 7f);
            canvas.FillEllipse(84f, 58.5f, 12f, 7f);
        }

        private static void DrawHorn(ICanvas canvas, bool isRight)
        {
            var horn = new PathF();
            if (!isRight)
            {
                horn.MoveTo(36f, 26f);
                horn.CurveTo(28f, 16f, 30f, 6f, 36f, 2f);
                horn.CurveTo(44f, 6f, 48f, 14f, 48f, 24f);
            }
            else
            {
                horn.MoveTo(84f, 26f);
                horn.CurveTo(92f, 16f, 90f, 6f, 84f, 2f);
                horn.CurveTo(76f, 6f, 72f, 14f, 72f, 24f);
            }

            horn.Close();
            canvas.FillColor = Horn;
            canvas.FillPath(horn);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawPath(horn);
        }

        private static void DrawEar(ICanvas canvas, float cx, float cy, float angle, float innerCx)
        {
            canvas.SaveState();
            canvas.Rotate(angle, cx, cy);
            canvas.FillColor = Cream;
            canvas.FillEllipse(cx - 14f, cy - 8f, 28f, 16f);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.DrawEllipse(cx - 14f, cy - 8f, 28f, 16f);
            canvas.RestoreState();

            canvas.SaveState();
            canvas.Rotate(angle, innerCx, cy);
            canvas.FillColor = Snout;
            canvas.FillEllipse(innerCx - 7f, cy - 3.5f, 14f, 7f);
            canvas.RestoreState();
        }

        private static void DrawIdleState(ICanvas canvas)
        {
            DrawEye(canvas, 46f, 49f, 47.5f, 47f);
            DrawEye(canvas, 74f, 49f, 75.5f, 47f);

            var mouth = new PathF();
            mouth.MoveTo(50f, 81f);
            mouth.QuadTo(60f, 89f, 70f, 81f);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.8f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawPath(mouth);

            DrawBanknote(canvas, 60f, 114f, -16f, 1f);
            DrawBanknote(canvas, 60f, 114f, 16f, 1f);
            DrawBanknote(canvas, 60f, 114f, 0f, 1f);
            DrawHoof(canvas, 34f, 118f);
            DrawHoof(canvas, 86f, 118f);
        }

        private static void DrawThinkState(ICanvas canvas, Color accent)
        {
            DrawEye(canvas, 49f, 46f, 50.5f, 44f);
            DrawEye(canvas, 77f, 46f, 78.5f, 44f);

            var mouth = new PathF();
            mouth.MoveTo(52f, 84f);
            mouth.QuadTo(60f, 86f, 68f, 84f);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.8f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawPath(mouth);

            canvas.FillColor = accent;
            canvas.FillCircle(100f, 30f, 3f);
            canvas.FillCircle(108f, 20f, 4.5f);

            DrawBanknote(canvas, 94f, 118f, -10f, 0.9f);
            DrawCoin(canvas, 92f, 98f);
            DrawHoof(canvas, 100f, 110f);
        }

        private static void DrawWinFace(ICanvas canvas)
        {
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 4f;
            canvas.StrokeLineCap = LineCap.Round;

            var eyeL = new PathF();
            eyeL.MoveTo(37f, 50f);
            eyeL.QuadTo(45f, 39f, 54f, 50f);
            canvas.DrawPath(eyeL);

            var eyeR = new PathF();
            eyeR.MoveTo(66f, 50f);
            eyeR.QuadTo(75f, 39f, 83f, 50f);
            canvas.DrawPath(eyeR);

            var mouth = new PathF();
            mouth.MoveTo(46f, 79f);
            mouth.QuadTo(60f, 101f, 74f, 79f);
            mouth.Close();
            canvas.FillColor = MouthInside;
            canvas.FillPath(mouth);
            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 2.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.DrawPath(mouth);

            canvas.FillColor = Blush;
            canvas.FillEllipse(53f, 84.5f, 14f, 7f);
        }

        private static void DrawCelebrateArmsAndStars(ICanvas canvas)
        {
            var leftArm = new PathF();
            leftArm.MoveTo(24f, 106f);
            leftArm.LineTo(10f, 56f);
            leftArm.LineTo(8f, 8f);

            var rightArm = new PathF();
            rightArm.MoveTo(96f, 106f);
            rightArm.LineTo(110f, 56f);
            rightArm.LineTo(112f, 8f);

            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeLineJoin = LineJoin.Round;

            canvas.StrokeColor = Ink;
            canvas.StrokeSize = 19f;
            canvas.DrawPath(leftArm);
            canvas.DrawPath(rightArm);

            canvas.StrokeColor = Cream;
            canvas.StrokeSize = 14f;
            canvas.DrawPath(leftArm);
            canvas.DrawPath(rightArm);

            canvas.FillColor = Ink;
            canvas.FillCircle(8f, 4f, 10f);
            canvas.FillCircle(112f, 4f, 10f);

            DrawStar(canvas, -8f, 40f);
            DrawStar(canvas, 121f, 38f);

            DrawBanknote(canvas, 8f, -4f, -22f, 1f);
            DrawBanknote(canvas, 112f, -4f, 22f, 1f);
        }

        private static void DrawEye(ICanvas canvas, float cx, float cy, float highlightX, float highlightY)
        {
            canvas.FillColor = Ink;
            canvas.FillEllipse(cx - 4.2f, cy - 5.2f, 8.4f, 10.4f);
            canvas.FillColor = Colors.White;
            canvas.FillCircle(highlightX, highlightY, 1.5f);
        }

        private static void DrawHoof(ICanvas canvas, float cx, float cy)
        {
            canvas.FillColor = Ink;
            canvas.FillEllipse(cx - 8f, cy - 7f, 16f, 14f);
        }

        private static void DrawBanknote(ICanvas canvas, float x, float y, float angle, float scale)
        {
            canvas.SaveState();
            canvas.Translate(x, y);
            canvas.Rotate(angle);
            canvas.Scale(scale, scale);

            canvas.FillColor = BillFill;
            canvas.FillRoundedRectangle(-17f, -9f, 34f, 18f, 3f);
            canvas.StrokeColor = BillStroke;
            canvas.StrokeSize = 2f;
            canvas.DrawRoundedRectangle(-17f, -9f, 34f, 18f, 3f);

            canvas.StrokeSize = 1.8f;
            canvas.DrawCircle(0f, 0f, 5f);

            canvas.StrokeSize = 1.6f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawLine(-13f, -5f, -13f, 5f);
            canvas.DrawLine(13f, -5f, 13f, 5f);

            canvas.RestoreState();
        }

        private static void DrawCoin(ICanvas canvas, float cx, float cy)
        {
            canvas.FillColor = GoldFill;
            canvas.FillCircle(cx, cy, 9f);
            canvas.StrokeColor = GoldStroke;
            canvas.StrokeSize = 2f;
            canvas.DrawCircle(cx, cy, 9f);

            canvas.StrokeSize = 1.6f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawLine(cx, cy - 4.5f, cx, cy + 4.5f);
            canvas.DrawLine(cx - 2.7f, cy - 1.8f, cx + 2.7f, cy - 1.8f);
            canvas.DrawLine(cx - 2.7f, cy + 2.25f, cx + 2.7f, cy + 2.25f);
        }

        private static void DrawStar(ICanvas canvas, float x, float y)
        {
            var star = new PathF();
            star.MoveTo(x, y);
            star.LineTo(x + 3f, y + 6f);
            star.LineTo(x + 9f, y + 7f);
            star.LineTo(x + 4f, y + 11f);
            star.LineTo(x + 6f, y + 17f);
            star.LineTo(x, y + 14f);
            star.LineTo(x - 6f, y + 17f);
            star.LineTo(x - 4f, y + 11f);
            star.LineTo(x - 9f, y + 7f);
            star.LineTo(x - 3f, y + 6f);
            star.Close();

            canvas.FillColor = GoldFill;
            canvas.FillPath(star);
            canvas.StrokeColor = GoldStroke;
            canvas.StrokeSize = 1.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.DrawPath(star);
        }
    }
}
