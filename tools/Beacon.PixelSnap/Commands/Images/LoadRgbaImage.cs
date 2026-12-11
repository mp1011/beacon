namespace Beacon.PixelSnap.Commands.Images;

/// <summary>Reads a PNG (or any format stb_image reads) as RGBA.</summary>
public sealed class LoadRgbaImage
{
    public RgbaImage Execute(string path)
    {
        using var stream = File.OpenRead(path);
        var result = ImageResult.FromStream(
            stream,
            requiredComponents: StbImageSharp.ColorComponents.RedGreenBlueAlpha
        );
        var image = new RgbaImage(result.Width, result.Height);
        var data = result.Data;
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            image.Pixels[i] = new Rgba(R: data[i * 4], G: data[i * 4 + 1], B: data[i * 4 + 2], A: data[i * 4 + 3]);
        }

        return image;
    }
}
