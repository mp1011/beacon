namespace Beacon.TileMaker.Tests.Views;

/// <summary>Drives the editor with the mouse messages Windows sends, so the whole path from click to pixel is covered.</summary>
public sealed class TileEditorTests : IDisposable
{
    private const int LeftDown = 0x201, LeftUp = 0x202, Move = 0x200, RightDown = 0x204, RightUp = 0x205;

    private readonly TileEditor _editor = new(new DrawStroke(), new PickColor());
    private readonly TileCanvas _canvas;

    public TileEditorTests()
    {
        var image = Pictures.Blank(width: 16, height: 16);
        image.SetPixel(x: 0, y: 0, Color.Red);
        image.SetPixel(x: 15, y: 15, Color.Blue);
        _canvas = new TileCanvas(image, new CollectPalette().Execute(image));
        _editor.Size = new Size(width: 800, height: 500);
        _editor.CreateControl();
        _editor.PerformLayout();
    }

    public void Dispose() => _editor.Dispose();

    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern nint SendMessage(nint window, int message, nint keys, nint position);

    private static void Send(Control control, int message, Point at) => SendMessage(
        window: control.Handle,
        message: message,
        keys: 0,
        position: (at.Y << 16) | (at.X & 0xFFFF)
    );

    private static Point Middle(Rectangle area) => new(x: area.Left + area.Width / 2, y: area.Top + area.Height / 2);

    private Point PositionOf(int x, int y)
    {
        var client = _editor.View.ClientSize;
        var first = PreviewLayout.Fit(client, image: _canvas.Image.Size, repeats: 1)!.First;
        var scale = first.Width / _canvas.Image.Width;
        return new Point(x: first.Left + x * scale + scale / 2, y: first.Top + y * scale + scale / 2);
    }

    private void ChooseSwatch(Color color)
    {
        var index = Pictures.Argb(_canvas.Palette).ToList().IndexOf(color.ToArgb());
        var swatch = Middle(_editor.Palette.SwatchBounds(index));
        Send(control: _editor.Palette, message: LeftDown, at: swatch);
        Send(control: _editor.Palette, message: LeftUp, at: Point.Empty);
    }

    [Fact]
    public void ThePaletteAppearsOnlyWithACanvas()
    {
        Assert.False(_editor.ClearButton.Enabled);
        _editor.ShowCanvas(_canvas);
        Assert.True(_editor.ClearButton.Enabled);

        var indexes = Enumerable.Range(start: 0, count: _canvas.Palette.Count);
        var swatches = indexes.Select(_editor.Palette.SwatchBounds).ToList();

        var bar = _editor.Palette.ClientRectangle;
        Assert.All(collection: swatches, action: swatch => Assert.True(bar.Contains(swatch)));
        Assert.Equal(expected: swatches.Count, actual: swatches.Distinct().Count());
    }

    [Fact]
    public void ChoosingAColorTurnsTheCursorIntoAPenThatDraws()
    {
        _editor.ShowCanvas(_canvas);
        Assert.Equal(expected: Cursors.Default, actual: _editor.View.Cursor);

        ChooseSwatch(Color.Red);
        Assert.NotEqual(expected: Cursors.Default, actual: _editor.View.Cursor);
        Send(control: _editor.View, message: LeftDown, at: PositionOf(x: 5, y: 7));

        Assert.Equal(
            expected: [new Point(x: 0, y: 0), new Point(x: 5, y: 7)],
            actual: Pictures.PixelsOf(image: _canvas.Image, Color.Red)
        );
    }

    [Fact]
    public void DraggingDrawsUntilTheButtonIsReleased()
    {
        _editor.ShowCanvas(_canvas);
        ChooseSwatch(Color.Red);

        Send(control: _editor.View, message: LeftDown, at: PositionOf(x: 2, y: 3));
        Send(control: _editor.View, message: Move, at: PositionOf(x: 6, y: 3));
        Send(control: _editor.View, message: LeftUp, at: PositionOf(x: 6, y: 3));
        Send(control: _editor.View, message: Move, at: PositionOf(x: 10, y: 3));

        var reds = Pictures.PixelsOf(image: _canvas.Image, Color.Red);
        var row = reds.Where(pixel => pixel.Y == 3).Select(pixel => pixel.X);
        Assert.Equal(expected: [2, 3, 4, 5, 6], actual: row);
    }

    [Fact]
    public void ARightClickPicksTheColorUnderTheCursor()
    {
        _editor.ShowCanvas(_canvas);

        Send(control: _editor.View, message: RightDown, at: PositionOf(x: 15, y: 15));
        Send(control: _editor.View, message: RightUp, at: PositionOf(x: 15, y: 15));

        Assert.Equal(expected: Color.Blue.ToArgb(), actual: _canvas.Pen?.ToArgb());
        Assert.NotEqual(expected: Cursors.Default, actual: _editor.View.Cursor);
        Assert.Single(Pictures.PixelsOf(image: _canvas.Image, Color.Blue));
    }

    [Fact]
    public void TheRepeatedPreviewShowsWhatIsDrawn()
    {
        _editor.ShowCanvas(_canvas);
        using var before = Render();
        ChooseSwatch(Color.Red);
        Send(control: _editor.View, message: LeftDown, at: PositionOf(x: 8, y: 8));
        using var after = Render();

        var redBefore = Pictures.PixelsOf(image: before, Color.Red).Count;
        var redAfter = Pictures.PixelsOf(image: after, Color.Red).Count;
        // One of the 256 pixels was red in each of the nine copies, and now two are.
        Assert.True(redBefore > 0);
        Assert.Equal(expected: 2 * redBefore, actual: redAfter);
    }

    private Bitmap Render()
    {
        var preview = _editor.RepeatedPreview;
        var picture = Pictures.Blank(preview.Width, preview.Height);
        preview.DrawToBitmap(bitmap: picture, targetBounds: preview.ClientRectangle);
        return picture;
    }

    [Fact]
    public void ClearEmptiesTheEditorAndPutsThePenAway()
    {
        var changes = 0;
        _editor.ShowCanvas(_canvas);
        ChooseSwatch(Color.Red);
        _editor.CanvasChanged += (_, _) => changes++;

        // PerformClick needs a visible window; the message a click ends in does not.
        SendMessage(window: _editor.ClearButton.Handle, message: 0xF5, keys: 0, position: 0);

        Assert.Null(_editor.Canvas);
        Assert.False(_editor.ClearButton.Enabled);
        Assert.Equal(expected: Cursors.Default, actual: _editor.View.Cursor);
        Assert.Equal(expected: 1, actual: changes);
    }
}
