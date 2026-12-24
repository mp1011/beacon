namespace Beacon.Core.Tests.Commands.World;

public class ParseWorldSecondaryRegionsTests
{
    private const int Tile = 7;

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly Camera _camera = new();

    private static Rectangle Box(int x = 0, int y = 0, int width = 4, int height = 4) =>
        new(x: x, y: y, width: width, height: height);

    /// <summary>A file whose painted tiles are the cells of <paramref name="painted"/> from (x, y) in world tiles.</summary>
    private static KeyValuePair<string, byte[]> File(
        string name,
        Rectangle bounds,
        SecondaryLayer? layer = null,
        string sheet = TileSheet.DefaultName,
        int paintX = 2,
        int paintY = 1,
        int[,]? painted = null,
        Func<int, int, bool>? maskAt = null)
    {
        var cells = painted ?? new[,] { { Tile } };
        return KeyValuePair.Create(
            key: name + ".secondary",
            value: new WriteSecondaryRegion().Execute(
                new WorldRegion(Name: name, Bounds: bounds, Layer: layer ?? new SecondaryLayer()),
                sheets: [sheet],
                tiles: (
                    from column in Enumerable.Range(start: 0, count: cells.GetLength(0))
                    from row in Enumerable.Range(start: 0, count: cells.GetLength(1))
                    select (Column: column, Row: row)
                ).ToDictionary(
                    keySelector: cell => new TileCoordinate(
                        X: bounds.X + paintX + cell.Column,
                        Y: bounds.Y + paintY + cell.Row
                    ),
                    elementSelector: cell => cells[cell.Column, cell.Row]
                ),
                mask: maskAt is null
                    ? null
                    : (
                        from x in Enumerable.Range(start: bounds.X, count: bounds.Width)
                        from y in Enumerable.Range(start: bounds.Y, count: bounds.Height)
                        where maskAt(arg1: x, arg2: y)
                        select new TileCoordinate(x, y)
                    ).ToHashSet()
            )
        );
    }

    private void Parse(params KeyValuePair<string, byte[]>[] files) =>
        new ParseWorldSecondaryRegions(tileMap: _map, new ReadSecondaryRegion()).Execute(files);

    private IReadOnlyList<LayerPiece> Place(int cameraX = 0, int cameraY = 0)
    {
        _camera.Position.X = cameraX;
        _camera.Position.Y = cameraY;
        return new PlaceLayerTiles(tileMap: _map, _camera).Execute(_map.Layers[0]);
    }

    /// <summary>Every tile of a block of columns and rows, in world tiles.</summary>
    private static HashSet<(int X, int Y)> Block(int x, int width, int y, int height) =>
    [
        .. from column in Enumerable.Range(start: x, count: width)
            from row in Enumerable.Range(start: y, count: height)
            select (column, row),
    ];

    /// <summary>The tiles (x, y in world tiles) a layer draws with the camera at the region's top-left, parallax 1.</summary>
    private HashSet<(int X, int Y)> Drawn(Rectangle region)
    {
        var pieces = Place(cameraX: region.X * 16, cameraY: region.Y * 16);
        return [.. pieces.Select(piece => (piece.Destination.X / 16, piece.Destination.Y / 16))];
    }

    [Fact]
    public void BuildsALayerAnchoredAtTheRegionsTopLeftWithItsSettingsAndTheTileBounds()
    {
        var layer = new SecondaryLayer(Order: -3, ParallaxX: 0.25, ParallaxY: 0.5, RepeatX: false, RepeatY: false);

        Parse(File(name: "hills", bounds: Box(x: -5, y: -12, width: 10, height: 6), layer: layer));

        var built = Assert.Single(_map.Layers);
        Assert.Equal(expected: -3, actual: built.Order);
        Assert.Equal(expected: 0.25, actual: built.ParallaxX);
        Assert.Equal(expected: 0.5, actual: built.ParallaxY);
        Assert.Equal(expected: new TileCoordinate(X: -5, Y: -12), actual: built.Anchor);
        Assert.Equal(expected: new TileCoordinate(X: -3, Y: -11), actual: built.Origin);
        Assert.Equal(expected: (1, 1), actual: (built.WorldWidth, built.WorldHeight));
        Assert.Equal(expected: Tile, actual: built.Tiles[0, 0]);
    }

