namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>Draws the whole world into a bitmap, one flat-colored pixel per tile.</summary>
public sealed class RenderWorldOverview
{
    public static readonly Color GroundColor = Color.FromArgb(alpha: 255, red: 110, green: 84, blue: 52);
    public static readonly Color WaterColor = Color.FromArgb(alpha: 255, red: 40, green: 90, blue: 170);
    public static readonly Color EmptyColor = Color.FromArgb(alpha: 255, red: 205, green: 225, blue: 245);

    /// <summary>The flat color a tile id is drawn in; every tile but water looks like ground.</summary>
    public static Color ColorOf(int id) => id switch
    {
        WorldTiles.Empty => EmptyColor,
        WorldTiles.Water => WaterColor,
        _ => GroundColor,
    };

    public Bitmap Execute(WorldTiles world)
    {
        var pixels = new int[world.Width * world.Height];
        for (var row = 0; row < world.Height; row++)
        {
            for (var x = 0; x < world.Width; x++)
            {
                pixels[row * world.Width + x] = ColorOf(world.Tiles[x, row]).ToArgb();
            }
        }

        var bitmap = new Bitmap(world.Width, world.Height, format: PixelFormat.Format32bppArgb);
        var data = bitmap.LockBits(
            rect: new Rectangle(x: 0, y: 0, world.Width, world.Height),
            flags: ImageLockMode.WriteOnly,
            format: PixelFormat.Format32bppArgb
        );
        // Four bytes a pixel, so rows have no padding.
        Marshal.Copy(source: pixels, startIndex: 0, destination: data.Scan0, length: pixels.Length);
        bitmap.UnlockBits(data);
        return bitmap;
    }
}
