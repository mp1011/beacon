namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where a frame's region is drawn in the world for a body, in world pixels: scaled so its hitbox is the body's size,
/// and placed so its origin lands on the body's position. Frames sharing an origin therefore line up. A mirrored
/// frame's origin is measured from its right edge instead.
/// </summary>
public sealed class PlaceSpriteFrame
{
    public PixelRect Execute(IBounded body, SpriteFrame frame, bool mirrored = false)
    {
        int ScaleX(int source) => (int)Math.Round((double)source * body.Width / frame.Hitbox.Width);
        int ScaleY(int source) => (int)Math.Round((double)source * body.Height / frame.Hitbox.Height);

        var width = ScaleX(frame.Region.Width);
        var originFromLeft = mirrored ? width - ScaleX(frame.Origin.X) : ScaleX(frame.Origin.X);

        return new PixelRect(
            body.Position.X - originFromLeft,
            body.Position.Y - ScaleY(frame.Origin.Y),
            width,
            ScaleY(frame.Region.Height));
    }
}
