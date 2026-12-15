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

    /// <summary>A sheet whose Flying animation has four frames, as the JawBat's does.</summary>
    public static SpriteSheet Flying() => Sheet(frameCount: 4, EnemyAnimations.Flying);

    /// <summary>
    /// Flying and Attack, four 16x16 frames each, the hitbox 12x12 around a centred origin. Only the Attack frame held for
    /// the bite has a damage hitbox, the size of the body.
    /// </summary>
    public static SpriteSheet FlyingAndBiting()
    {
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 16),
            Hitbox: new PixelRect(X: 2, Y: 2, Width: 12, Height: 12),
            Origin: new PixelPoint(X: 8, Y: 8)
        );
        var attack = Enumerable.Range(start: 0, count: 4)
            .Select(i => i == JawBat.BiteHoldFrame ? frame with { DamageHitbox = frame.Hitbox } : frame)
            .ToList();
        return new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [EnemyAnimations.Flying] = [[frame, frame, frame, frame]],
            [EnemyAnimations.Attack] = [attack],
        });
    }

    /// <summary>
    /// The player's Idle, Attack and CrouchAttack: 16x32 frames standing on their bottom centre, whose attacks have a
    /// damage hitbox reaching ahead at chest height.
    /// </summary>
    public static SpriteSheet Swinging()
    {
        var idle = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 16, Height: 32),
            Hitbox: new PixelRect(X: 2, Y: 8, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 8, Y: 32)
        );
        var attack = idle with { DamageHitbox = new PixelRect(X: 12, Y: 10, Width: 10, Height: 10) };
        return new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [PlayerAnimations.Idle] = [[idle]],
            [PlayerAnimations.Attack] = [[attack, attack, attack, attack]],
            [PlayerAnimations.CrouchAttack] = [[attack, attack, attack, attack]],
        });
    }

    /// <summary>Puts the JawBat in the middle of a <see cref="Swinging"/> attack by a player facing right.</summary>
    public static void PutInTheSwing(JawBat jawBat, Player player)
    {
        jawBat.Position.X = player.Position.X + 9;
        jawBat.Position.Y = player.Position.Y - 17;
    }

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
