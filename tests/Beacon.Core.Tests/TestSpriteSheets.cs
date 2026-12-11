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

    /// <summary>A 20x38 frame whose hitbox fills it, standing on its bottom centre.</summary>
    public static SpriteFrame OrcFrame { get; } = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
        Hitbox: new PixelRect(X: 0, Y: 0, Width: 20, Height: 38),
        Origin: new PixelPoint(X: 10, Y: 38)
    );

    /// <summary>A sheet with one animation of the given frames.</summary>
    public static SpriteSheet Of(string animation, params SpriteFrame[] frames) =>
        new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> { [animation] = [frames] });

    private static SpriteSheet Sheet(int frameCount, params string[] animations)
    {
        var frames = Enumerable.Range(start: 0, frameCount)
            .Select(i => new SpriteFrame(
                Region: new PixelRect(X: i * 16, Y: 0, Width: 16, Height: 32),
                Hitbox: new PixelRect(X: 2, Y: 8, Width: 12, Height: 24),
                Origin: new PixelPoint(X: 8, Y: 32)
            ))
            .ToList();
        return new SpriteSheet(animations.ToDictionary(
            keySelector: name => name,
            elementSelector: _ => (IReadOnlyList<IReadOnlyList<SpriteFrame>>)[frames]
        ));
    }
}
