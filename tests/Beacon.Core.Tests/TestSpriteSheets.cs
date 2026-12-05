namespace Beacon.Core.Tests;

/// <summary>Hand-built sprite sheets for tests.</summary>
internal static class TestSpriteSheets
{
    /// <summary>A sheet whose player animation has <paramref name="frameCount"/> 16x32 frames side by side.</summary>
    public static SpriteSheet Idle(int frameCount)
    {
        var frames = Enumerable.Range(0, frameCount)
            .Select(i => new SpriteFrame(new PixelRect(i * 16, 0, 16, 32), new PixelRect(2, 8, 12, 24), new PixelPoint(8, 32)))
            .ToList();
        return new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [PlayerSprite.Animation] = [frames],
        });
    }
}
