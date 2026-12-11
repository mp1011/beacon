namespace Beacon.Core.Tests.Models.Animation;

public class SpriteFrameTests
{
    private readonly SpriteFrame _frame = new(
        Region: new PixelRect(X: 32, Y: 48, Width: 32, Height: 48),
        Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
        Origin: new PixelPoint(X: 16, Y: 48)
    );

    [Fact]
    public void AnUnmirroredFrameIsSampledFromItsRegion()
    {
        Assert.Equal(
            expected: new PixelRect(X: 32, Y: 48, Width: 32, Height: 48),
            actual: _frame.SourceRegion(mirrored: false)
        );
    }

    [Fact]
    public void AMirroredFrameIsSampledFromTheSameRegionWithANegativeWidth()
    {
        Assert.Equal(
            expected: new PixelRect(X: 32, Y: 48, Width: -32, Height: 48),
            actual: _frame.SourceRegion(mirrored: true)
        );
    }
}
