namespace Beacon.Core.Commands.Level;

/// <summary>
/// The columns beside a body's origin whose floor (or ceiling) runs on from the one under (or over) the origin with no
/// step, when a slant is part of the run. The origin follows a slant, so the corners of the box dip into these columns,
/// which must not stop it. Maps each column to the row of its floor: that tile and everything below it (above it, for a
/// ceiling) is the ground the body is on. Never holds the origin's own column.
/// </summary>
public sealed class FindJoinedTiles(FindTileShape findTileShape, FindFloorSurface findFloorSurface)
{
    private const int Rows = 2;

    /// <param name="originX">The body's origin, in world pixels.</param>
    /// <param name="box">The body's box.</param>
    /// <param name="ceiling">Whether to follow the ceiling rather than the floor.</param>
    public IReadOnlyDictionary<int, int> Execute(int originX, PixelRect box, bool ceiling)
    {
        var joined = new Dictionary<int, int>();
        if (FindStart(originX, box, ceiling) is not { } start)
        {
            return joined;
        }

        var slanted = false;
        foreach (var direction in (int[])[-1, 1])
        {
            var last = TileMap.TileAt(direction < 0 ? box.X : box.X + box.Width - 1);
            var tile = start;
            while ((last - tile.X) * direction > 0 && FindNext(tile, direction, ceiling) is { } next)
            {
                slanted |= IsSlant(tile, ceiling) || IsSlant(tile: next, ceiling);
                joined[next.X] = next.Y;
                tile = next;
            }
        }

        // Flat ground alone keeps the plain rules, under which any part of the box can stand on it.
        return slanted ? joined : new Dictionary<int, int>();
    }

    private TileCoordinate? FindStart(int originX, PixelRect box, bool ceiling)
    {
        if (!ceiling)
        {
            return findFloorSurface.Execute(x: originX, bottom: box.Y + box.Height, rows: Rows) is { } floor
                ? floor.Tile
                : null;
        }

        var first = TileMap.TileAt(box.Y);
        for (var row = first; row >= first - Rows; row--)
        {
            var tile = new TileCoordinate(X: TileMap.TileAt(originX), Y: row);
            var type = findTileShape.Execute(tile).Type;
            if (type == TileType.SlantCeiling || type.HasFlatUnderside)
            {
                return tile;
            }
        }

        return null;
    }

    private bool IsSlant(TileCoordinate tile, bool ceiling) => IsLine(shape: findTileShape.Execute(tile), ceiling);

    private static bool IsLine(TileShape shape, bool ceiling) =>
        ceiling ? shape.Type == TileType.SlantCeiling : shape.Type.IsSlantedFloor;

    /// <summary>The tile in the next column whose floor or ceiling starts where this one's ends.</summary>
    private TileCoordinate? FindNext(TileCoordinate tile, int direction, bool ceiling)
    {
        var shape = findTileShape.Execute(tile);
        var flat = ceiling ? TileMap.TileSize : 0;
        var edge = tile.Y * TileMap.TileSize + (IsLine(shape, ceiling)
            ? direction > 0 ? shape.Slant.RightEdge : shape.Slant.LeftEdge
            : flat);

        // At a tile seam, the line may go on in the row above or below it; the one on the body's
        // side is tried first, and a slant before the flat behind it.
        var (above, below) = (TileMap.TileAt(edge - 1), TileMap.TileAt(edge));
        int[] rows = ceiling ? [below, above] : [above, below];
        foreach (var row in rows.Distinct())
        {
            var next = new TileCoordinate(X: tile.X + direction, Y: row);
            var beside = findTileShape.Execute(next);
            if (IsLine(shape: beside, ceiling)
                && row * TileMap.TileSize + (direction > 0 ? beside.Slant.LeftEdge : beside.Slant.RightEdge) == edge)
            {
                return next;
            }
        }

        if (edge % TileMap.TileSize != 0)
        {
            return null;
        }

        // Open on the body's side, or it is a wall.
        var ground = new TileCoordinate(X: tile.X + direction, Y: (edge - flat) / TileMap.TileSize);
        var type = findTileShape.Execute(ground).Type;
        var open = !findTileShape.Execute(ground with { Y = ground.Y + (ceiling ? 1 : -1) }).Type.CollidesSolidly;
        return open && (ceiling ? type.HasFlatUnderside : type.HasFlatTop) ? ground : null;
    }
}
