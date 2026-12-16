namespace Beacon.Core.Models.Actors;

/// <summary>
/// What every enemy of one type starts as: its stats and sprite sheets, loaded once at startup. <see cref="SpawnActors"/>
/// creates each enemy from it.
/// </summary>
public interface IEnemyTemplate
{
    IReadOnlyList<SpriteSheet> Sheets { get; }

    /// <summary>
    /// Adds a new enemy of the type to the roster: the template's stats, box and sheets, at full health and stamina, with
    /// nothing under way, placed on the tile (and, for a kind that has one, made its home).
    /// </summary>
    void Spawn(EnemyRoster roster, TileCoordinate tile, PlaceOnTile placeOnTile);
}
