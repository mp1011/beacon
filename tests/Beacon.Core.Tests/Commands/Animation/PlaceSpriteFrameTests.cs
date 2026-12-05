namespace Beacon.Core.Tests.Commands.Animation;

public class PlaceSpriteFrameTests
{
    private readonly Player _player = new();

    public PlaceSpriteFrameTests()
    {
        _player.Position.X = 100;
        _player.Position.Y = 50;
    }

    [Fact]
    public void AHeroIdleFrameIsShrunkSoItsHitboxCoversThePlayer()
    {
        var frame = new SpriteFrame(new PixelRect(256, 0, 256, 384), new PixelRect(83, 177, 96, 192), new PixelPoint(83, 177));

        var target = new PlaceSpriteFrame().Execute(_player, frame);

        // 1/8 scale: the 256x384 cell is 32x48, and the origin (83, 177) is 10.375, 22.125 world pixels in, rounded.
        Assert.Equal(new PixelRect(90, 28, 32, 48), target);
    }

    [Fact]
    public void AFrameDrawnAtTwiceThePlayersSizeIsHalved()
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 40, 60), new PixelRect(8, 12, 24, 48), new PixelPoint(8, 12));

        var target = new PlaceSpriteFrame().Execute(_player, frame);

        Assert.Equal(new PixelRect(96, 44, 20, 30), target);
    }

    [Fact]
    public void TheOriginLandsOnThePlayersPosition()
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 24, 36), new PixelRect(6, 12, 12, 24), new PixelPoint(6, 12));

        var target = new PlaceSpriteFrame().Execute(_player, frame);

        Assert.Equal(new PixelRect(94, 38, 24, 36), target);
    }
}
