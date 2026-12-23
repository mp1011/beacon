namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether a Scittertooth would shoot the player now: its sheet has an <c>attack</c>, and they are sideways within its
/// sight and <see cref="Scittertooth.FireballMaxDistance"/>, with their feet within <see cref="Scittertooth.FireballRangeY"/>
/// of its own, which may be more than it sees. On its own level (within a tile) they must also be at least
/// <see cref="Scittertooth.FireballMinDistance"/> away; elsewhere it cannot reach them to bite, so it shoots however close they
/// are. Walls in between do not matter, so a shot may burst on one or miss. Only the sight is scaled by the Dark Level.
/// Stamina is not checked here: the machine's node costs it.
/// </summary>
public sealed class CanFireball(Player player)
{
    public bool Execute(Scittertooth enemy)
    {
        var distance = Math.Abs(player.BoxCentreX - enemy.BoxCentreX);
        var height = Math.Abs(player.BoxBottom - enemy.BoxBottom);
        return enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0
            && distance <= enemy.SightRangeX * enemy.SightMultiplier
            && distance <= enemy.FireballMaxDistance
            && height <= enemy.FireballRangeY
            && (distance >= enemy.FireballMinDistance || height > TileMap.TileSize);
    }
}
