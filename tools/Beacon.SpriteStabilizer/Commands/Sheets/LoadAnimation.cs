namespace Beacon.SpriteStabilizer.Commands.Sheets;

/// <summary>Reads one animation of a sheet, as it is now and as it was generated. The first variant is the one used.</summary>
public sealed class LoadAnimation(
    NameSheetFiles nameSheetFiles,
    ParseSpriteSheet parseSpriteSheet,
    LoadRgbaImage loadRgbaImage,
    CutFrames cutFrames)
{
    public LoadedAnimation Execute(string sheetPath, string animation)
    {
        var files = nameSheetFiles.Execute(sheetPath);
        var frames = ReadFrames(path: files.Json, animation);
        var sheet = ReadImage(files.Image);
        var original = files.Generated == files.Image ? sheet : ReadImage(files.Original);
        if (original.Width != sheet.Width || original.Height != sheet.Height)
        {
            throw new FormatException(
                $"{files.Original} is {original.Width}x{original.Height} but the sheet is {sheet.Width}x{sheet.Height}. "
                + "If the sheet was made anew, delete that copy.");
        }

        return new LoadedAnimation(
            files,
            Animation: frames,
            sheet,
            original,
            Generated: cutFrames.Execute(sheet: original, frames.Frames),
            Current: cutFrames.Execute(sheet, frames.Frames)
        );
    }

    private AnimationFrames ReadFrames(string path, string animation)
    {
        SpriteSheet sheet;
        try
        {
            sheet = parseSpriteSheet.Execute(File.ReadAllText(path));
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new FormatException(
                message: $"{path} is not a sprite sheet description: {e.Message}",
                innerException: e
            );
        }

        if (!sheet.Animations.TryGetValue(
            key: animation,
            value: out var variants
        ) || variants.Count == 0 || variants[0].Count == 0)
        {
            var names = string.Join(separator: ", ", values: sheet.Animations.Keys);
            throw new FormatException($"{path} has no frames for '{animation}'. It has: {names}.");
        }

        return new AnimationFrames(
            Name: animation,
            Frames: variants[0],
            Durations: [.. variants[0].Select(frame =>
                SpriteSheet.ResolveDuration(frame, animation, sheet.AnimationDurations, sheetDuration: sheet.Duration))]
        );
    }

    private RgbaImage ReadImage(string path)
    {
        try
        {
            return loadRgbaImage.Execute(path);
        }
        catch (Exception e) when (e is not (IOException or UnauthorizedAccessException or OutOfMemoryException))
        {
            // stb_image reports an undecodable file as a plain Exception.
            throw new FormatException(message: $"Could not read {path}: {e.Message}", innerException: e);
        }
    }
}
