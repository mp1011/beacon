namespace Beacon.PixelSnap.Commands.Images;

/// <summary>Writes an image as an RGBA PNG, replacing any existing file.</summary>
public sealed class SaveRgbaImage
{
    public void Execute(RgbaImage image, string path)
    {
        var data = new byte[image.Pixels.Length * 4];
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            var p = image.Pixels[i];
            (data[i * 4], data[i * 4 + 1], data[i * 4 + 2], data[i * 4 + 3]) = (p.R, p.G, p.B, p.A);
        }

        using var stream = File.Create(path);
        new ImageWriter().WritePng(
            data,
            image.Width,
            image.Height,
            StbImageWriteSharp.ColorComponents.RedGreenBlueAlpha,
            dest: stream
        );
    }
}
