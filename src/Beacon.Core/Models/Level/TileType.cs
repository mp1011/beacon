namespace Beacon.Core.Models.Level;

/// <summary>What occupies a tile. An enum so that slope orientations can be added.</summary>
public enum TileType
{
    Empty,
    Solid,

    /// <summary>A floor from above only: passable from the sides and below.</summary>
    Platform,
}
