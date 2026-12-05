namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Where a frame's region is drawn in the world for a body, in world pixels: scaled so its hitbox is the body's size,
/// and placed so its origin lands on the body's position. Frames sharing an origin therefore line up.
/// </summary>
public sealed class PlaceSpriteFrame
{
    public PixelRect Execute(IBounded body, SpriteFrame frame)
    {
        int ScaleX(int source) => (int)Math.Round((double)source * body.Width / frame.Hitbox.Width);
        int ScaleY(int source) => (int)Math.Round((double)source * body.Height / frame.Hitbox.Height);

        return new PixelRect(
            body.Position.X - ScaleX(frame.Origin.X),
            body.Position.Y - ScaleY(frame.Origin.Y),
            ScaleX(frame.Region.Width),
            ScaleY(frame.Region.Height));
    }
}