    [Fact]
    public void TilesOnMaskedMainLayerTilesAreNotDrawnAndOthersAre()
    {
        var region = Box(x: 4, y: 4, width: 4, height: 4);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true, RepeatY: true);
        Parse(File(name: "house", bounds: region, layer: layer, maskAt: (x, _) => x < 6));

        Assert.Equal(expected: Block(x: 6, width: 2, y: 4, height: 4), actual: Drawn(region));
    }

    [Fact]
    public void TheMaskStaysOnTheMainLayerWhileParallaxMovesTheTiles()
    {
        var region = Box(x: 0, y: 0, width: 8, height: 8);
        var layer = new SecondaryLayer(Order: -1, ParallaxX: 0.5, RepeatX: true, RepeatY: true);
        Parse(File(name: "house", bounds: region, layer: layer, maskAt: (x, _) => x == 3));

        var drawn = Place(cameraX: 4 * 16);

        Assert.DoesNotContain(collection: drawn, filter: piece => piece.LightTile.X == 3);
        Assert.Contains(collection: drawn, filter: piece => piece.LightTile.X == 4);
    }

    [Fact]
    public void TilesOutsideTheRegionAreAlwaysMaskedEvenWithoutAStoredMask()
    {
        var region = Box(x: 4, y: 4, width: 4, height: 4);
        var layer = new SecondaryLayer(Order: -1, ParallaxX: 0.5, ParallaxY: 0.5, RepeatX: true, RepeatY: true);
        Parse(File(name: "house", bounds: region, layer: layer));

        var drawn = Place(cameraX: 0, cameraY: 0);

        Assert.NotEmpty(drawn);
        Assert.All(
            collection: drawn,
            action: piece => Assert.True(region.Contains(x: piece.LightTile.X, y: piece.LightTile.Y))
        );
    }

    [Fact]
    public void LayersComeBackToFrontByOrder()
    {
        Parse(
            File(name: "front", bounds: Box(), layer: new SecondaryLayer(Order: 1)),
            File(name: "back", bounds: Box(), layer: new SecondaryLayer(Order: -2))
        );

        Assert.Equal(expected: [-2, 1], actual: _map.Layers.Select(layer => layer.Order).ToArray());
    }

    [Fact]
    public void NoFilesLeavesNoLayers()
    {
        _map.Layers = TestTileMaps.WithALayer().Layers;

        Parse();

        Assert.Empty(_map.Layers);
    }

    [Fact]
    public void ARegionWithNothingPaintedMakesNoLayer()
    {
        Parse(File(name: "hills", bounds: Box(), painted: new[,] { { 0 } }));

        Assert.Empty(_map.Layers);
    }

    [Fact]
    public void WithoutRepeatThePatternIsDrawnOnceWhereItWasPainted()
    {
        var region = Box(x: 0, y: 0, width: 8, height: 8);
        Parse(File(name: "hills", bounds: region, layer: new SecondaryLayer(Order: -1)));

        Assert.Equal(expected: [(2, 1)], actual: Drawn(region));
        Assert.Empty(Place(cameraX: 20 * 16));
        Assert.Empty(Place(cameraY: 20 * 16));
    }

    [Fact]
    public void RepeatingBothWaysFillsTheRegionWithThePatternAndNothingOutsideIt()
    {
        var region = Box(x: 10, y: 20, width: 6, height: 4);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true, RepeatY: true);
        Parse(File(name: "hills", bounds: region, layer: layer, painted: new[,] { { 7, 8 }, { 8, 7 } }));

        Assert.Equal(expected: Block(x: 10, width: 6, y: 20, height: 4), actual: Drawn(region));
    }

    [Fact]
    public void RepeatXRepeatsTheRowsOfThePatternAcrossAndDrawsThemOnceDown()
    {
        var region = Box(x: 0, y: 0, width: 6, height: 6);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true);
        Parse(File(name: "hills", bounds: region, layer: layer, painted: new[,] { { 7, 8 }, { 8, 7 } }));

        Assert.Equal(expected: Block(x: 0, width: 6, y: 1, height: 2), actual: Drawn(region));
    }

    [Fact]
    public void RepeatedTilesKeepTheirPhaseWhereThePatternWasPainted()
    {
        // The pattern 7, 8 was painted at columns 1 and 2 of a six wide region.
        var region = Box(x: 3, y: 0, width: 6, height: 4);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true);
        Parse(
            File(name: "hills", bounds: region, layer: layer, paintX: 1, paintY: 0, painted: new[,] { { 7 }, { 8 } })
        );

        var built = Assert.Single(_map.Layers);
        Assert.Equal(expected: new TileCoordinate(X: 3, Y: 0), actual: built.Origin);
        Assert.Equal(expected: 6, actual: built.WorldWidth);
        // Columns 0 and 1 read 8, 7, and the layer repeats them over its six.
        Assert.Equal(expected: [8, 7], actual: new[] { built.Tiles[0, 0], built.Tiles[1, 0] });
    }

    [Fact]
    public void ACopyThatDoesNotFitEndsAtTheRegionsEdge()
    {
        var region = Box(x: 0, y: 0, width: 5, height: 1);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true);
        Parse(
            File(name: "hills", bounds: region, layer: layer, paintX: 0, paintY: 0, painted: new[,] { { 7 }, { 8 } })
        );

        Assert.Equal(expected: Block(x: 0, width: 5, y: 0, height: 1), actual: Drawn(region));
    }

    [Fact]
    public void TheLayerLinesUpWithTheMainLayerWhenTheCameraIsAtTheRegionWhateverItsParallax()
    {
        var region = Box(x: 500, y: -40, width: 8, height: 8);
        var layer = new SecondaryLayer(Order: -1, ParallaxX: 0.5, ParallaxY: 0.25);
        Parse(File(name: "hills", bounds: region, layer: layer));

        var piece = Assert.Single(Place(cameraX: 500 * 16, cameraY: -40 * 16));

        Assert.Equal(
            expected: new PixelRect(X: 502 * 16, Y: -39 * 16, Width: 16, Height: 16),
            actual: piece.Destination
        );
    }

    [Fact]
    public void FromTheRegionTheLayerFallsBehindTheCameraByItsParallax()
    {
        var region = Box(x: 500, y: -40, width: 8, height: 8);
        Parse(File(name: "hills", bounds: region, layer: new SecondaryLayer(Order: -1, ParallaxX: 0.5)));

        // The camera moved 16 pixels right, the layer 8, so it sits 8 further on than where it was.
        var pieces = Place(cameraX: 500 * 16 + 16, cameraY: -40 * 16);

        Assert.Equal(expected: 502 * 16 + 8, actual: pieces.Min(piece => piece.Destination.X));
    }

    [Fact]
    public void ASmallPatternFillsTheLargestRegion()
    {
        const int size = CheckWorldRegionPlacement.MaxSecondarySize;
        var region = Box(x: 0, y: 0, width: size, height: size);
        var layer = new SecondaryLayer(Order: -1, RepeatX: true, RepeatY: true);
        Parse(File(name: "sky", bounds: region, layer: layer));

        var far = (size - 100) * 16;

        Assert.NotEmpty(Place(cameraX: far, cameraY: far));
        Assert.Equal(expected: (1, 1), actual: (_map.Layers[0].Width, _map.Layers[0].Height));
    }

    [Fact]
    public void ATruncatedFileFailsNamingIt()
    {
        var good = File(name: "hills", bounds: Box());
        var broken = KeyValuePair.Create(key: "hills.secondary", value: good.Value[..^3]);

        var error = Assert.Throws<FormatException>(() => Parse(broken));

        Assert.Contains(expectedSubstring: "hills.secondary", actualString: error.Message);
    }

    [Fact]
    public void ARegionOnAMissingSheetFailsNamingTheFile()
    {
        var error = Assert.Throws<FormatException>(() => Parse(File(name: "hills", bounds: Box(), sheet: "gone")));

        Assert.Contains(expectedSubstring: "hills.secondary", actualString: error.Message);
    }
}
