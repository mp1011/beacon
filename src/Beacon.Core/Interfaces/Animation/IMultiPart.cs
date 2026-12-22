namespace Beacon.Core.Interfaces.Animation;

/// <summary>Something drawn from several sprites, each at its own offset from the position they share.</summary>
public interface IMultiPart : IPositioned
{
    /// <summary>The parts in drawing order: a later one is drawn over an earlier one.</summary>
    IReadOnlyList<SpritePart> Parts { get; }
}

public static class MultiPartExtensions
{
    private static PixelRect PlacedBox(SpritePart part)
    {
        var box = part.Sprite.BodyBox(facingLeft: false, fallback: default);
        return box with { X = box.X + part.Offset.X, Y = box.Y + part.Offset.Y };
    }

    private static PixelRect Enclose(PixelRect first, PixelRect second)
    {
        var left = Math.Min(first.X, second.X);
        var top = Math.Min(first.Y, second.Y);
        return new PixelRect(
            X: left,
            Y: top,
            Width: Math.Max(first.X + first.Width, second.X + second.Width) - left,
            Height: Math.Max(first.Y + first.Height, second.Y + second.Height) - top
        );
    }

    extension(IMultiPart body)
    {
        /// <summary>
        /// The smallest box around the hitboxes of the parts' shown frames, relative to the position. A part with no
        /// frame to show, or an empty hitbox, does not count; with none that does, an empty box.
        /// </summary>
        public PixelRect PartsBox => body.Parts
            .Select(PlacedBox)
            .Where(box => box is { Width: > 0, Height: > 0 })
            .DefaultIfEmpty()
            .Aggregate(Enclose);
    }
}
