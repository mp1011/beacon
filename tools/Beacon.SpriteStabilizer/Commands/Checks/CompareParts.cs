namespace Beacon.SpriteStabilizer.Commands.Checks;

/// <summary>
/// Compares each part in each frame of the sheet with the keyframe, after undoing its offset. Only the pixels the rebuild
/// says come from the part are compared: those covered by another part, kept or fixed are meant to differ.
/// </summary>
public sealed class CompareParts
{
    public IReadOnlyList<PartDifference> Execute(
        IReadOnlyList<RgbaImage> sheetFrames,
        IReadOnlyList<RebuiltFrame> rebuilt,
        StabilizeRecipe recipe) => (
        from frame in Enumerable.Range(start: 0, sheetFrames.Count)
        where frame != recipe.Keyframe
        from part in Enumerable.Range(start: 0, recipe.Parts.Count)
        where recipe.Parts[part].Offsets[frame] is not null
        select Compare(sheetFrames, rebuilt[frame], recipe, part, frame)).ToList();

    private static PartDifference Compare(
        IReadOnlyList<RgbaImage> sheetFrames,
        RebuiltFrame rebuilt,
        StabilizeRecipe recipe,
        int part,
        int frame)
    {
        var (mask, offset) = (recipe.Parts[part].Mask, recipe.Parts[part].Offsets[frame]!.Value);
        var (image, keyframe) = (sheetFrames[frame], sheetFrames[recipe.Keyframe]);
        var shown = (
            from point in mask
            let at = new PixelPoint(X: point.X + offset.X, Y: point.Y + offset.Y)
            where at.X >= 0 && at.Y >= 0 && at.X < image.Width && at.Y < image.Height
            where rebuilt.OwnerAt(at.X, at.Y) == new PixelOwner(PixelSource.Part, part)
            select (Point: point, At: at)).ToList();
        return new PartDifference(
            part,
            frame,
            Compared: shown.Count,
            Skipped: mask.Count - shown.Count,
            Different:
            [
                .. shown.Where(pixel => image[pixel.At.X, pixel.At.Y] != keyframe[pixel.Point.X, pixel.Point.Y])
                    .Select(pixel => pixel.At),
            ]
        );
    }
}
