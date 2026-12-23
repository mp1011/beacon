namespace Beacon.SpriteStabilizer.Commands.Rebuild;

/// <summary>
/// The transparent pixels of a rebuilt frame that look like damage: shut in on all sides when the generated frame's were
/// not, or cleared from the generated art between two pieces that come from different places.
/// </summary>
public sealed class FindHoles
{
    public IReadOnlyList<PixelPoint> Execute(RgbaImage generated, RebuiltFrame rebuilt)
    {
        var image = rebuilt.Image;
        var (openNow, openBefore) = (ReachFromOutside(image), ReachFromOutside(generated));
        return (
            from y in Enumerable.Range(start: 0, count: image.Height)
            from x in Enumerable.Range(start: 0, count: image.Width)
            where image[x, y].A == 0
            let shutIn = !openNow[x, y] && (openBefore[x, y] || generated[x, y].A != 0)
            let seam = generated[x, y].A != 0
                && (Parts(rebuilt, x, y, stepX: 1, stepY: 0) || Parts(rebuilt, x, y, stepX: 0, stepY: 1))
            where shutIn || seam
            select new PixelPoint(x, y)).ToList();
    }

    /// <summary>Whether the pixel lies between two opaque ones that come from different places.</summary>
    private static bool Parts(RebuiltFrame rebuilt, int x, int y, int stepX, int stepY)
    {
        var image = rebuilt.Image;
        var (left, top, right, bottom) = (x - stepX, y - stepY, x + stepX, y + stepY);
        return left >= 0 && top >= 0 && right < image.Width && bottom < image.Height
            && image[left, top].A != 0 && image[right, bottom].A != 0
            && rebuilt.OwnerAt(x: left, y: top) != rebuilt.OwnerAt(x: right, y: bottom);
    }

    /// <summary>The transparent pixels connected, side to side, with the outside of the image.</summary>
    private static bool[,] ReachFromOutside(RgbaImage image)
    {
        var reached = new bool[image.Width, image.Height];
        var pending = new Stack<PixelPoint>();
        for (var x = 0; x < image.Width; x++)
        {
            pending.Push(new PixelPoint(x, Y: 0));
            pending.Push(new PixelPoint(x, Y: image.Height - 1));
        }

        for (var y = 0; y < image.Height; y++)
        {
            pending.Push(new PixelPoint(X: 0, y));
            pending.Push(new PixelPoint(X: image.Width - 1, y));
        }

        while (pending.TryPop(out var at))
        {
            if (at.X < 0 || at.Y < 0 || at.X >= image.Width || at.Y >= image.Height
                || reached[at.X, at.Y] || image[at.X, at.Y].A != 0)
            {
                continue;
            }

            reached[at.X, at.Y] = true;
            pending.Push(at with { X = at.X - 1 });
            pending.Push(at with { X = at.X + 1 });
            pending.Push(at with { Y = at.Y - 1 });
            pending.Push(at with { Y = at.Y + 1 });
        }

        return reached;
    }
}
