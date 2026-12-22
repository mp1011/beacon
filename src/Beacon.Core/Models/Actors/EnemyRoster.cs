namespace Beacon.Core.Models.Actors;

/// <summary>
/// The enemies in play now, filled by <see cref="SpawnActors"/> from the level's or world's spawns; the world's others are in <see cref="EnemiesSetAside"/>. Every command that
/// acts on enemies goes through it, so a level can hold any number of each kind.
/// </summary>
public sealed class EnemyRoster
{
    public List<Orc> Orcs { get; } = [];

    public List<JawBat> JawBats { get; } = [];

    public List<Scittertooth> Scittertooths { get; } = [];

    /// <summary>What enemies have shot that is still flying or exploding (see <see cref="Projectile"/>). Emptied when the level starts.</summary>
    public List<Projectile> Projectiles { get; } = [];

    /// <summary>Every enemy of every kind: orcs, then JawBats, then Scittertooths.</summary>
    public IEnumerable<IEnemy> All => Orcs.Concat<IEnemy>(JawBats).Concat(Scittertooths);
}
