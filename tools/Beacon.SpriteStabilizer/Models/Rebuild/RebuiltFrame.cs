namespace Beacon.SpriteStabilizer.Models.Rebuild;

/// <summary>One frame made from the recipe.</summary>
/// <param name="Owners">Where each pixel came from, row by row like the image.</param>
/// <param name="CutOff">How many opaque pixels of parts fell outside the frame.</param>
public sealed record RebuiltFrame(RgbaImage Image, PixelOwner[] Owners, int CutOff)
{
    public PixelOwner OwnerAt(int x, int y) => Owners[y * Image.Width + x];
}
