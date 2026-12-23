namespace Beacon.SpriteStabilizer.Commands.Rebuild;

/// <summary>
/// Makes one frame from the recipe: the generated frame, with the area under every part's mask emptied, the parts copied
/// there from the keyframe in order, then the kept areas put back and the fixes made. The images given are not changed.
/// </summary>
public sealed class RebuildFrame(FindGapFill findGapFill)
{
    public RebuiltFrame Execute(IReadOnlyList<RgbaImage> generated, StabilizeRecipe recipe, int frame)
    {
        var keyframe = new Canvas(generated[recipe.Keyframe]);
        Fix(canvas: keyframe, recipe, frame: recipe.Keyframe);

        var canvas = new Canvas(generated[frame]);
        var placed = Enumerable.Range(start: 0, recipe.Parts.Count)
            .Where(part => recipe.Parts[part].Offsets[frame] is not null)
            .ToList();
        var fills = placed
            .Where(part => recipe.Parts[part].AttachedTo is not null)
            .ToDictionary(
                keySelector: part => part,
                elementSelector: part => findGapFill.Execute(
                    recipe.Parts[part],
                    neighbor: recipe.Parts[recipe.Parts[part].AttachedTo!.Value],
                    frame
                )
            );

        foreach (var (part, fill) in fills)
        {
            var stayed = recipe.Parts[recipe.Parts[part].AttachedTo!.Value].Offsets[frame] ?? default;
            canvas.Empty(points: fill.Bridged.Concat(fill.Emptied), offset: stayed, new PixelOwner(PixelSource.Bridge));
        }

        foreach (var part in placed)
        {
            canvas.Empty(
                points: recipe.Parts[part].Mask,
                offset: recipe.Parts[part].Offsets[frame]!.Value,
                new PixelOwner(PixelSource.Part, part)
            );
        }

        foreach (var part in placed)
        {
            if (fills.TryGetValue(key: part, value: out var fill))
            {
                var stayed = recipe.Parts[recipe.Parts[part].AttachedTo!.Value].Offsets[frame] ?? default;
                canvas.Copy(
                    from: keyframe.Image,
                    points: fill.Bridged,
                    offset: stayed,
                    new PixelOwner(PixelSource.Bridge)
                );
            }

            canvas.Copy(
                from: keyframe.Image,
                points: recipe.Parts[part].Mask,
                offset: recipe.Parts[part].Offsets[frame]!.Value,
                new PixelOwner(PixelSource.Part, part)
            );
        }

        foreach (var point in recipe.Kept.Where(kept => kept.Frame == frame).SelectMany(kept => kept.Mask))
        {
            canvas.Set(at: point, color: generated[frame][point.X, point.Y], new PixelOwner(PixelSource.Kept));
        }

        Fix(canvas, recipe, frame);
        return new RebuiltFrame(canvas.Image, canvas.Owners, canvas.CutOff);
    }

    private static void Fix(Canvas canvas, StabilizeRecipe recipe, int frame)
    {
        foreach (var fix in recipe.Fixes.Where(fix => fix.Frame == frame))
        {
            canvas.Set(fix.At, fix.Color, new PixelOwner(PixelSource.Fixed));
        }
    }

    /// <summary>A copy of an image that remembers where each pixel came from.</summary>
    private sealed class Canvas
    {
        public Canvas(RgbaImage image)
        {
            Image = new RgbaImage(image.Width, image.Height);
            image.Pixels.CopyTo(array: Image.Pixels, index: 0);
            Owners = new PixelOwner[image.Pixels.Length];
            Array.Fill(array: Owners, value: new PixelOwner(PixelSource.Generated));
        }

        public RgbaImage Image { get; }

        public PixelOwner[] Owners { get; }

        public int CutOff { get; private set; }

        public void Set(PixelPoint at, Rgba color, PixelOwner owner)
        {
            Image[at.X, at.Y] = color;
            Owners[at.Y * Image.Width + at.X] = owner;
        }

        public void Empty(IEnumerable<PixelPoint> points, PixelPoint offset, PixelOwner owner)
        {
            foreach (var at in points.Select(point => Move(point, offset)).Where(Holds))
            {
                Set(at, color: Rgba.Transparent, owner);
            }
        }

        /// <summary>Copies the opaque pixels only: emptying the mask came first, for every part.</summary>
        public void Copy(RgbaImage from, IEnumerable<PixelPoint> points, PixelPoint offset, PixelOwner owner)
        {
            foreach (var point in points.Where(point => from[point.X, point.Y].A != 0))
            {
                var at = Move(point, offset);
                if (Holds(at))
                {
                    Set(at, color: from[point.X, point.Y], owner);
                }
                else
                {
                    CutOff++;
                }
            }
        }

        private static PixelPoint Move(PixelPoint point, PixelPoint offset) =>
            new(X: point.X + offset.X, Y: point.Y + offset.Y);

        private bool Holds(PixelPoint at) => at.X >= 0 && at.Y >= 0 && at.X < Image.Width && at.Y < Image.Height;
    }
}
