namespace Beacon.Core.Models.Level;

/// <summary>What occupies a tile. The slanted ones also have a <see cref="Slant"/>.</summary>
public enum TileType
{
    Empty,
    Solid,

    /// <summary>A floor from above only: passable from the sides and below.</summary>
    Platform,

    /// <summary>A tile that never collides: drawn like any other, but a body and light pass through it.</summary>
    Background,

    /// <summary>Solid for collision, but it does not block light.</summary>
    Window,

    /// <summary>A placeholder: it does not collide or block light until water is implemented.</summary>
    Water,

    /// <summary>Filled from a slanted line down to its flat underside.</summary>
    SlantFloor,

    /// <summary>Filled from its flat top down to a slanted line.</summary>
    SlantCeiling,

    /// <summary>A slanted line that is a floor from above only, like <see cref="Platform"/>.</summary>
    SlantFloorPlatform,
}

public static class TileTypes
{
    extension(TileType type)
    {
        /// <summary>Whether a body is stopped by it from the sides and below: <see cref="TileType.Solid"/> or <see cref="TileType.Window"/>.</summary>
        public bool CollidesSolidly => type is TileType.Solid or TileType.Window;

        /// <summary>Whether it has a <see cref="Slant"/>.</summary>
        public bool IsSlanted => type.IsSlantedFloor || type == TileType.SlantCeiling;

        /// <summary>Whether its slanted line is a floor.</summary>
        public bool IsSlantedFloor => type is TileType.SlantFloor or TileType.SlantFloorPlatform;

        /// <summary>Whether it is a flat floor along its whole top edge.</summary>
        public bool HasFlatTop => type.IsGround || type == TileType.SlantCeiling;

        /// <summary>Whether it is a flat ceiling along its whole bottom edge.</summary>
        public bool HasFlatUnderside => type.CollidesSolidly || type == TileType.SlantFloor;

        /// <summary>Whether it gives a body ground to land on: anything that collides, or a platform. Slanted tiles are not counted.</summary>
        public bool IsGround => type.CollidesSolidly || type == TileType.Platform;
    }
}
