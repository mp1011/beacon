namespace Beacon.SpriteStabilizer.Commands.Cli;

/// <summary>What <c>apply</c> wrote, and per frame what it changed and what needs a look.</summary>
public sealed class FormatApplyReport(FormatPoints formatPoints)
{
    public string Execute(LoadedAnimation loaded, RebuiltAnimation rebuilt, StabilizedOutputs outputs)
    {
        var text = new StringBuilder();
        text.AppendLine($"Wrote {loaded.Files.Image}, from {loaded.Files.Original}");
        text.AppendLine($"Wrote {outputs.Still} (generated above, stabilized below)");
        text.AppendLine($"Wrote {outputs.Moving} (generated left, stabilized right)");
        for (var i = 0; i < rebuilt.Frames.Count; i++)
        {
            text.AppendLine(Describe(loaded, rebuilt, frame: i));
        }

        if (outputs.Conflicts > 0)
        {
            text.AppendLine(
                $"WARNING: {outputs.Conflicts} pixels are in two overlapping regions that want different colors; the later frame won.");
        }

        return text.ToString();
    }

    private string Describe(LoadedAnimation loaded, RebuiltAnimation rebuilt, int frame)
    {
        var made = rebuilt.Frames[frame];
        var changed = made.Image.Pixels.Zip(loaded.Generated[frame].Pixels).Count(pair => pair.First != pair.Second);
        var bridged = made.Owners.Zip(made.Image.Pixels)
            .Count(pair => pair.First.Source == PixelSource.Bridge && pair.Second.A != 0);
        var text = new StringBuilder($"frame {frame}: {changed} pixels changed, {bridged} bridged");
        if (frame == rebuilt.Recipe.Keyframe)
        {
            text.Append(" (keyframe)");
        }

        if (made.CutOff > 0)
        {
            text.Append($". WARNING: {made.CutOff} opaque pixels fell outside the frame");
        }

        var holes = rebuilt.Holes[frame];
        if (holes.Count > 0)
        {
            var places = formatPoints.Execute(holes);
            text.Append($". WARNING: {holes.Count} holes at {places}");
        }

        return text.ToString();
    }
}
