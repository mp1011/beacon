namespace Beacon.SpriteStabilizer.Commands.Reports;

/// <summary>Lists pixels as <c>x,y</c> for a report, the first few of a long list.</summary>
public sealed class FormatPoints
{
    private const int Shown = 12;

    public string Execute(IReadOnlyList<PixelPoint> points) =>
        string.Join(separator: " ", values: points.Take(Shown).Select(point => $"{point.X},{point.Y}"))
        + (points.Count > Shown ? $" and {points.Count - Shown} more" : "");
}
