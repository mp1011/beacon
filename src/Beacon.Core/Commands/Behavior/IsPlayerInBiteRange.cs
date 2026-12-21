namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether the player is close enough for a Scittertooth to bite: their centre within <see cref="Scittertooth.BiteDistance"/>
/// of its own, and their feet about level with its (within a tile). Unlike sight it is not scaled by the Dark Level, so
/// it holds at Dark Level 1, where it sees too little to chase.
/// </summary>
public sealed class IsPlayerInBiteRange(Player player)
{
    public bool Execute(Scittertooth enemy) =>
        Math.Abs(player.BoxCentreX - enemy.BoxCentreX) <= enemy.BiteDistance
        && Math.Abs(player.BoxBottom - enemy.BoxBottom) <= TileMap.TileSize;
}
