namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawWorldEnemiesTests
{
    /// <summary>An enemy on tile (12,10) on a blue canvas, by default 16 pixels a tile, with the tests' red art.</summary>
    private static Bitmap Draw(EditorMode mode = EditorMode.ObjectPlacement, double scale = 16, string type = "grub", int selected = -1)
    {
        using var images = TestEditing.EnemyImages();
        var state = new EditorState { Mode = mode, SelectedEnemy = selected };
        state.Enemies.Add(TestEditing.Enemy(type, x: 12, y: 10));
        var canvas = new Bitmap(width: 400, height: 300);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        new DrawWorldEnemies(images, new LocateEnemyArt()).Execute(graphics, state, TestEditing.View(scale));
        return canvas;
    }

    private static int At(Bitmap canvas, int x, int y) => canvas.GetPixel(x, y).ToArgb();

    [Fact]
    public void DrawsTheArtStandingOnItsTile()
    {
        using var canvas = Draw();

        // The hitbox is centred on x 192..208 and ends at y 176, so the art covers (180,140) to (228,180).
        var red = Color.Red.ToArgb();
        var blue = Color.Blue.ToArgb();
        Assert.Equal(expected: red, actual: At(canvas, x: 181, y: 141));
        Assert.Equal(expected: red, actual: At(canvas, x: 226, y: 178));
        Assert.Equal(expected: blue, actual: At(canvas, x: 178, y: 160));
        Assert.Equal(expected: blue, actual: At(canvas, x: 230, y: 160));
        Assert.Equal(expected: blue, actual: At(canvas, x: 200, y: 138));
        Assert.Equal(expected: blue, actual: At(canvas, x: 200, y: 182));
    }

    [Theory]
    [InlineData(16, 179, 160)] // the sprite's left edge is at x 180
    [InlineData(1, 6, 10)] // the dot's is at x 7.5
    public void OutlinesOnlyTheSelectedEnemy(double scale, int x, int y)
    {
        using var selected = Draw(scale: scale, selected: 0);
        using var other = Draw(scale: scale, selected: 1);

        Assert.Equal(expected: DrawWorldEnemies.SelectionColor.ToArgb(), actual: At(canvas: selected, x, y));
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: At(canvas: other, x, y));
    }

    [Theory]
    [InlineData(EditorMode.Regions)]
    [InlineData(EditorMode.SecondaryRegions)]
    [InlineData(EditorMode.Tiles)]
    [InlineData(EditorMode.Beacons)]
    [InlineData(EditorMode.ViewLightLevels)]
    public void DrawsNothingInOtherModes(EditorMode mode)
    {
        using var canvas = Draw(mode);

        Assert.Equal(expected: Color.Blue.ToArgb(), actual: At(canvas, x: 200, y: 168));
    }

    [Theory]
    [InlineData(1, "grub", 12, 10)] // the art would be 3 by 2.5 pixels
    [InlineData(16, "artless", 200, 168)]
    public void MarksItWithADotWithoutArtToSee(double scale, string type, int x, int y)
    {
        using var canvas = Draw(scale: scale, type: type);

        var dot = DrawWorldEnemies.MarkerColor.ToArgb();
        Assert.Equal(expected: dot, actual: At(canvas, x: x + 2, y: y));
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: At(canvas, x: x + 9, y: y));
    }
}
