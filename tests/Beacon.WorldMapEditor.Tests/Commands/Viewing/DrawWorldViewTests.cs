namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DrawWorldViewTests
{
    private static readonly Color GroundArt = Color.FromArgb(alpha: 255, red: 250, green: 0, blue: 0);
    private static readonly Color WaterArt = Color.FromArgb(alpha: 255, red: 0, green: 250, blue: 0);

    /// <summary>Draws ground at (0,0), water at (1,0) and nothing at (2,0) on a 4 tile wide canvas.</summary>
    private static Bitmap Draw(int scale, double left = 0)
    {
        var world = TestWorlds.Empty(width: 3, height: 1);
        world.Tiles[0, 0] = WorldTiles.Ground;
        world.Tiles[1, 0] = WorldTiles.Water;

        // Each tile's art is one color, unlike its flat color, so a test can tell which was drawn.
        var sheet = new Bitmap(width: 256, height: 32);
        using (var graphics = Graphics.FromImage(sheet))
        {
            using var ground = new SolidBrush(GroundArt);
            using var water = new SolidBrush(WaterArt);
            graphics.FillRectangle(brush: ground, x: 0, y: 0, width: 16, height: 16);
            graphics.FillRectangle(brush: water, x: 16, y: 16, width: 16, height: 16);
        }

        using var images = new WorldImages { TileSheet = sheet, Overview = new RenderWorldOverview().Execute(world) };
        var canvas = new Bitmap(width: 4 * scale, height: 2 * scale);
        using var target = Graphics.FromImage(canvas);
        new DrawWorldView(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            world,
            view: new WorldView { Scale = scale, Left = left }
        );
        return canvas;
    }

    /// <summary>The color in the middle of the screen's tile-sized square.</summary>
    private static Color Middle(Bitmap canvas, int column, int row, int scale) =>
        canvas.GetPixel(x: column * scale + scale / 2, y: row * scale + scale / 2);

    [Fact]
    public void DrawsFlatColorsWhenZoomedOut()
    {
        const int scale = DrawWorldView.ArtScale - 1;

        using var canvas = Draw(scale);

        Assert.Equal(expected: RenderWorldOverview.GroundColor, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: RenderWorldOverview.WaterColor, actual: Middle(canvas, column: 1, row: 0, scale));
        Assert.Equal(expected: RenderWorldOverview.EmptyColor, actual: Middle(canvas, column: 2, row: 0, scale));
        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 3, row: 0, scale));
        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 0, row: 1, scale));
    }

    [Theory]
    [InlineData(DrawWorldView.ArtScale)]
    [InlineData(40)]
    public void DrawsTileArtWhenZoomedIn(int scale)
    {
        using var canvas = Draw(scale);

        Assert.Equal(expected: GroundArt, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: WaterArt, actual: Middle(canvas, column: 1, row: 0, scale));
        Assert.Equal(expected: RenderWorldOverview.EmptyColor, actual: Middle(canvas, column: 2, row: 0, scale));
        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 3, row: 0, scale));
    }

    [Fact]
    public void DrawsTheArtOfAnyTile()
    {
        const int scale = DrawWorldView.ArtScale * 2;
        var world = TestWorlds.Empty(width: 1, height: 1);
        world.Tiles[0, 0] = 3;
        using var sheet = new Bitmap(width: 256, height: 16);
        using (var graphics = Graphics.FromImage(sheet))
        {
            using var art = new SolidBrush(GroundArt);
            graphics.FillRectangle(brush: art, x: 32, y: 0, width: 16, height: 16);
        }

        using var images = new WorldImages { TileSheet = sheet };
        using var canvas = new Bitmap(width: scale, height: scale);
        using var target = Graphics.FromImage(canvas);

        new DrawWorldView(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            world,
            view: new WorldView { Scale = scale }
        );

        Assert.Equal(expected: GroundArt, actual: Middle(canvas, column: 0, row: 0, scale));
    }

    [Theory]
    [InlineData(DrawWorldView.ArtScale - 1)]
    [InlineData(DrawWorldView.ArtScale * 2)]
    public void DrawsOnlyThePannedPart(int scale)
    {
        using var canvas = Draw(scale, left: 1);

        var expected = scale < DrawWorldView.ArtScale ? RenderWorldOverview.WaterColor : WaterArt;
        Assert.Equal(expected, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 2, row: 0, scale));
    }
}
