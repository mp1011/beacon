namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of every enemy's animation, whatever its kind: played the same way as the player's (see <see cref="AdvanceActorAnimation"/>). Their behavior states choose what plays.</summary>
public sealed class AdvanceEnemyAnimations(EnemyRoster roster)
{
    public void Execute()
    {
        foreach (var enemy in roster.All)
        {
            new AdvanceActorAnimation(enemy.Sprite).Execute();
        }
    }
}
