namespace Beacon.Core.Behaviors;

/// <summary>
/// The JawBat's bite: one hop up, then it falls, steering sideways at the player while its jaws open and stay open. It
/// stops flapping because it no longer plays Flying.
/// </summary>
public sealed class JawBatBiteBehavior(SensePlayer sensePlayer) : IBehaviorState
{
    public void OnStateEnter(IEnemy enemy)
    {
        enemy.Play(EnemyAnimations.Attack, loops: false);
        enemy.Sprite.HoldFrame = JawBat.BiteHoldFrame;
        enemy.Sprite.FrameDurationOverride = JawBat.BiteFrameDuration;
        enemy.AttackHitRegistered = false;
        enemy.Velocity.Y = -JawBat.BiteHop;
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(IEnemy enemy)
    {
        var offset = sensePlayer.Execute(enemy).Offset;
        enemy.Velocity.X = Math.Sign(offset) * JawBat.BitingSpeed;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }
    }

    public void OnStateExit(IEnemy enemy)
    {
    }
}
