namespace Beacon.SpriteStabilizer.Commands.Sheets;

/// <summary>Copies each frame's region out of a sheet, with the background color the game clears made transparent.</summary>
public sealed class CutFrames
{
    /// <summary>The opaque magenta some sheets are painted on, which the game draws as transparent.</summary>
    public static readonly Rgba Background = new(R: 255, G: 0, B: 255, A: 255);

    public IReadOnlyList<RgbaImage> Execute(RgbaImage sheet, IReadOnlyList<SpriteFrame> frames) =>
        [.. frames.Select((frame, index) => Cut(sheet, frame.Region, frame: index))];

    private static RgbaImage Cut(RgbaImage sheet, PixelRect region, int frame)
    {
        if (region.X < 0 || region.Y < 0 || region.Width <= 0 || region.Height <= 0
            || region.X + region.Width > sheet.Width || region.Y + region.Height > sheet.Height)
        {
            throw new FormatException(
                $"Frame {frame}'s region {region.X},{region.Y},{region.Width},{region.Height} is not inside the {sheet.Width}x{sheet.Height} sheet.");
        }

        var image = new RgbaImage(region.Width, region.Height);
        for (var y = 0; y < region.Height; y++)
        {
            for (var x = 0; x < region.Width; x++)
            {
                var pixel = sheet[region.X + x, region.Y + y];
                image[x, y] = pixel.A == 0 || pixel == Background ? Rgba.Transparent : pixel;
            }
        }

        return image;
    }
}
