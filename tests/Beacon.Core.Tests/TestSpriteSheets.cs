namespace Beacon.Core.Tests;

/// <summary>Hand-built sprite sheets for tests.</summary>
internal static class TestSpriteSheets
{
    /// <summary>A sheet whose Idle animation has <paramref name="frameCount"/> 16x32 frames side by side.</summary>
    public static SpriteSheet Idle(int frameCount) => Sheet(frameCount, PlayerAnimations.Idle);

    /// <summary>As <see cref="Idle"/>, with a Walk animation of the same frames.</summary>
    public static SpriteSheet IdleAndWalk(int frameCount) => Sheet(frameCount, PlayerAnimations.Idle, PlayerAnimations.Walk);

    /// <summary>As <see cref="Idle"/>, with Walk and Turn animations of the same frames.</summary>
    public static SpriteSheet Turning(int frameCount) =>
        Sheet(frameCount, PlayerAnimations.Idle, PlayerAnimations.Walk, PlayerAnimations.Turn);

    /// <summary>A sheet with one animation of the given frames.</summary>
    public static SpriteSheet Of(string animation, params SpriteFrame[] frames) =>
        new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [animation] = [frames] });

    private static SpriteSheet Sheet(int frameCount, params string[] animations)
    {
        var frames = Enumerable.Range(0, frameCount)
            .Select(i => new SpriteFrame(new PixelRect(i * 16, 0, 16, 32), new PixelRect(2, 8, 12, 24), new PixelPoint(8, 32)))
            .ToList();
        return new SpriteSheet(animations.ToDictionary(
            name => name,
            _ => (IReadOnlyList<IReadOnlyList<SpriteFrame>>)[frames]));
    }
}
