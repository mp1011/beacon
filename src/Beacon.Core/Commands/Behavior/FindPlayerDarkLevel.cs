namespace Beacon.Core.Commands.Behavior;

/// <summary>The player's Dark Level: that of the tile holding their origin (see <see cref="FindDarkLevel"/>).</summary>
public sealed class FindPlayerDarkLevel(Player player, FindDarkLevel findDarkLevel)
{
    public int Execute()
    {
        var tile = new TileCoordinate(X: TileAt(player.Position.X), Y: TileAt(player.Position.Y));
        return findDarkLevel.Execute(tile).Level;
    }

    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileMap.TileSize);
}
