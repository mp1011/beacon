namespace Beacon.Core.Commands.Level;

/// <summary>
/// The tiles that stop a body whose box goes from one rectangle to an area: solid ones, and slanted ones by these rules.
/// <list type="bullet">
/// <item>A slanted line stops only the body's origin column: the box's bottom on a floor, its top on a ceiling.</item>
/// <item>The flat side of a slanted floor or ceiling is solid to a body that is on that side of it.</item>
/// <item>So is a side that is the tile's full height, to a body whose origin is beyond it: the tile is then a plain box.</item>
/// <item>Ground that joins the slant the body is on without a step is not in the way (<see cref="FindJoinedTiles"/>).</item>
/// </list>
/// Flat platforms are left to <see cref="FindPlatformTops"/>.
/// </summary>
public sealed class FindBlockingTiles(
    FindSolidTiles findSolidTiles,
    FindTileShape findTileShape,
    FindJoinedTiles findJoinedTiles,
    IsNearSlant isNearSlant)
{
    /// <param name="originX">The body's origin, in world pixels.</param>
    /// <param name="from">Its box before the move.</param>
    /// <param name="area">The rectangle to look in: its box after the move, or a strip beside it.</param>
    public IReadOnlyList<BlockingTile> Execute(int originX, PixelRect from, PixelRect area)
    {
        var solids = findSolidTiles.Execute(left: area.X, top: area.Y, area.Width, area.Height).Select(Whole);
        if (!isNearSlant.Execute(from) && !isNearSlant.Execute(area))
        {
            return [.. solids];
        }

        var floors = findJoinedTiles.Execute(originX, box: from, ceiling: false);
        var ceilings = findJoinedTiles.Execute(originX, box: from, ceiling: true);
        return
        [
            .. solids.Concat(FindSlants(originX, from, area)).Where(found =>
                !(floors.TryGetValue(key: found.Tile.X, value: out var floor) && found.Tile.Y >= floor)
                && !(ceilings.TryGetValue(key: found.Tile.X, value: out var ceiling) && found.Tile.Y <= ceiling)),
        ];
    }

    private IEnumerable<BlockingTile> FindSlants(int originX, PixelRect from, PixelRect area)
    {
        var originColumn = TileMap.TileAt(originX);
        var lastY = TileMap.TileAt(area.Y + area.Height - 1);
        var lastX = TileMap.TileAt(area.X + area.Width - 1);

        // One row early, as a line at a tile's very bottom is on the seam with the row below.
        for (var y = TileMap.TileAt(area.Y) - 1; y <= lastY; y++)
        {
            for (var x = TileMap.TileAt(area.X); x <= lastX; x++)
            {
                var tile = new TileCoordinate(x, y);
                var shape = findTileShape.Execute(tile);
                if (!shape.Type.IsSlanted)
                {
                    continue;
                }

                var whole = Whole(tile);
                var overlaps = whole.Bottom > area.Y;
                var column = originX - x * TileMap.TileSize;
                if (x != originColumn && HasFullSide(shape, onRight: x < originColumn))
                {
                    if (overlaps)
                    {
                        yield return whole;
                    }
                }
                else if (shape.Type.IsSlantedFloor)
                {
                    var line = whole.Top + shape.Slant.FloorAt(column);
                    if (x == originColumn && from.Y + from.Height <= line && area.Y + area.Height > line)
                    {
                        yield return whole with { Top = line, IsPlatform = shape.Type == TileType.SlantFloorPlatform };
                    }
                    else if (overlaps && shape.Type == TileType.SlantFloor && from.Y + from.Height > whole.Bottom)
                    {
                        yield return whole;
                    }
                }
                else if (overlaps && from.Y < whole.Top)
                {
                    yield return whole;
                }
                else if (x == originColumn && area.Y < whole.Top + shape.Slant.CeilingAt(column))
                {
                    yield return whole with { Bottom = whole.Top + shape.Slant.CeilingAt(column) };
                }
            }
        }
    }

    /// <summary>Whether the filled part of a slant takes up the whole height of one side. Slanted platforms have none.</summary>
    private static bool HasFullSide(TileShape shape, bool onRight)
    {
        var edge = onRight ? shape.Slant.RightEdge : shape.Slant.LeftEdge;
        return (shape.Type == TileType.SlantFloor && edge == 0)
            || (shape.Type == TileType.SlantCeiling && edge == TileMap.TileSize);
    }

    private static BlockingTile Whole(TileCoordinate tile) => new(
        tile,
        Top: tile.Y * TileMap.TileSize,
        Bottom: (tile.Y + 1) * TileMap.TileSize
    );
}
