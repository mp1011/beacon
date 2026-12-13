namespace Beacon.Core.Tests.Commands.View;

public class PlaceLayerTilesTests
{
    /// <summary>Cell GD of the stand-in sheet: column 4, row 7.</summary>
    private const int Gd = 52;

    private const int Gf = 54;

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly Camera _camera = new();

    private static TileLayer Layer(
        int[,]? tiles = null,
        double parallax = 1,
        int originX = 0,
        int originY = 0,
        int worldWidth = 1,
        int worldHeight = 1) =>
        new(
            Order: -1,
            ParallaxX: parallax,
            ParallaxY: parallax,
            Origin: new TileCoordinate(X: originX, Y: originY),
            WorldWidth: worldWidth,
            WorldHeight: worldHeight,
            Tiles: tiles ?? new[,] { { Gd } }
        );

    private IReadOnlyList<LayerPiece> Place(TileLayer layer, int cameraX = 0, int cameraY = 0)
    {
        _camera.Position.X = cameraX;
        _camera.Position.Y = cameraY;
        return new PlaceLayerTiles(tileMap: _map, _camera).Execute(layer);
    }

    private static LayerPiece Piece((int X, int Y) source, PixelRect destination, (int X, int Y) light) =>
        new(
            Source: new PixelRect(source.X, source.Y, destination.Width, destination.Height),
            destination,
            LightTile: new TileCoordinate(light.X, light.Y)
        );

    private static PixelRect Rect(int x, int y, int width, int height) => new(X: x, Y: y, width, height);

    [Fact]
    public void ATileOnTheMainGridIsDrawnWholeFromItsSheetCell()
    {
        var pieces = Place(Layer(originX: 2, originY: 3));

        var whole = Piece(source: (48, 96), destination: Rect(x: 32, y: 48, width: 16, height: 16), light: (2, 3));
        Assert.Equal(expected: [whole], actual: pieces);
    }

    [Fact]
    public void AHalfSpeedLayerMovesHalfAsFarAsTheCameraAndIsCutAtTheMainTileBorders()
    {
        // The camera moved (20,12), the layer scrolled (10,6), so on the Main Layer it sits (10,6) further on.
        var pieces = Place(Layer(parallax: 0.5), cameraX: 20, cameraY: 12);

        Assert.Equal(
            expected:
            [
                Piece(source: (48, 96), destination: Rect(x: 10, y: 6, width: 6, height: 10), light: (0, 0)),
                Piece(source: (54, 96), destination: Rect(x: 16, y: 6, width: 10, height: 10), light: (1, 0)),
                Piece(source: (48, 106), destination: Rect(x: 10, y: 16, width: 6, height: 6), light: (0, 1)),
                Piece(source: (54, 106), destination: Rect(x: 16, y: 16, width: 10, height: 6), light: (1, 1)),
            ],
            actual: pieces
        );
    }

    [Fact]
    public void ALayerFasterThanTheCameraMovesAheadOfTheMainLayer()
    {
        var pieces = Place(Layer(parallax: 1.2, originX: 10), cameraX: 100);

        // Scrolled 120 while the camera moved 100: 20 pixels left of its place on the Main Layer.
        Assert.Equal(expected: 140, actual: pieces.Min(piece => piece.Destination.X));
    }

    [Fact]
    public void ScrollingRoundsDownLeftOfTheOrigin()
    {
        var pieces = Place(Layer(parallax: 0.5), cameraX: -5);

        Assert.Equal(expected: [-2, 0], actual: pieces.Select(piece => piece.Destination.X));
        Assert.Equal(expected: [-1, 0], actual: pieces.Select(piece => piece.LightTile.X));
    }

    [Fact]
    public void ThePatternRepeatsOverTheWorldSizeAndNoFurther()
    {
        var checker = new[,] { { Gd, Gf }, { Gf, 0 } };

        var pieces = Place(Layer(tiles: checker, worldWidth: 3, worldHeight: 4));

        Assert.Equal(
            expected:
            [
                (0, 0, 48), (16, 0, 80), (32, 0, 48),
                (0, 16, 80), (32, 16, 80),
                (0, 32, 48), (16, 32, 80), (32, 32, 48),
                (0, 48, 80), (32, 48, 80),
            ],
            actual: pieces.Select(piece => (piece.Destination.X, piece.Destination.Y, piece.Source.X))
        );
    }

    [Fact]
    public void OnlyTilesTheCameraSeesAreDrawn()
    {
        var pieces = Place(Layer(worldWidth: 1000, worldHeight: 1000), cameraX: 320, cameraY: 160);

        var rows = (Camera.ViewHeight + TileMap.TileSize - 1) / TileMap.TileSize;
        Assert.Equal(expected: 20 * rows, actual: pieces.Count);
        Assert.Equal(expected: 320, actual: pieces.Min(piece => piece.Destination.X));
        Assert.Equal(expected: 160, actual: pieces.Min(piece => piece.Destination.Y));
    }

    [Fact]
    public void ALayerOutOfViewDrawsNothing() => Assert.Empty(Place(Layer(originX: 100)));
}
