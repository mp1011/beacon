namespace Beacon.Core.Models.Actors;

/// <summary>
/// The enemies in the level now, filled by <see cref="SpawnActors"/> from the level's spawn markers. Every command that
/// acts on enemies goes through it, so a level can hold any number of each kind.
/// </summary>
public sealed class EnemyRoster
{
    public List<Orc> Orcs { get; } = [];

    public List<JawBat> JawBats { get; } = [];

    /// <summary>Every enemy of every kind: orcs, then JawBats.</summary>
    public IEnumerable<IEnemy> All => Orcs.Concat<IEnemy>(JawBats);
}
