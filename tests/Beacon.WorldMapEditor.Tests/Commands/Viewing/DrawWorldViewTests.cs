namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class DrawWorldViewTests
{
    private static readonly Color GroundArt = Color.FromArgb(alpha: 255, red: 250, green: 0, blue: 0);
    private static readonly Color WaterArt = Color.FromArgb(alpha: 255, red: 0, green: 250, blue: 0);

    /// <summary>A state showing the world, whose sets are described as 16 column sheets of the ids 1 to 32.</summary>
    private static EditorState StateOf(WorldTiles world, params string[] otherSets)
    {
        var state = new EditorState { World = world };
        state.TileSheet = SheetOf(TileSheet.DefaultName);
        foreach (var name in otherSets)
        {
            state.TileSetNames.Add(name);
            state.TileSets[name] = SheetOf(name);
        }

        return state;
    }

    private static TileSheet SheetOf(string name) => new(
        Name: name,
        Image: name + ".pixels.png",
        Columns: 16,
        Types: Enumerable.Range(start: 1, count: 32).ToDictionary(
            keySelector: id => id,
            elementSelector: _ => TileType.Solid
        )
    );

    private static DrawWorldView View(WorldImages images) =>
        new(images, locateArt: new LocateTileArt(images), findTileType: new FindWorldTileType());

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
        View(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            StateOf(world),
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

        View(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            StateOf(world),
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

    [Fact]
    public void DrawsATileWithTheArtOfItsOwnSet()
    {
        const int scale = DrawWorldView.ArtScale * 2;
        var world = TestWorlds.Empty(width: 2, height: 1);
        world.Tiles[0, 0] = TileId.Pack(slot: 1, cell: 2);
        world.Tiles[1, 0] = 2;
        using var rock = new Bitmap(width: 256, height: 32);
        using var tiles = new Bitmap(width: 256, height: 32);
        Fill(sheet: rock, cell: 2, color: WaterArt);
        Fill(sheet: tiles, cell: 2, color: GroundArt);
        using var images = new WorldImages { TileSheet = tiles };
        images.TileSetImages["rock"] = rock;
        using var canvas = new Bitmap(width: 2 * scale, height: scale);
        using var target = Graphics.FromImage(canvas);

        View(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            StateOf(world, "rock"),
            view: new WorldView { Scale = scale }
        );

        Assert.Equal(expected: WaterArt, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: GroundArt, actual: Middle(canvas, column: 1, row: 0, scale));
        images.TileSetImages.Clear();
    }

    [Fact]
    public void KeepsWaterAndGroundColorsForTilesOfOtherSetsWhenZoomedOut()
    {
        const int scale = DrawWorldView.ArtScale - 1;
        var world = TestWorlds.Empty(width: 2, height: 1);
        world.Tiles[0, 0] = TileId.Pack(slot: 1, cell: WorldTiles.Water);
        world.Tiles[1, 0] = WorldTiles.Water;
        using var images = new WorldImages { Overview = new RenderWorldOverview().Execute(world) };
        using var canvas = new Bitmap(width: 2 * scale, height: scale);
        using var target = Graphics.FromImage(canvas);

        View(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            StateOf(world, "rock"),
            view: new WorldView { Scale = scale }
        );

        Assert.Equal(expected: RenderWorldOverview.GroundColor, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: RenderWorldOverview.WaterColor, actual: Middle(canvas, column: 1, row: 0, scale));
    }

    /// <summary>Scaled art keeps the sheet's own colors, as in the game, at whole and fractional scales.</summary>
    [Theory]
    [InlineData(8)]
    [InlineData(12.5)]
    [InlineData(32)]
    [InlineData(50)]
    public void DrawsScaledArtWithoutBlendingColors(double scale)
    {
        var world = TestWorlds.Empty(width: 2, height: 2);
        foreach (var (x, y) in new[] { (0, 0), (1, 0), (0, 1), (1, 1) })
        {
            world.Tiles[x, y] = WorldTiles.Ground;
        }

        using var sheet = new Bitmap(width: 256, height: 32);
        for (var x = 0; x < 16; x++)
        {
            for (var y = 0; y < 16; y++)
            {
                sheet.SetPixel(x, y, color: (x + y) % 2 == 0 ? GroundArt : WaterArt);
            }
        }

        using var images = new WorldImages { TileSheet = sheet };
        using var canvas = new Bitmap(width: (int)(2 * scale), height: (int)(2 * scale));
        using var target = Graphics.FromImage(canvas);
        View(images).Execute(
            graphics: target,
            canvas: canvas.Size,
            StateOf(world),
            view: new WorldView { Scale = scale }
        );

        var colors = new HashSet<Color>();
        for (var x = 0; x < canvas.Width; x++)
        {
            for (var y = 0; y < canvas.Height; y++)
            {
                colors.Add(canvas.GetPixel(x, y));
            }
        }

        Assert.Empty(colors.Except([GroundArt, WaterArt]));
    }

    /// <summary>
    /// Draws, in View Light Levels mode, a solid tile at (0,0), a platform at (1,0), a window at (2,0) and nothing at
    /// (3,0), over a light picture of one color a tile, on a 5 tile wide canvas.
    /// </summary>
    private static Bitmap DrawLight(int scale, Color[] levels, bool withPicture = true)
    {
        var state = TestEditing.LightState(width: 4, height: 1);
        state.Mode = EditorMode.ViewLightLevels;
        state.World!.Tiles[0, 0] = 1;
        state.World.Tiles[1, 0] = 3;
        state.World.Tiles[2, 0] = 2;
        var sheet = new Bitmap(width: 256, height: 16);
        foreach (var cell in new[] { 1, 2, 3 })
        {
            Fill(sheet, cell, color: GroundArt);
        }

        var picture = new Bitmap(width: 4, height: 1);
        for (var x = 0; x < 4; x++)
        {
            picture.SetPixel(x, y: 0, color: levels[x]);
        }

        using var images = new WorldImages
        {
            TileSheet = sheet,
            Overview = new RenderWorldOverview().Execute(state.World),
            LightLevels = withPicture ? picture : null,
        };
        var canvas = new Bitmap(width: 5 * scale, height: scale);
        using var target = Graphics.FromImage(canvas);
        View(images).Execute(graphics: target, canvas: canvas.Size, state, view: new WorldView { Scale = scale });
        return canvas;
    }

    private static readonly Color[] Levels =
    [
        Color.FromArgb(alpha: 255, red: 1, green: 2, blue: 3),
        Color.FromArgb(alpha: 255, red: 4, green: 5, blue: 6),
        Color.FromArgb(alpha: 255, red: 7, green: 8, blue: 9),
        Color.FromArgb(alpha: 255, red: 10, green: 11, blue: 12),
    ];

    [Fact]
    public void ShowsTheLightPictureWhenZoomedOutInViewLightLevels()
    {
        const int scale = DrawWorldView.ArtScale - 1;

        using var canvas = DrawLight(scale, Levels);

        for (var column = 0; column < 4; column++)
        {
            Assert.Equal(expected: Levels[column].ToArgb(), actual: Middle(canvas, column, row: 0, scale).ToArgb());
        }

        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 4, row: 0, scale));
    }

    [Fact]
    public void DrawsOnlySolidAndWindowArtOverTheLightPictureWhenZoomedIn()
    {
        const int scale = DrawWorldView.ArtScale * 2;

        using var canvas = DrawLight(scale, Levels);

        Assert.Equal(expected: GroundArt, actual: Middle(canvas, column: 0, row: 0, scale));
        Assert.Equal(expected: Levels[1].ToArgb(), actual: Middle(canvas, column: 1, row: 0, scale).ToArgb());
        Assert.Equal(expected: GroundArt, actual: Middle(canvas, column: 2, row: 0, scale));
        Assert.Equal(expected: Levels[3].ToArgb(), actual: Middle(canvas, column: 3, row: 0, scale).ToArgb());
    }

    [Theory]
    [InlineData(DrawWorldView.ArtScale - 1)]
    [InlineData(DrawWorldView.ArtScale * 2)]
    public void ShowsNoTilesUntilTheLightPictureIsRendered(int scale)
    {
        using var canvas = DrawLight(scale, Levels, withPicture: false);

        Assert.Equal(expected: DrawWorldView.BackgroundColor, actual: Middle(canvas, column: 1, row: 0, scale));
    }

    private static void Fill(Bitmap sheet, int cell, Color color)
    {
        using var graphics = Graphics.FromImage(sheet);
        using var brush = new SolidBrush(color);
        graphics.FillRectangle(brush, x: (cell - 1) % 16 * 16, y: (cell - 1) / 16 * 16, width: 16, height: 16);
    }
}
