namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>Prints the pixel map of the frames as generated and draws them enlarged.</summary>
public sealed class InspectAnimation(
    LoadAnimation loadAnimation,
    FormatPixelMap formatPixelMap,
    DrawEnlarged drawEnlarged,
    SaveRgbaImage saveRgbaImage)
{
    public void Execute(StabilizerOptions options, TextWriter output)
    {
        var loaded = loadAnimation.Execute(options.SheetPath, options.Animation);
        Directory.CreateDirectory(options.OutputFolder);
        var path = Path.Combine(
            options.OutputFolder,
            $"{Path.GetFileNameWithoutExtension(loaded.Files.Image)}.{options.Animation}.frames.png"
        );
        saveRgbaImage.Execute(image: drawEnlarged.Execute(rows: [loaded.Generated], options.Scale, grid: true), path);

        output.WriteLine($"Read {loaded.Files.Generated}");
        output.WriteLine($"Wrote {path} (a line before every 8th column and row)");
        output.Write(formatPixelMap.Execute(loaded.Animation, images: loaded.Generated));
    }
}
