namespace Beacon.RegionEditor.Tests.Commands.Viewing;

public class DrawSheetViewTests
{
    private static readonly Color Ink = Color.FromArgb(alpha: 255, red: 200, green: 100, blue: 50);

    /// <summary>
    /// An 8x8 sheet, clear but for pixel (6,6), drawn at 10x: region "a" covers screen 10..29 and "b" 40..59 x 10..29.
    /// </summary>
    private static Bitmap Render(int selected, PixelRect? newRect = null)
    {
        var state = new EditorState
        {
            Document = new RegionDocument(
                path: "",
                regions:
                [
                    new NamedRegion(Name: "a", Rect: new PixelRect(X: 1, Y: 1, Width: 2, Height: 2)),
                    new NamedRegion(Name: "b", Rect: new PixelRect(X: 4, Y: 1, Width: 2, Height: 2)),
                ]
            ),
            ImageSize = new Size(width: 8, height: 8),
            SelectedIndex = selected,
            NewRect = newRect,
        };
        using var sheet = new Bitmap(width: 8, height: 8);
        sheet.SetPixel(x: 6, y: 6, color: Ink);
        var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        new DrawSheetView().Execute(graphics, state, sheet, new SheetView(Scale: 10, OriginX: 0, OriginY: 0));
        return canvas;
    }

    [Fact]
    public void DrawsTheWholeSheetUnblendedOverTheBackground()
    {
        using var canvas = Render(selected: -1);

        Assert.Equal(expected: Ink.ToArgb(), actual: canvas.GetPixel(x: 61, y: 61).ToArgb());
        Assert.Equal(expected: Ink.ToArgb(), actual: canvas.GetPixel(x: 68, y: 68).ToArgb());
        Assert.NotEqual(expected: Ink.ToArgb(), actual: canvas.GetPixel(x: 71, y: 65).ToArgb());
        Assert.Equal(expected: DrawSheetView.BackgroundColor.ToArgb(), actual: canvas.GetPixel(x: 90, y: 90).ToArgb());
    }

    [Fact]
    public void OutlinesEveryRegionAndHighlightsTheSelectedOne()
    {
        using var canvas = Render(selected: 1);

        Assert.Equal(expected: DrawSheetView.RegionColor.ToArgb(), actual: canvas.GetPixel(x: 10, y: 20).ToArgb());
        Assert.Equal(expected: DrawSheetView.SelectedColor.ToArgb(), actual: canvas.GetPixel(x: 40, y: 20).ToArgb());
    }

    [Fact]
    public void OutlinesTheRegionBeingCreated()
    {
        using var canvas = Render(selected: -1, newRect: new PixelRect(X: 1, Y: 4, Width: 3, Height: 3));

        Assert.Equal(expected: DrawSheetView.NewRegionColor.ToArgb(), actual: canvas.GetPixel(x: 10, y: 55).ToArgb());
    }
}
