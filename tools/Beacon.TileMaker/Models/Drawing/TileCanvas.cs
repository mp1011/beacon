namespace Beacon.TileMaker.Models.Drawing;

/// <summary>
/// The tile, group of tiles or generated art shown for editing. It owns its bitmap, a copy, so drawing leaves the sheet as it is.
/// </summary>
public sealed class TileCanvas(Bitmap image, IReadOnlyList<Color> palette, TileSource? source = null) : IDisposable
{
    public static readonly Color Transparent = Color.FromArgb(0);

    public Bitmap Image { get; } = image;

    /// <summary>The colors the image had when it was opened, transparency first.</summary>
    public IReadOnlyList<Color> Palette { get; } = palette;

    /// <summary>Where the image was opened from; null for generated art.</summary>
    public TileSource? Source { get; } = source;

    /// <summary>The color being drawn with; null until one is chosen.</summary>
    public Color? Pen { get; set; }

    public void Dispose() => Image.Dispose();
}
