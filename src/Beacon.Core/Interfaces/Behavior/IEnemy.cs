namespace Beacon.Core.Interfaces.Behavior;

/// <summary>An actor driven by a behavior state machine (see <see cref="RunBehavior"/>).</summary>
public interface IEnemy : IWalker, ICollidable
{
    /// <summary>The state machine node it is in; null before its first step.</summary>
    EnemyBehaviorState? CurrentState { get; set; }

    ActorSprite Sprite { get; }

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    bool FacingLeft { get; set; }

    /// <summary>A state can only be entered with at least its cost in stamina.</summary>
    int Stamina { get; }

    /// <summary>How far to each side it notices the player, in pixels between the boxes' centres.</summary>
    int SightRangeX { get; }

    /// <summary>How far above or below it notices the player, in pixels between the boxes' bottoms.</summary>
    int SightRangeY { get; }

    /// <summary>A hit not yet reacted to: the direction to be knocked in (-1 left, 1 right), or 0 for none.</summary>
    int PendingKnockbackDirection { get; set; }

    /// <summary>Fixed steps of kickback left, during which the velocity set by a hit is kept.</summary>
    int KnockbackStepsLeft { get; set; }

    /// <summary>Fixed steps it waits between the end of one swing and the start of the next.</summary>
    int AttackCooldownSteps { get; }

    /// <summary>Fixed steps left before it may start another swing.</summary>
    int AttackCooldownStepsLeft { get; set; }

    /// <summary>Whether the current swing has already hurt the player, so one swing hits once. Cleared when a swing starts.</summary>
    bool AttackHitRegistered { get; set; }
}

public static class EnemyExtensions
{
    /// <summary>Starts an animation from its first frame, even if it is already playing.</summary>
    public static void Play(this IEnemy enemy, string animation, bool loops = true)
    {
        var sprite = enemy.Sprite;
        sprite.Animation = animation;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        sprite.Loops = loops;
        sprite.HoldFrame = null;
        sprite.Finished = false;
    }

    /// <summary>Starts a looping animation, unless it is already playing.</summary>
    public static void KeepPlaying(this IEnemy enemy, string animation)
    {
        if (enemy.Sprite.Animation != animation)
        {
            enemy.Play(animation);
        }
    }

    /// <summary>Whether a non-looping animation has run its course. One the sheet lacks counts as over.</summary>
    public static bool IsOver(this IEnemy enemy, string animation) =>
        enemy.Sprite.Finished || enemy.Sprite.FramesOf(animation).Count == 0;
}
