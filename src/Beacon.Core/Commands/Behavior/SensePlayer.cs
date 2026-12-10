namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Where the player is as an enemy sees it: the horizontal distance between the boxes' centres (negative to the left),
/// and whether the player is within its sight range. No line of sight.
/// </summary>
public sealed class SensePlayer(Player player)
{
    public (int Offset, bool InSight) Execute(IEnemy enemy)
    {
        var offset = player.BoxCentreX - enemy.BoxCentreX;
        var inSight = Math.Abs(offset) <= enemy.SightRangeX && Math.Abs(player.BoxBottom - enemy.BoxBottom) <= enemy.SightRangeY;
        return (offset, inSight);
    }
}
