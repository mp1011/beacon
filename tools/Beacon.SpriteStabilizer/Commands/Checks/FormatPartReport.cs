namespace Beacon.SpriteStabilizer.Commands.Checks;

/// <summary>A line per part and frame: how many of its pixels in the sheet are not the keyframe's, and where.</summary>
public sealed class FormatPartReport(CompareParts compareParts, FormatPoints formatPoints)
{
    public string Execute(LoadedAnimation loaded, RebuiltAnimation rebuilt)
    {
        var text = new StringBuilder();
        foreach (var difference in compareParts.Execute(sheetFrames: loaded.Current, rebuilt.Frames, rebuilt.Recipe))
        {
            text.AppendLine(Describe(difference, rebuilt.Recipe));
        }

        return text.ToString();
    }

    private string Describe(PartDifference difference, StabilizeRecipe recipe)
    {
        var text = $"frame {difference.Frame} {recipe.Parts[difference.Part].Name}: "
            + $"{difference.Different.Count} of {difference.Compared} pixels differ";
        text += difference.Skipped > 0 ? $" ({difference.Skipped} covered, kept, fixed or outside, not compared)" : "";
        return difference.Different.Count > 0 ? $"{text}, at {formatPoints.Execute(difference.Different)}" : text;
    }
}
