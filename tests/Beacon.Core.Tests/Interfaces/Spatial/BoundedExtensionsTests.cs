namespace Beacon.Core.Tests.Interfaces.Spatial;

public class BoundedExtensionsTests
{
    [Fact]
    public void TheBoxHangsFromThePositionByItsOffset()
    {
        var player = new Player { Position = { X = 100, Y = 50 }, RightFacingBoxOffset = new PixelPoint(-6, -26) };

        Assert.Equal((94, 24, 106, 48), (player.BoxLeft, player.BoxTop, player.BoxRight, player.BoxBottom));
        Assert.Equal((100, 36), (player.BoxCentreX, player.BoxCentreY));
    }

    [Fact]
    public void SettingTheBoxsEdgesMovesThePositionWithIt()
    {
        var player = new Player { RightFacingBoxOffset = new PixelPoint(-6, -26) };

        player.BoxLeft = 10;
        player.BoxTop = 20;

        Assert.Equal((16, 46), (player.Position.X, player.Position.Y));
    }

    [Fact]
    public void WithoutASpriteTheBoxsBottomCentreIsOnThePosition()
    {
        var player = new Player { Position = { X = 100, Y = 50 } };
        var npc = new DummyTestNPC { Position = { X = 100, Y = 50 } };

        Assert.Equal((100, 50), (player.BoxCentreX, player.BoxBottom));
        Assert.Equal((100, 50), (npc.BoxCentreX, npc.BoxBottom));
    }
}
