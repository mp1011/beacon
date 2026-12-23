namespace Beacon.SpriteStabilizer.Commands.Sheets;

/// <summary>
/// A copy of the sheet with one animation's frames replaced. Their regions first go back to the untouched copy, then only
/// the pixels a frame changed are written, so where two regions overlap the later frame does not undo the earlier one.
/// </summary>
public sealed class PasteFrames(CutFrames cutFrames)
{
    public PastedSheet Execute(
        RgbaImage sheet,
        RgbaImage original,
        IReadOnlyList<SpriteFrame> frames,
        IReadOnlyList<RgbaImage> images)
    {
        var result = new RgbaImage(sheet.Width, sheet.Height);
        sheet.Pixels.CopyTo(array: result.Pixels, index: 0);
        var points = frames.Select(frame => PointsOf(frame.Region)).ToList();
        foreach (var (_, onSheet) in points.SelectMany(point => point))
        {
            result[onSheet.X, onSheet.Y] = original[onSheet.X, onSheet.Y];
        }

        var generated = cutFrames.Execute(sheet: original, frames);
        var empty = original.Pixels.Contains(CutFrames.Background) ? CutFrames.Background : Rgba.Transparent;
        var written = new HashSet<PixelPoint>();
        var conflicts = 0;
        for (var i = 0; i < frames.Count; i++)
        {
            foreach (var (inFrame, onSheet) in points[i])
            {
                var pixel = images[i][inFrame.X, inFrame.Y];
                if (pixel == generated[i][inFrame.X, inFrame.Y])
                {
                    continue;
                }

                pixel = pixel.A == 0 ? empty : pixel;
                if (!written.Add(onSheet) && result[onSheet.X, onSheet.Y] != pixel)
                {
                    conflicts++;
                }

                result[onSheet.X, onSheet.Y] = pixel;
            }
        }

        return new PastedSheet(Image: result, conflicts);
    }

    private static List<(PixelPoint InFrame, PixelPoint OnSheet)> PointsOf(PixelRect region) => (
        from y in Enumerable.Range(start: 0, count: region.Height)
        from x in Enumerable.Range(start: 0, count: region.Width)
        select (new PixelPoint(x, y), new PixelPoint(X: region.X + x, Y: region.Y + y))).ToList();
}
