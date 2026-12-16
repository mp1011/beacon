namespace Beacon.Core.Interfaces.Behavior;

/// <summary>An actor driven by a behavior state machine (see <see cref="RunBehavior"/>).</summary>
public interface IEnemy : IWalker, ICollidable, IHitpoints, IAnimated
{
    /// <summary>
    /// One fixed step of its own state machine, through <paramref name="runBehavior"/> from its
    /// <see cref="IEnemy{TSelf}.InitialState"/>. Its class is the one place that knows its kind, so
    /// <see cref="RunEnemyBehavior"/> steps every kind in one loop, without a cast.
    /// </summary>
    void StepBehavior(RunBehavior runBehavior);

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    bool FacingLeft { get; set; }

    /// <summary>A state can only be entered with at least its cost in stamina, which entering it spends.</summary>
    int Stamina { get; set; }

    /// <summary>Its native maximum stamina, wherever it is.</summary>
    int MaxStamina { get; set; }

    /// <summary>The maximum it can hold where it stands: the lower of <see cref="MaxStamina"/> and the tile's Stamina Limit.</summary>
    int StaminaLimit { get; set; }

    /// <summary>Stamina it recovers per second, up to <see cref="StaminaLimit"/>.</summary>
    int StaminaRecoveryPerSecond { get; set; }

    /// <summary>Stamina each action (<see cref="EnemyActions"/>) costs; an action not listed is free.</summary>
    Dictionary<string, int> StaminaCosts { get; }

    /// <summary>Recovery carried between fixed steps, in 1/<see cref="FixedStepAccumulator.StepsPerSecond"/> of a point.</summary>
    int StaminaRecoveryProgress { get; set; }

    /// <summary>How far to each side it notices the player, in pixels between the boxes' centres.</summary>
    int SightRangeX { get; }

    /// <summary>How far above or below it notices the player, in pixels between the boxes' bottoms.</summary>
    int SightRangeY { get; }

    /// <summary>The chance, from 0 to 1, that a hit which misses its weak spot puts it into its hurt state.</summary>
    double PainChance { get; set; }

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

/// <summary>An enemy whose state machine is made of states that accept it (see <see cref="IBehaviorState{TEnemy}"/>).</summary>
public interface IEnemy<TSelf> : IEnemy
    where TSelf : IEnemy<TSelf>
{
    /// <summary>The state machine node it is in; null before its first step.</summary>
    EnemyBehaviorState<TSelf>? CurrentState { get; set; }

    /// <summary>
    /// The node its kind's machine starts in, given by its template (see <see cref="CreateEnemyTemplate"/>). The graph
    /// is shared by every enemy of the type; each keeps its own <see cref="CurrentState"/>.
    /// </summary>
    EnemyBehaviorState<TSelf>? InitialState { get; set; }
}

public static class EnemyExtensions
{
    /// <summary>The stamina entering a state costs this enemy: its cost for the state's action, or 0.</summary>
    public static int StaminaCostOf<TEnemy>(this IEnemy enemy, EnemyBehaviorState<TEnemy> state)
        where TEnemy : IEnemy =>
        state.StaminaAction is { } action ? enemy.StaminaCosts.GetValueOrDefault(action) : 0;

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
        sprite.FrameDurationOverride = null;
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
