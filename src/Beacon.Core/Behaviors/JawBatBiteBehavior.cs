namespace Beacon.Core.Behaviors;

/// <summary>
/// The JawBat's bite: it thrusts upward, then falls on the spot where the player was as it started, its jaws opening and
/// staying open. It keeps to that aim, so a player who moves away is missed. It stops flapping because it no longer plays
/// Flying.
/// </summary>
public sealed class JawBatBiteBehavior(SensePlayer sensePlayer, Player player) : IBehaviorState<JawBat>
{
    public void OnStateEnter(JawBat enemy)
    {
        enemy.Play(EnemyAnimations.Attack, loops: false);
        enemy.Sprite.HoldFrame = JawBat.BiteHoldFrame;
        enemy.Sprite.FrameDurationOverride = JawBat.BiteFrameDuration;
        enemy.AttackHitRegistered = false;
        enemy.Velocity.Y = -enemy.BiteHop;

        var offset = sensePlayer.Execute(enemy).Offset;
        var steps = StepsToFall(speed: -enemy.BiteHop, pixels: player.BoxCentreY - enemy.Position.Y);
        var fastest = enemy.ScaleSpeed(enemy.BitingSpeed);
        enemy.Velocity.X = Math.Clamp(value: offset * IMovable.SubpixelsPerPixel / steps, min: -fastest, max: fastest);
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }
    }

    public void OnStateUpdate(JawBat enemy)
    {
    }

    /// <summary>
    /// The fixed steps (at least 1) until a body thrown at a vertical speed is on its way down and this far below its
    /// start, under <see cref="ApplyGravity"/>.
    /// </summary>
    private static int StepsToFall(int speed, int pixels)
    {
        var fallen = 0;
        var steps = 0;
        do
        {
            speed = Math.Min(speed + ApplyGravity.Gravity, ApplyGravity.MaxFallSpeed);
            fallen += speed;
            steps++;
        }
        while (speed < 0 || fallen < pixels * IMovable.SubpixelsPerPixel);

        return steps;
    }
}
