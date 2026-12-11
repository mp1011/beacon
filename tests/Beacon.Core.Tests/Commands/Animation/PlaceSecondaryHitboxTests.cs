namespace Beacon.Core.Tests.Commands.Animation;

public class PlaceSecondaryHitboxTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly PlaceSecondaryHitbox _place = new(new PlaceSpriteFrame());

    /// <summary>Drawn at true size, the region's top-left is at (84,2) facing right.</summary>
    private static readonly SpriteFrame Frame = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 32, Height: 48),
        Hitbox: new PixelRect(X: 10, Y: 24, Width: 12, Height: 24),
        Origin: new PixelPoint(X: 16, Y: 48)
    ) { SecondaryHitbox = new PixelRect(X: 24, Y: 20, Width: 6, Height: 8) };

    [Fact]
    public void ItSitsWhereItIsDrawnOnTheArt() =>
        Assert.Equal(
            expected: new PixelRect(X: 108, Y: 22, Width: 6, Height: 8),
            actual: _place.Execute(body: _player, Frame)
        );

    [Fact]
    public void MirroringPutsItAsFarLeftOfTheOriginAsItWasRight() =>
        Assert.Equal(
            expected: new PixelRect(X: 86, Y: 22, Width: 6, Height: 8),
            actual: _place.Execute(body: _player, Frame, mirrored: true)
        );

    [Fact]
    public void ItIsNeverScaledWhateverTheFramesHitboxSize()
    {
        var large = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 64, Height: 96),
            Hitbox: new PixelRect(X: 20, Y: 48, Width: 24, Height: 48),
            Origin: new PixelPoint(X: 32, Y: 96)
        ) { SecondaryHitbox = new PixelRect(
                X: 48,
                Y: 40,
                Width: 12,
                Height: 16
            ) };

        Assert.Equal(
            expected: new PixelRect(X: 116, Y: -6, Width: 12, Height: 16),
            actual: _place.Execute(body: _player, frame: large)
        );
    }

    [Fact]
    public void AFrameWithoutOneHasNone() =>
        Assert.Null(_place.Execute(body: _player, frame: Frame with { SecondaryHitbox = null }));
}
