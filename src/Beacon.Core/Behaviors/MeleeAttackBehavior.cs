namespace Beacon.Core.Behaviors;

/// <summary>
/// One swing, standing still and facing where the player was when it started. A swing played to its end starts the
/// cooldown; one cut short does not.
/// </summary>
public sealed class MeleeAttackBehavior(SensePlayer sensePlayer) : IBehaviorState<IEnemy>
{
    public void OnStateEnter(IEnemy enemy)
    {
        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        enemy.Walk(0);
        enemy.AttackHitRegistered = false;
        enemy.Play(EnemyAnimations.Attack, loops: false);
    }

    public void OnStateUpdate(IEnemy enemy) => enemy.Walk(0);

    public void OnStateExit(IEnemy enemy)
    {
        if (enemy.Sprite.Finished)
        {
            enemy.AttackCooldownStepsLeft = enemy.AttackCooldownSteps;
        }
    }
}
