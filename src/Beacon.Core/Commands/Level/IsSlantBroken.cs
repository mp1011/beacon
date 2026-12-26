namespace Beacon.Core.Commands.Level;

/// <summary>
/// Whether a slanted tile's line breaks off partway up a side, which the game does not support. A side at the tile's very
/// top or bottom is always fine, whatever is next to it; any other must go on in a slant of the same kind (floor or
/// ceiling) at the same height. False for a tile that is not slanted.
/// </summary>
public sealed class IsSlantBroken
{
    public bool Execute(TileShape tile, TileShape left, TileShape right) =>
        tile.Type.IsSlanted
        && (IsSideBroken(tile, tile.Slant.LeftEdge, neighbour: left, neighbourEdge: left.Slant.RightEdge)
            || IsSideBroken(tile, tile.Slant.RightEdge, neighbour: right, neighbourEdge: right.Slant.LeftEdge));

    private static bool IsSideBroken(TileShape tile, int edge, TileShape neighbour, int neighbourEdge)
    {
        var goesOn = neighbour.Type.IsSlanted
            && neighbour.Type.IsSlantedFloor == tile.Type.IsSlantedFloor
            && neighbourEdge == edge;
        return edge is not (0 or TileMap.TileSize) && !goesOn;
    }
}
