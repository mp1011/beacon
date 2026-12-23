namespace Beacon.SpriteStabilizer.Tests;

/// <summary>Small sprites drawn as text: a letter is a color of its own, a dot is transparent.</summary>
public static class TextSprite
{
    public static Rgba ColorOf(char letter) =>
        letter == '.' ? Rgba.Transparent : new Rgba(
            R: (byte)(letter * 7),
            G: (byte)(letter * 13),
            B: (byte)letter,
            A: 255
        );

    public static RgbaImage Draw(params string[] rows)
    {
        var image = new RgbaImage(width: rows[0].Length, height: rows.Length);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            image.Pixels[i] = ColorOf(rows[i / image.Width][i % image.Width]);
        }

        return image;
    }

    /// <summary>The image as text again, to compare with a readable failure. A color no letter has is <c>?</c>.</summary>
    public static string[] Read(RgbaImage image) =>
        Enumerable.Range(start: 0, count: image.Height)
            .Select(y => string.Concat(Enumerable.Range(
                start: 0,
                count: image.Width
            ).Select(x => LetterOf(image[x, y]))))
            .ToArray();

    /// <summary>The points of a rectangle.</summary>
    public static IReadOnlySet<PixelPoint> Mask(int x, int y, int width, int height) => (
        from row in Enumerable.Range(start: y, count: height)
        from column in Enumerable.Range(start: x, count: width)
        select new PixelPoint(X: column, Y: row)).ToHashSet();

    /// <summary>A frame of a sheet with its origin; the hitbox does not matter to this tool.</summary>
    public static SpriteFrame Frame(int x, int y, int width, int height, int originX = 0, int originY = 0) => new(
        Region: new PixelRect(x, y, width, height),
        Hitbox: new PixelRect(X: 0, Y: 0, width, height),
        Origin: new PixelPoint(X: originX, Y: originY)
    );

    private static char LetterOf(Rgba color) =>
        ".abcdefghijklmnopqrstuvwxyz".Where(letter => ColorOf(letter) == color).DefaultIfEmpty('?').First();
}
