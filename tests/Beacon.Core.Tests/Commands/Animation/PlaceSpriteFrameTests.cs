namespace Beacon.Core.Tests.Commands.Animation;

public class PlaceSpriteFrameTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };

    [Fact]
    public void AHeroFrameIsDrawnAtTrueSizeWithItsOriginOnThePlayersPosition()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 32, Y: 0, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 48)
        );

        var target = new PlaceSpriteFrame().Execute(body: _player, frame);

        Assert.Equal(expected: new PixelRect(X: 84, Y: 2, Width: 32, Height: 48), actual: target);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnOffsetMovesTheFrameAwayFromThePosition(bool mirrored)
    {
        var frame = TestSpriteSheets.Boxed(width: 10, height: 10);

        var place = new PlaceSpriteFrame().Execute(body: _player, frame, mirrored);
        var moved = new PlaceSpriteFrame().Execute(
            body: _player,
            frame,
            mirrored,
            offset: new PixelPoint(X: -3, Y: 7)
        );

        Assert.Equal(expected: place with { X = place.X - 3, Y = place.Y + 7 }, actual: moved);
    }

    [Fact]
    public void FramesWithTheSameOriginDrawAtTheSamePlaceWhateverTheirHitbox()
    {
        var idle = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 48)
        );
        var jump = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 96, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 11, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 48)
        );

        Assert.Equal(
            expected: new PlaceSpriteFrame().Execute(body: _player, frame: idle),
            actual: new PlaceSpriteFrame().Execute(body: _player, frame: jump)
        );
    }

    [Fact]
    public void AMirroredFrameIsPlacedAsFarRightOfTheOriginAsItWasLeft()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 10, Y: 48)
        );

        var target = new PlaceSpriteFrame().Execute(body: _player, frame, mirrored: true);

        // Unmirrored, the region spans 10 px left of the origin to 22 px right of it.
        Assert.Equal(expected: new PixelRect(X: 78, Y: 2, Width: 32, Height: 48), actual: target);
    }

    [Fact]
    public void AFrameIsNeverScaledToTheBodyWhateverItsHitboxSize()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 64, Height: 96),
            Hitbox: new PixelRect(X: 20, Y: 44, Width: 24, Height: 48),
            Origin: new PixelPoint(X: 32, Y: 96)
        );

        var target = new PlaceSpriteFrame().Execute(body: _player, frame);

        Assert.Equal(expected: new PixelRect(X: 68, Y: -46, Width: 64, Height: 96), actual: target);
    }
}
