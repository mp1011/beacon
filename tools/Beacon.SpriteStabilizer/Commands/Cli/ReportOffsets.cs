namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>Prints, for every other frame, the offsets at which an area of the keyframe matches it best.</summary>
public sealed class ReportOffsets(LoadAnimation loadAnimation, LoadRecipe loadRecipe, ScoreOffsets scoreOffsets)
{
    private const int Shown = 3;

    public void Execute(StabilizerOptions options, TextWriter output)
    {
        var loaded = loadAnimation.Execute(options.SheetPath, options.Animation);
        var recipe = options.Part is null && options.Keyframe is not null ? null : loadRecipe.Execute(loaded);
        var keyframe = options.Keyframe ?? recipe?.Keyframe ?? 0;
        if (keyframe >= loaded.Generated.Count)
        {
            throw new FormatException($"There is no frame {keyframe}; frames are numbered 0 to {loaded.Generated.Count - 1}.");
        }

        var area = options.Area is { } box
            ? PointsOf(area: box, keyframe: loaded.Generated[keyframe])
            : recipe?.Parts.FirstOrDefault(part => part.Name == options.Part)?.Mask
                ?? throw new FormatException($"{loaded.Files.Recipe} has no part '{options.Part}' for {options.Animation}.");

        output.WriteLine($"Read {loaded.Files.Generated}, keyframe {keyframe}. Score 1 is identical.");
        for (var frame = 0; frame < loaded.Generated.Count; frame++)
        {
            if (frame == keyframe)
            {
                continue;
            }

            var scores = scoreOffsets.Execute(
                keyframe: loaded.Generated[keyframe],
                frame: loaded.Generated[frame],
                area,
                options.Range
            );
            var best = scores.Take(Shown).Select(score => FormattableString.Invariant(
                $"{score.Offset.X},{score.Offset.Y} score {score.Score:0.000} ({score.Identical:0%} identical)"));
            output.WriteLine($"frame {frame}: {string.Join(separator: "; ", values: best)}");
        }
    }

    private static HashSet<PixelPoint> PointsOf(PixelRect area, RgbaImage keyframe)
    {
        if (area.X + area.Width > keyframe.Width || area.Y + area.Height > keyframe.Height)
        {
            throw new FormatException($"The area is not inside the {keyframe.Width}x{keyframe.Height} keyframe.");
        }

        return (
            from y in Enumerable.Range(start: area.Y, count: area.Height)
            from x in Enumerable.Range(start: area.X, count: area.Width)
            select new PixelPoint(x, y)).ToHashSet();
    }
}
