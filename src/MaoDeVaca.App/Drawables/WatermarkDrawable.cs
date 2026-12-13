using Microsoft.Maui.Graphics;

namespace MaoDeVaca.App.Drawables;

/// <summary>
/// Desenha o padrão repetido de alimentos (marca d'água rotacionada -14°) fiel ao protótipo SVG.
/// </summary>
public sealed class WatermarkDrawable : IDrawable
{
    public Color StrokeColor { get; set; } = Color.FromArgb("#6D58B5");
    public float Opacity { get; set; } = 0.13f;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();
        canvas.StrokeColor = StrokeColor.WithAlpha(Opacity);
        canvas.StrokeSize = 2.6f;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeLineJoin = LineJoin.Round;

        const float tile = 140f;
        canvas.Rotate(-14f, dirtyRect.Width / 2f, dirtyRect.Height / 2f);

        for (var y = -tile * 2; y < dirtyRect.Height + tile * 2; y += tile)
        {
            for (var x = -tile * 2; x < dirtyRect.Width + tile * 2; x += tile)
            {
                DrawTile(canvas, x, y);
            }
        }

        canvas.RestoreState();
    }

    private static void DrawTile(ICanvas canvas, float ox, float oy)
    {
        // Maçã (30,20)
        var apple = new PathF();
        apple.MoveTo(ox + 30, oy + 20);
        apple.CurveTo(ox + 22, oy + 16, ox + 14, oy + 22, ox + 14, oy + 32);
        apple.CurveTo(ox + 14, oy + 42, ox + 21, oy + 50, ox + 30, oy + 50);
        apple.CurveTo(ox + 39, oy + 50, ox + 46, oy + 42, ox + 46, oy + 32);
        apple.CurveTo(ox + 46, oy + 22, ox + 38, oy + 16, ox + 30, oy + 20);
        canvas.DrawPath(apple);

        var stem = new PathF();
        stem.MoveTo(ox + 30, oy + 20);
        stem.CurveTo(ox + 30, oy + 14, ox + 34, oy + 10, ox + 39, oy + 9);
        canvas.DrawPath(stem);

        // Pão (82,18, 46x22, rx=11)
        canvas.DrawRoundedRectangle(ox + 82, oy + 18, 46, 22, 11);
        canvas.DrawLine(ox + 94, oy + 22, ox + 94, oy + 34);
        canvas.DrawLine(ox + 105, oy + 22, ox + 105, oy + 34);
        canvas.DrawLine(ox + 116, oy + 22, ox + 116, oy + 34);

        // Lata (16,82, 28x36, rx=4)
        canvas.DrawRoundedRectangle(ox + 16, oy + 82, 28, 36, 4);
        canvas.DrawEllipse(ox + 16, oy + 78, 28, 8);
        canvas.DrawLine(ox + 16, oy + 96, ox + 44, oy + 96);
        canvas.DrawLine(ox + 16, oy + 106, ox + 44, oy + 106);

        // Pizza (86,90 -> 120,104 -> 96,122 -> z)
        var pizza = new PathF();
        pizza.MoveTo(ox + 86, oy + 90);
        pizza.LineTo(ox + 120, oy + 104);
        pizza.LineTo(ox + 96, oy + 122);
        pizza.Close();
        canvas.DrawPath(pizza);
        canvas.DrawLine(ox + 86, oy + 90, ox + 80, oy + 81);
        canvas.DrawLine(ox + 86, oy + 90, ox + 85, oy + 79);
        canvas.DrawLine(ox + 86, oy + 90, ox + 75, oy + 85);
    }
}
