namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class LocateEnemyArtTests
{
    [Theory]
    [InlineData(20, 30)]
    [InlineData(19, 7)] // an odd overhang, which the game rounds
    [InlineData(5, 40)]
    public void StandsWhereTheGamePlacesIt(int hitboxWidth, int hitboxHeight)
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 3, Y: 4, Width: 48, Height: 50),
            Hitbox: new PixelRect(X: 10, Y: 6, Width: hitboxWidth, Height: hitboxHeight),
            Origin: new PixelPoint(X: 21, Y: 36)
        );
        var tile = new TileCoordinate(X: 12, Y: -10);
        var orc = new OrcTemplate().Create();
        orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [orc.Sprite.Animation] = [[frame]],
            }),
        ];
        new PlaceOnTile().Execute(body: orc, tile);
        var inGame = new PlaceSpriteFrame().Execute(body: orc, frame);

        // At this scale a screen pixel is a world pixel.
        var located = new LocateEnemyArt().Execute(TestEditing.View(scale: TileMap.TileSize), tile, frame);

        Assert.Equal(expected: new RectangleF(inGame.X, inGame.Y, inGame.Width, inGame.Height), actual: located);
    }

    [Fact]
    public void ScalesWithTheMap()
    {
        using var images = TestEditing.EnemyImages();
        var tile = new TileCoordinate(X: 12, Y: 10);
        var frame = images.EnemyArt["grub"].Frame;

        var full = new LocateEnemyArt().Execute(TestEditing.View(scale: 16), tile, frame);
        var half = new LocateEnemyArt().Execute(TestEditing.View(scale: 8), tile, frame);

        var halved = new RectangleF(
            x: full.X / 2,
            y: full.Y / 2,
            width: full.Width / 2,
            height: full.Height / 2
        );
        Assert.Equal(expected: halved, actual: half);
    }
}
