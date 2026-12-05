namespace Beacon.Core.Tests.Models.Animation;

public class SpriteFrameTests
{
    private readonly SpriteFrame _frame = new(new PixelRect(32, 48, 32, 48), new PixelRect(10, 22, 12, 24), new PixelPoint(16, 48));

    [Fact]
    public void AnUnmirroredFrameIsSampledFromItsRegion()
    {
        Assert.Equal(new PixelRect(32, 48, 32, 48), _frame.SourceRegion(mirrored: false));
    }

    [Fact]
    public void AMirroredFrameIsSampledFromTheSameRegionWithANegativeWidth()
    {
        Assert.Equal(new PixelRect(32, 48, -32, 48), _frame.SourceRegion(mirrored: true));
    }
}
