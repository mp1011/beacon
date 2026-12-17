namespace Beacon.Core.Tests.Commands.World;

public class ParseWorldSecondaryRegionsTests
{
    private const int Tile = 7;

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly Camera _camera = new();

    private static Rectangle Box(int x = 0, int y = 0, int width = 4, int height = 4) =>
        new(x: x, y: y, width: width, height: height);

    private static KeyValuePair<string, byte[]> File(
        string name,
        Rectangle bounds,
        SecondaryLayer? layer = null,
        string sheet = TileSheet.DefaultName) =>
        KeyValuePair.Create(
            key: name + ".secondary",
            value: new WriteSecondaryRegion().Execute(
                new WorldRegion(Name: name, Bounds: bounds, Layer: layer ?? new SecondaryLayer()),
                sheet,
                tileAt: (x, y) => (x, y) == (bounds.X + 2, bounds.Y + 1) ? Tile : 0
            )
        );

    private void Parse(params KeyValuePair<string, byte[]>[] files) =>
        new ParseWorldSecondaryRegions(tileMap: _map, new ReadSecondaryRegion()).Execute(files);

    private IReadOnlyList<LayerPiece> Place(int cameraX = 0, int cameraY = 0)
    {
        _camera.Position.X = cameraX;
        _camera.Position.Y = cameraY;
        return new PlaceLayerTiles(tileMap: _map, _camera).Execute(_map.Layers[0]);
    }

    [Fact]
    public void BuildsALayerAtTheRegionsTopLeftWithItsSettingsAndTiles()
    {
        var layer = new SecondaryLayer(Order: -3, ParallaxX: 0.25, ParallaxY: 0.5, RepeatX: false, RepeatY: false);

        Parse(File(name: "hills", bounds: Box(x: -5, y: -12, width: 10, height: 6), layer: layer));

        var built = Assert.Single(_map.Layers);
        Assert.Equal(expected: -3, actual: built.Order);
        Assert.Equal(expected: 0.25, actual: built.ParallaxX);
        Assert.Equal(expected: 0.5, actual: built.ParallaxY);
        Assert.Equal(expected: new TileCoordinate(X: -5, Y: -12), actual: built.Origin);
        Assert.Equal(expected: (10, 6), actual: (built.WorldWidth, built.WorldHeight));
        Assert.Equal(expected: (10, 6), actual: (built.Width, built.Height));
        Assert.Equal(expected: Tile, actual: built.Tiles[2, 1]);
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
    public void WithoutRepeatTheContentIsDrawnOnceInEachAxis()
    {
        Parse(File(name: "hills", bounds: Box(x: 0, y: 0, width: 4, height: 4), layer: new SecondaryLayer(Order: -1)));

        Assert.Single(Place());
        Assert.Empty(Place(cameraX: 8 * 16));
        Assert.Empty(Place(cameraX: -8 * 16 - Camera.ViewWidth));
        Assert.Empty(Place(cameraY: 8 * 16));
        Assert.Empty(Place(cameraY: -8 * 16 - Camera.ViewHeight));
    }

    [Fact]
    public void RepeatXRepeatsTheContentAcrossTheWorldInThatAxisOnly()
    {
        var layer = new SecondaryLayer(Order: -1, RepeatX: true);
        Parse(File(name: "hills", bounds: Box(x: 0, y: 0, width: 4, height: 4), layer: layer));

        Assert.NotEmpty(Place(cameraX: 1000 * 16));
        Assert.NotEmpty(Place(cameraX: -1000 * 16));
        Assert.Empty(Place(cameraY: 8 * 16));
    }

    [Fact]
    public void RepeatedTilesKeepTheirPhaseAtTheRegion()
    {
        var layer = new SecondaryLayer(Order: -1, RepeatX: true, RepeatY: true);
        Parse(File(name: "hills", bounds: Box(x: 3, y: 5, width: 4, height: 4), layer: layer));

        // The tile painted at (5, 6) shows there, and one region width away.
        var destinations = Place().Select(piece => piece.Destination).ToList();
        Assert.Contains(expected: new PixelRect(X: 5 * 16, Y: 6 * 16, Width: 16, Height: 16), collection: destinations);
        Assert.Contains(expected: new PixelRect(X: 9 * 16, Y: 6 * 16, Width: 16, Height: 16), collection: destinations);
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
