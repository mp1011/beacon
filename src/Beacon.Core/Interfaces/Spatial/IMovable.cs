namespace Beacon.Core.Interfaces.Spatial;

/// <summary>
/// A positioned object that can move by fractions of a pixel. A subpixel stays in -127..127 (-128 is unused, for
/// symmetry), and velocity is in subpixels per fixed step.
/// </summary>
public interface IMovable : IPositioned
{
    const int SubpixelsPerPixel = 255;

    sbyte SubpixelX { get; set; }
    sbyte SubpixelY { get; set; }
    int VelocityX { get; set; }
    int VelocityY { get; set; }
}

public static class MovableExtensions
{
    /// <summary>
    /// Moves by a number of subpixels on each axis, ignoring collision. Stepping past either end of a subpixel wraps
    /// to the other and carries into the pixel, so the pixel is always the nearest one and each position has a single
    /// representation.
    /// </summary>
    public static void AddSubpixels(this IMovable body, int amountX, int amountY)
    {
        (body.X, body.SubpixelX) = Carry(body.X, body.SubpixelX + amountX);
        (body.Y, body.SubpixelY) = Carry(body.Y, body.SubpixelY + amountY);
    }

    private static (int Pixel, sbyte Subpixel) Carry(int pixel, int subpixels)
    {
        // Integer division truncates toward zero, so bias away from zero by the same amount on both sides.
        var carry = (subpixels + Math.Sign(subpixels) * (IMovable.SubpixelsPerPixel / 2)) / IMovable.SubpixelsPerPixel;
        return (pixel + carry, (sbyte)(subpixels - carry * IMovable.SubpixelsPerPixel));
    }
}
