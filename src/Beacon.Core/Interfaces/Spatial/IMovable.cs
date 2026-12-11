namespace Beacon.Core.Interfaces.Spatial;

/// <summary>
/// A positioned object that can move by fractions of a pixel. A subpixel stays in -127..127 (-128 is unused, for
/// symmetry), and velocity is in subpixels per fixed step.
/// </summary>
public interface IMovable : IPositioned
{
    const int SubpixelsPerPixel = 255;

    Motion Motion { get; }
}

public static class MovableExtensions
{
    extension(IMovable body)
    {
        /// <summary>Shorthand for <c>Motion.Subpixel</c>.</summary>
        public SByteVector Subpixel => body.Motion.Subpixel;

        /// <summary>Shorthand for <c>Motion.Velocity</c>.</summary>
        public IntVector Velocity => body.Motion.Velocity;
    }

    /// <summary>
    /// Moves by a number of subpixels on each axis, ignoring collision. Stepping past either end of a subpixel wraps
    /// to the other and carries into the pixel, so the pixel is always the nearest one and each position has a single
    /// representation.
    /// </summary>
    public static void AddSubpixels(this IMovable body, int amountX, int amountY)
    {
        (body.Position.X, body.Subpixel.X) = Carry(pixel: body.Position.X, subpixels: body.Subpixel.X + amountX);
        (body.Position.Y, body.Subpixel.Y) = Carry(pixel: body.Position.Y, subpixels: body.Subpixel.Y + amountY);
    }

    private static (int Pixel, sbyte Subpixel) Carry(int pixel, int subpixels)
    {
        // Integer division truncates toward zero, so bias away from zero by the same amount on both sides.
        var carry = (subpixels + Math.Sign(subpixels) * (IMovable.SubpixelsPerPixel / 2)) / IMovable.SubpixelsPerPixel;
        return (pixel + carry, (sbyte)(subpixels - carry * IMovable.SubpixelsPerPixel));
    }
}
