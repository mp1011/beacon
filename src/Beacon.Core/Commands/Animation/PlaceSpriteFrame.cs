namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where a frame's region is drawn in the world for a body, in world pixels: always at its true size (1:1), placed so
/// its origin lands on the body's position, or at an offset from it for a part of the body. Frames sharing an origin therefore line up. A mirrored frame's origin is
/// measured from its right edge instead.
/// </summary>
public sealed class PlaceSpriteFrame
{
    public PixelRect Execute(IPositioned body, SpriteFrame frame, bool mirrored = false, PixelPoint offset = default)
    {
        var originFromLeft = mirrored ? frame.Region.Width - frame.Origin.X : frame.Origin.X;

        return new PixelRect(
            X: body.Position.X + offset.X - originFromLeft,
            Y: body.Position.Y + offset.Y - frame.Origin.Y,
            frame.Region.Width,
            frame.Region.Height
        );
    }
}
