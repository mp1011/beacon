namespace Beacon.SpriteStabilizer.Commands.Checks;

/// <summary>The pairs of frames whose outlines match only once one is moved, with the origins to look at.</summary>
public sealed class FormatOutlineReport(FindShiftedOutlines findShiftedOutlines)
{
    public string Execute(LoadedAnimation loaded)
    {
        var frames = loaded.Animation.Frames;
        var shifted = findShiftedOutlines.Execute(images: loaded.Current, frames);
        var text = new StringBuilder();
        text.AppendLine(shifted.Count == 0
            ? "Outlines: no two frames are the same shape a pixel or two apart."
            : "Outlines that match only when moved (a wrong origin or region, unless the whole sprite is meant to move):");
        foreach (var pair in shifted)
        {
            var (origin, other) = (frames[pair.Frame].Origin, frames[pair.Other].Origin);
            text.AppendLine(
                $"  frames {pair.Frame} and {pair.Other}: {pair.InPlace} pixels differ in place, {pair.Shifted} with frame "
                + $"{pair.Other} moved {pair.Shift.X},{pair.Shift.Y}. Origins: {origin.X},{origin.Y} and "
                + $"{other.X},{other.Y}. To line them up, change frame {pair.Other}'s to "
                + $"{other.X - pair.Shift.X},{other.Y - pair.Shift.Y} or frame {pair.Frame}'s to "
                + $"{origin.X + pair.Shift.X},{origin.Y + pair.Shift.Y}.");
        }

        return text.ToString();
    }
}
