namespace Beacon.Core.Tests.Commands.Animation;

public class PlaceSpriteFrameTests
{
    private readonly Player _player = new() { Position = { X = 100, Y = 50 } };

    [Fact]
    public void AHeroFrameIsDrawnAtTrueSizeWithItsOriginOnThePlayersPosition()
    {
        var frame = new SpriteFrame(new PixelRect(32, 0, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(16, 48));

        var target = new PlaceSpriteFrame().Execute(_player, frame);

        Assert.Equal(new PixelRect(84, 2, 32, 48), target);
    }

    [Fact]
    public void FramesWithTheSameOriginDrawAtTheSamePlaceWhateverTheirHitbox()
    {
        var idle = new SpriteFrame(new PixelRect(0, 0, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(16, 48));
        var jump = new SpriteFrame(new PixelRect(0, 96, 32, 48), new PixelRect(10, 11, 12, 24), new PixelPoint(16, 48));

        Assert.Equal(new PlaceSpriteFrame().Execute(_player, idle), new PlaceSpriteFrame().Execute(_player, jump));
    }

    [Fact]
    public void AMirroredFrameIsPlacedAsFarRightOfTheOriginAsItWasLeft()
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(10, 48));

        var target = new PlaceSpriteFrame().Execute(_player, frame, mirrored: true);

        // Unmirrored, the region spans 10 px left of the origin to 22 px right of it.
        Assert.Equal(new PixelRect(78, 2, 32, 48), target);
    }

    [Fact]
    public void AFrameDrawnAtTwiceThePlayersSizeIsHalvedAroundItsOrigin()
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 64, 96), new PixelRect(20, 44, 24, 48), new PixelPoint(32, 96));

        var target = new PlaceSpriteFrame().Execute(_player, frame);

        Assert.Equal(new PixelRect(84, 2, 32, 48), target);
    }
}
