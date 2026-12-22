namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class DrawWorldBeaconsTests
{
    /// <summary>One Beacon on tile (50,50) on a plain blue canvas, one pixel a tile.</summary>
    private static Bitmap Draw(EditorMode mode)
    {
        var bands = new DarkLevelBands();
        new ParseDarkLevelBands(bands).Execute(TestEditing.BandsJson());
        var state = new EditorState { Mode = mode };
        state.Beacons.Add(new TileCoordinate(X: 50, Y: 50));
        var canvas = new Bitmap(width: 100, height: 100);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        new DrawWorldBeacons(darkLevelBands: bands, new WorldImages(), new LocateBeaconArt())
            .Execute(graphics, state, TestEditing.View());
        return canvas;
    }

    [Fact]
    public void MarksTheBeaconAndCirclesItWhereTheLastDarkLevelStarts()
    {
        using var canvas = Draw(EditorMode.Beacons);

        var reach = DrawWorldBeacons.ReachColor.ToArgb();
        Assert.Equal(expected: reach, actual: canvas.GetPixel(x: 80, y: 50).ToArgb());
        Assert.Equal(expected: reach, actual: canvas.GetPixel(x: 50, y: 20).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 70, y: 50).ToArgb());
        Assert.NotEqual(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 50, y: 50).ToArgb());
    }

    [Theory]
    [InlineData(EditorMode.Regions)]
    public void DrawsNothingInOtherModes(EditorMode mode)
    {
        using var canvas = Draw(mode);

        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 80, y: 50).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 50, y: 50).ToArgb());
    }

    /// <summary>A Beacon on tile (12,10) on a blue canvas, 16 pixels a tile, with the tests' red sprite.</summary>
    private static Bitmap DrawSprite(
        double scale = 16,
        int selected = -1,
        EditorMode mode = EditorMode.Beacons,
        WorldTiles? world = null)
    {
        var bands = new DarkLevelBands();
        new ParseDarkLevelBands(bands).Execute(TestEditing.BandsJson());
        using var images = TestEditing.BeaconImages();
        var state = new EditorState { Mode = mode, SelectedBeacon = selected, World = world };
        state.Beacons.Add(new TileCoordinate(X: 12, Y: 10));
        var canvas = new Bitmap(width: 400, height: 300);
        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.Blue);
        new DrawWorldBeacons(darkLevelBands: bands, images, new LocateBeaconArt())
            .Execute(graphics, state, TestEditing.View(scale));
        return canvas;
    }

    [Fact]
    public void DrawsTheSpriteAtItsPlace()
    {
        using var canvas = DrawSprite();

        var red = Color.Red.ToArgb();
        Assert.Equal(expected: red, actual: canvas.GetPixel(x: 170, y: 154).ToArgb());
        Assert.Equal(expected: red, actual: canvas.GetPixel(x: 229, y: 245).ToArgb());
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 165, y: 200).ToArgb());
    }

    [Fact]
    public void DrawsALaterPartOverAnEarlierOne()
    {
        var bands = new DarkLevelBands();
        new ParseDarkLevelBands(bands).Execute(TestEditing.BandsJson());
        using var images = TestEditing.BeaconImages();
        using (var sheet = Graphics.FromImage(images.BeaconSheet!))
        {
            sheet.FillRectangle(Brushes.Lime, x: 0, y: 0, width: 16, height: 16);
        }

        var corner = images.BeaconParts[0].Frame with
        {
            Region = new PixelRect(X: 0, Y: 0, Width: 16, Height: 16),
            Origin = default,
        };
        images.BeaconParts = [.. images.BeaconParts, new BeaconArtPart(Frame: corner, FromTileCentre: default)];
        var state = new EditorState { Mode = EditorMode.Tiles };
        state.Beacons.Add(new TileCoordinate(X: 12, Y: 10));
        using var canvas = new Bitmap(width: 400, height: 300);
        using var graphics = Graphics.FromImage(canvas);

        new DrawWorldBeacons(darkLevelBands: bands, images, new LocateBeaconArt())
            .Execute(graphics, state, TestEditing.View(scale: 16));

        // The tile's centre is at (200,168), inside the first part, and the second hangs from it.
        Assert.Equal(expected: Color.Lime.ToArgb(), actual: canvas.GetPixel(x: 204, y: 172).ToArgb());
        Assert.Equal(expected: Color.Red.ToArgb(), actual: canvas.GetPixel(x: 190, y: 172).ToArgb());
    }

    [Theory]
    [InlineData(EditorMode.Beacons, WorldTiles.Ground)]
    [InlineData(EditorMode.Tiles, WorldTiles.Ground)]
    [InlineData(EditorMode.Tiles, WorldTiles.Water)]
    public void DrawsTheSpriteBehindTheSolidTiles(EditorMode mode, int id)
    {
        // Tile (11,12) covers screen pixels (176,192)-(192,208), inside the sprite.
        var tiles = new int[25, 20];
        tiles[11, 12] = id;

        using var canvas = DrawSprite(mode: mode, world: new WorldTiles(TopY: 0, Tiles: tiles));

        var blue = Color.Blue.ToArgb();
        var red = Color.Red.ToArgb();
        Assert.Equal(expected: blue, actual: canvas.GetPixel(x: 176, y: 192).ToArgb());
        Assert.Equal(expected: blue, actual: canvas.GetPixel(x: 191, y: 207).ToArgb());
        Assert.Equal(expected: red, actual: canvas.GetPixel(x: 175, y: 192).ToArgb());
        Assert.Equal(expected: red, actual: canvas.GetPixel(x: 192, y: 207).ToArgb());
    }

    [Fact]
    public void ShowsOnlyTheSpriteInTilesMode()
    {
        using var canvas = DrawSprite(selected: 0, mode: EditorMode.Tiles);

        Assert.Equal(expected: Color.Red.ToArgb(), actual: canvas.GetPixel(x: 200, y: 200).ToArgb());
        // No selection outline, though the Beacon is selected.
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: canvas.GetPixel(x: 167, y: 200).ToArgb());
    }

    [Fact]
    public void KeepsADotWhenTheSpriteIsTooSmallToSee()
    {
        using var canvas = DrawSprite(scale: 1);

        // The sprite would be 4 by 6 pixels about the tile centre (12.5,10.5).
        Assert.Equal(expected: DrawWorldBeacons.ReachColor.ToArgb(), actual: canvas.GetPixel(x: 15, y: 10).ToArgb());
    }

    [Fact]
    public void OutlinesTheSelectedBeacon()
    {
        using var plain = DrawSprite();
        using var selected = DrawSprite(selected: 0);

        var outline = DrawWorldBeacons.SelectionColor.ToArgb();
        Assert.Equal(expected: Color.Blue.ToArgb(), actual: plain.GetPixel(x: 167, y: 200).ToArgb());
        Assert.Equal(expected: outline, actual: selected.GetPixel(x: 167, y: 200).ToArgb());
    }
}
