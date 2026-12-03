using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>Places the player at rest on the map's spawn tile: centred, feet on the tile's bottom edge.</summary>
public sealed class SpawnPlayer(TileMap tileMap, Player player)
{
    public void Execute()
    {
        player.X = tileMap.Spawn.X * TileMap.TileSize + (TileMap.TileSize - player.Width) / 2;
        player.Y = (tileMap.Spawn.Y + 1) * TileMap.TileSize - player.Height;
        player.SubpixelX = 0;
        player.SubpixelY = 0;
        player.VelocityX = 0;
        player.VelocityY = 0;
    }
}
