namespace Beacon.SpriteStabilizer.Commands.Drawing;

/// <summary>Puts frames on canvases of one size with their origins in the same place, as the game shows them.</summary>
public sealed class AlignFrames
{
    public IReadOnlyList<RgbaImage> Execute(IReadOnlyList<RgbaImage> images, IReadOnlyList<SpriteFrame> frames)
    {
        var (left, top) = (frames.Max(frame => frame.Origin.X), frames.Max(frame => frame.Origin.Y));
        // An origin may lie outside its region, so the canvas is measured from the placed images.
        var width = images.Zip(frames).Max(pair => left - pair.Second.Origin.X + pair.First.Width);
        var height = images.Zip(frames).Max(pair => top - pair.Second.Origin.Y + pair.First.Height);
        return [.. images.Zip(frames).Select(pair => Place(
            image: pair.First,
            canvas: new RgbaImage(width, height),
            left: left - pair.Second.Origin.X,
            top: top - pair.Second.Origin.Y
        ))];
    }

    private static RgbaImage Place(RgbaImage image, RgbaImage canvas, int left, int top)
    {
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                canvas[left + x, top + y] = image[x, y];
            }
        }

        return canvas;
    }
}
