namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether the JawBat's bite has reached the player: it has hurt them, or its jaws are open and it has run into them
/// without hurting them (they were still flashing). Before the jaws open, touching them does not end it. A dive that hits
/// a tile ends as a bump instead (see <see cref="BuildJawBatBehavior"/>).
/// </summary>
public sealed class IsJawBatBiteOver(Player player)
{
    public bool Execute(IEnemy enemy) =>
        enemy.AttackHitRegistered
        || (enemy.Sprite.Frame >= JawBat.BiteHoldFrame && enemy.Overlaps(player));
}
