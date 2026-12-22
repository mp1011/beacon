namespace Beacon.Core.Models.Actors;

/// <summary>
/// The world's enemies that are not in play because a region they stand in is not loaded, kept as they were. Nothing acts
/// on them; <see cref="SetAsideUnloadedEnemies"/> moves enemies between here and <see cref="EnemyRoster"/>.
/// Always empty in a level, which is not streamed.
/// </summary>
public sealed class EnemiesSetAside
{
    public List<Orc> Orcs { get; } = [];

    public List<JawBat> JawBats { get; } = [];

    public List<Scittertooth> Scittertooths { get; } = [];
}
