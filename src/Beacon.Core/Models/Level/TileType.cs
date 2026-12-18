namespace Beacon.Core.Models.Level;

/// <summary>What occupies a tile. An enum so that slope orientations can be added.</summary>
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
}

public static class TileTypes
{
    extension(TileType type)
    {
        /// <summary>Whether a body is stopped by it from the sides and below: <see cref="TileType.Solid"/> or <see cref="TileType.Window"/>.</summary>
        public bool CollidesSolidly => type is TileType.Solid or TileType.Window;

        /// <summary>Whether it gives a body ground to land on: anything that collides, or a platform.</summary>
        public bool IsGround => type.CollidesSolidly || type == TileType.Platform;
    }
}
