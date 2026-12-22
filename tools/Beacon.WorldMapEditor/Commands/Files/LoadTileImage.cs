namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Reads a tile set's or sprite sheet's picture, with <see cref="TileSheet.TransparentColor"/> made transparent as in the game. The file is not
/// held open.
/// </summary>
public sealed class LoadTileImage
{
    public Bitmap Execute(string path)
    {
        using var file = Image.FromFile(path);
        using var picture = new Bitmap(file);
        var (red, green, blue) = TileSheet.TransparentColor;
        picture.MakeTransparent(Color.FromArgb(red, green, blue));

        // The map draws thousands of tiles one by one, which is about twice as fast from premultiplied pixels.
        return picture.Clone(
            rect: new Rectangle(location: Point.Empty, picture.Size),
            format: PixelFormat.Format32bppPArgb
        );
    }
}
