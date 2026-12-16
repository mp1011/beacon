namespace Beacon.Core.Tests.Models.Actors;

public class PlayerTests
{
    // Off-centre: the 12 px box reaches 4 px left of the origin and 8 px right of it.
    private readonly Player _player = new();

    public PlayerTests() =>
        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 24, offsetX: -4, offsetY: -26));

    [Fact]
    public void FacingRightTheBoxHangsAsTheSpriteSays()
    {
        Assert.Equal(expected: new PixelPoint(X: -4, Y: -26), actual: _player.BoxOffset);
    }

    [Fact]
    public void FacingLeftTheBoxIsMirroredAboutTheOrigin()
    {
        _player.FacingLeft = true;

        Assert.Equal(expected: new PixelPoint(X: -8, Y: -26), actual: _player.BoxOffset);
    }
}
