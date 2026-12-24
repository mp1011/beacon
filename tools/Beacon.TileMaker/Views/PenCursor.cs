namespace Beacon.TileMaker.Views;

/// <summary>The mouse cursor shown while a color is chosen.</summary>
internal static class PenCursor
{
    private const int Side = 32;

    /// <summary>One for the life of the app, since a cursor made from a picture does not free its handle.</summary>
    internal static Cursor Instance { get; } = Create();

    /// <summary>Windows takes the middle of the picture as the point that clicks, so the tip of the pen is drawn there.</summary>
    private static Cursor Create()
    {
        const int tip = Side / 2;
        using var picture = new Bitmap(width: Side, height: Side);
        using (var g = Graphics.FromImage(picture))
        {
            Point[] body =
            [
                new(x: tip + 2, y: tip - 6),
                new(x: tip + 10, y: tip - 14),
                new(x: tip + 14, y: tip - 10),
                new(x: tip + 6, y: tip - 2),
            ];
            Point[] point = [new(x: tip, y: tip), new(x: tip + 2, y: tip - 6), new(x: tip + 6, y: tip - 2)];
            g.FillPolygon(brush: Brushes.Gold, points: body);
            g.DrawPolygon(pen: Pens.Black, points: body);
            g.FillPolygon(brush: Brushes.Black, points: point);
            g.DrawPolygon(pen: Pens.Black, points: point);
        }
        return new Cursor(picture.GetHicon());
    }
}
