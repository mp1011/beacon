namespace Beacon.SpriteStabilizer.Commands.Drawing;

/// <summary>
/// Writes the generated frames against the stabilized ones into a folder: a still with the generated frames above, and a
/// looping GIF at game speed with them on the left. Returns the paths.
/// </summary>
public sealed class WriteComparison(
    DrawEnlarged drawEnlarged,
    AlignFrames alignFrames,
    EncodeGif encodeGif,
    SaveRgbaImage saveRgbaImage)
{
    private const int StepsPerSecond = 60;

    public (string Still, string Moving) Execute(
        LoadedAnimation loaded,
        IReadOnlyList<RgbaImage> stabilized,
        string folder,
        int scale)
    {
        Directory.CreateDirectory(folder);
        var name = $"{Path.GetFileNameWithoutExtension(loaded.Files.Image)}.{loaded.Animation.Name}.compare";
        var (still, moving) = (Path.Combine(folder, name + ".png"), Path.Combine(folder, name + ".gif"));

        saveRgbaImage.Execute(
            image: drawEnlarged.Execute(rows: [loaded.Generated, stabilized], scale, grid: false),
            path: still
        );

        var frames = loaded.Animation.Frames;
        var pairs = alignFrames.Execute(
            images: loaded.Generated,
            frames
        ).Zip(alignFrames.Execute(images: stabilized, frames));
        var pictures = pairs.Select(pair => drawEnlarged.Execute(
            rows: [[pair.First, pair.Second]],
            scale,
            grid: false
        ));
        // Browsers slow a frame shorter than two hundredths down to ten.
        var delays = loaded.Animation.Durations.Select(steps => Math.Max(2, (steps * 100 + StepsPerSecond / 2) / StepsPerSecond));
        File.WriteAllBytes(path: moving, bytes: encodeGif.Execute(frames: [.. pictures], delays: [.. delays]));
        return (still, moving);
    }
}
