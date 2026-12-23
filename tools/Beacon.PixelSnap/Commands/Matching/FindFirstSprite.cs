namespace Beacon.PixelSnap.Commands.Matching;

/// <summary>
/// The bounds of the first sprite in part of an image, or null when that part is empty. Sprites are connected groups of
/// opaque pixels; the first is the one nearest the top-left corner, leaving out specks.
/// </summary>
public sealed class FindFirstSprite
{
    /// <summary>A group with less than this share of the largest group's pixels is a speck or a loose effect.</summary>
    private const double SmallestShare = 0.25;

    public PixelRegion? Execute(RgbaImage image, PixelRegion within, byte alphaThreshold)
    {
        var groups = FindGroups(image, within, alphaThreshold);
        if (groups.Count == 0)
        {
            return null;
        }

        var smallest = groups.Max(g => g.Pixels) * SmallestShare;
        return groups.Where(g => g.Pixels >= smallest).MinBy(g => g.Bounds.X + g.Bounds.Y).Bounds;
    }

    private static List<(PixelRegion Bounds, int Pixels)> FindGroups(
        RgbaImage image, PixelRegion within, byte alphaThreshold)
    {
        var groups = new List<(PixelRegion Bounds, int Pixels)>();
        var seen = new bool[image.Pixels.Length];
        var pending = new Stack<(int X, int Y)>();
        var (endX, endY) = (within.X + within.Width, within.Y + within.Height);

        void Visit(int x, int y)
        {
            var index = y * image.Width + x;
            // Fully transparent pixels never count, even at threshold 0.
            if (!seen[index] && image.Pixels[index].A >= Math.Max(alphaThreshold, (byte)1))
            {
                seen[index] = true;
                pending.Push((x, y));
            }
        }

        for (var startY = within.Y; startY < endY; startY++)
        {
            for (var startX = within.X; startX < endX; startX++)
            {
                Visit(startX, startY);
                if (pending.Count == 0)
                {
                    continue;
                }

                var (left, top, right, bottom, pixels) = (startX, startY, startX, startY, 0);
                while (pending.TryPop(out var at))
                {
                    (left, right) = (Math.Min(left, at.X), Math.Max(right, at.X));
                    (top, bottom) = (Math.Min(top, at.Y), Math.Max(bottom, at.Y));
                    pixels++;
                    for (var y = Math.Max(at.Y - 1, within.Y); y <= Math.Min(at.Y + 1, endY - 1); y++)
                    {
                        for (var x = Math.Max(at.X - 1, within.X); x <= Math.Min(at.X + 1, endX - 1); x++)
                        {
                            Visit(x, y);
                        }
                    }
                }

                var bounds = new PixelRegion(X: left, Y: top, Width: right - left + 1, Height: bottom - top + 1);
                groups.Add((bounds, pixels));
            }
        }

        return groups;
    }
}
