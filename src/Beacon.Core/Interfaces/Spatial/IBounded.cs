namespace Beacon.Core.Interfaces.Spatial;

/// <summary>
/// A positioned object with an axis-aligned box (its hitbox) in pixels. <c>Position</c> is the object's origin, the
/// point its sprite hangs from; <see cref="BoxOffset"/> says where the box's top-left is relative to it.
/// </summary>
public interface IBounded : IPositioned
{
    int Width { get; }
    int Height { get; }

    /// <summary>The box's top-left corner relative to <c>Position</c>, in world pixels.</summary>
    PixelPoint BoxOffset { get; }
}

public static class BoundedExtensions
{
    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileMap.TileSize);

    extension(IBounded body)
    {
        /// <summary>The box's left edge in world pixels. Setting it moves the body.</summary>
        public int BoxLeft
        {
            get => body.Position.X + body.BoxOffset.X;
            set => body.Position.X = value - body.BoxOffset.X;
        }

        /// <summary>The box's top edge in world pixels. Setting it moves the body.</summary>
        public int BoxTop
        {
            get => body.Position.Y + body.BoxOffset.Y;
            set => body.Position.Y = value - body.BoxOffset.Y;
        }

        /// <summary>One past the box's right-most pixel.</summary>
        public int BoxRight => body.BoxLeft + body.Width;

        /// <summary>One past the box's bottom-most pixel: the floor line it stands on.</summary>
        public int BoxBottom => body.BoxTop + body.Height;

        /// <summary>The box in world pixels.</summary>
        public PixelRect WorldBox => new(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);

        public int BoxCentreX => body.BoxLeft + body.Width / 2;
        public int BoxCentreY => body.BoxTop + body.Height / 2;

        /// <summary>The tile under the box's centre.</summary>
        public TileCoordinate CentreTile => new(X: TileAt(body.BoxCentreX), Y: TileAt(body.BoxCentreY));

        /// <summary>Whether the box shares at least a pixel with a rectangle in world pixels.</summary>
        public bool Overlaps(PixelRect area) =>
            area.X < body.BoxRight && body.BoxLeft < area.X + area.Width
            && area.Y < body.BoxBottom && body.BoxTop < area.Y + area.Height;

        /// <summary>Whether the two boxes share at least a pixel.</summary>
        public bool Overlaps(IBounded other) =>
            body.Overlaps(new PixelRect(X: other.BoxLeft, Y: other.BoxTop, other.Width, other.Height));
    }
}
