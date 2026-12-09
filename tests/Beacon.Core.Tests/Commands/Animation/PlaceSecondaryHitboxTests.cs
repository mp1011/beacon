namespace Beacon.Core.Tests.Commands.Animation;

public class PlaceSecondaryHitboxTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };
    private readonly PlaceSecondaryHitbox _place = new(new PlaceSpriteFrame());

    /// <summary>Drawn at true size, the region's top-left is at (84,2) facing right.</summary>
    private static readonly SpriteFrame Frame = new(
        new PixelRect(0, 0, 32, 48),
        new PixelRect(10, 24, 12, 24),
        new PixelPoint(16, 48)) { SecondaryHitbox = new PixelRect(24, 20, 6, 8) };

    [Fact]
    public void ItSitsWhereItIsDrawnOnTheArt() =>
        Assert.Equal(new PixelRect(108, 22, 6, 8), _place.Execute(_player, Frame));

    [Fact]
    public void MirroringPutsItAsFarLeftOfTheOriginAsItWasRight() =>
        Assert.Equal(new PixelRect(86, 22, 6, 8), _place.Execute(_player, Frame, mirrored: true));

    [Fact]
    public void ItIsNeverScaledWhateverTheFramesHitboxSize()
    {
        var large = new SpriteFrame(
            new PixelRect(0, 0, 64, 96),
            new PixelRect(20, 48, 24, 48),
            new PixelPoint(32, 96)) { SecondaryHitbox = new PixelRect(48, 40, 12, 16) };

        Assert.Equal(new PixelRect(116, -6, 12, 16), _place.Execute(_player, large));
    }

    [Fact]
    public void AFrameWithoutOneHasNone() =>
        Assert.Null(_place.Execute(_player, Frame with { SecondaryHitbox = null }));
}
