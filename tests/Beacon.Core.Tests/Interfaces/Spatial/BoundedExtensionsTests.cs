namespace Beacon.Core.Tests.Interfaces.Spatial;

public class BoundedExtensionsTests
{
    [Fact]
    public void TheBoxHangsFromThePositionByItsOffset()
    {
        var player = new Player { Position = { X = 100, Y = 50 } };
        player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 24, offsetX: -6, offsetY: -26));

        Assert.Equal(
            expected: (94, 24, 106, 48),
            actual: (player.BoxLeft, player.BoxTop, player.BoxRight, player.BoxBottom)
        );
        Assert.Equal(expected: (100, 36), actual: (player.BoxCentreX, player.BoxCentreY));
    }

    [Fact]
    public void SettingTheBoxsEdgesMovesThePositionWithIt()
    {
        var player = new Player();
        player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 24, offsetX: -6, offsetY: -26));

        player.BoxLeft = 10;
        player.BoxTop = 20;

        Assert.Equal(expected: (16, 46), actual: (player.Position.X, player.Position.Y));
    }

    [Fact]
    public void WithoutASpriteTheBoxsBottomCentreIsOnThePosition()
    {
        var player = new Player { Position = { X = 100, Y = 50 } };
        var npc = new DummyTestNPC { Position = { X = 100, Y = 50 } };

        Assert.Equal(expected: (100, 50), actual: (player.BoxCentreX, player.BoxBottom));
        Assert.Equal(expected: (100, 50), actual: (npc.BoxCentreX, npc.BoxBottom));
    }
}
