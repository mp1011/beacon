namespace Beacon.Core.Tests.Models.Actors;

public class PlayerTests
{
    // Off-centre: the 12 px box reaches 4 px left of the origin and 8 px right of it.
    private readonly Player _player = new() { RightFacingBoxOffset = new PixelPoint(-4, -26) };

    [Fact]
    public void FacingRightTheBoxHangsAsTheSpriteSays()
    {
        Assert.Equal(new PixelPoint(-4, -26), _player.BoxOffset);
    }

    [Fact]
    public void FacingLeftTheBoxIsMirroredAboutTheOrigin()
    {
        _player.FacingLeft = true;

        Assert.Equal(new PixelPoint(-8, -26), _player.BoxOffset);
    }
}
