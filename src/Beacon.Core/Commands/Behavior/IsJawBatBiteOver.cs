namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether the JawBat's bite has reached the player: it has hurt them, or its jaws are open and it has run into them
/// while they flash from an earlier hit and cannot be hurt. Its body touching them otherwise does not end it: its wings
/// reach them before its jaws do. A dive into the floor or a wall ends as a bump instead (see <see cref="BuildJawBatBehavior"/>).
/// </summary>
public sealed class IsJawBatBiteOver(Player player)
{
    public bool Execute(IEnemy enemy) =>
        enemy.AttackHitRegistered
        || (player.Sprite.HurtFlashStepsLeft > 0
            && enemy.Sprite.Frame >= JawBat.BiteHoldFrame
            && enemy.Overlaps(player));
}
