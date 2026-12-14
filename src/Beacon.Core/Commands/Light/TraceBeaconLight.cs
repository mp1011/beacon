namespace Beacon.Core.Commands.Light;

/// <summary>
/// Replaces the light map with the light of every active Beacon, traced over the current tile map; run it again when
/// the set of active Beacons changes. Each Beacon gets its own window. Rays leave the Beacon's tile
/// centre at evenly spaced angles, walk the tile grid and reflect off the faces of solid tiles. Each empty tile they
/// cross keeps the shortest path length to its centre. A Beacon inside a solid tile lights nothing.
/// </summary>
/// <remarks>
/// A port of the standalone 2D light proof of concept. The path length a ray records for a tile is measured in the
/// ray's unfolded frame, <c>hypot(distance so far + along, across)</c>: the exact length of a path that reflects off
/// the same faces and ends at the tile centre. Tracing runs over a dense copy of the window around the Beacon that
/// light can reach, because a region lookup per step would be slow in the interpreted web build.
/// </remarks>
public sealed class TraceBeaconLight(TileMap tileMap, LightMap lightMap, FindTileType findTileType)
{
    /// <summary>The proof of concept's density, 2400 rays for 28 tiles of range, scaled to the falloff radius.</summary>
    public const int RayCount = LightMap.FalloffRadius * 2400 / 28;

    /// <summary>A guard against a ray trapped bouncing on the spot. Range ends a ray long before this in practice.</summary>
    public const int MaxBounces = 1000;

    /// <summary>Tiles beyond the radius in the window. A ray ends up to 1.5 tiles past the radius.</summary>
    private const int Margin = 2;

    private const int Reach = LightMap.FalloffRadius + Margin;

    /// <summary>A ray's range in tiles. It runs up to 1.5 tiles past it, so that tiles near the radius still record.</summary>
    private const double MaxRange = LightMap.FalloffRadius;

    private const double CornerEpsilon = 1e-9;
    private const double Nudge = 1e-7;

    public void Execute() =>
        lightMap.Windows = tileMap.Beacons.Where(beacon => beacon.Active).Select(Trace).ToList();

    private LightWindow Trace(LevelBeacon beacon)
    {
        var size = 2 * Reach + 1;
        var window = new LightWindow(
            origin: new TileCoordinate(X: beacon.Tile.X - Reach, Y: beacon.Tile.Y - Reach),
            size
        );

        var solid = new bool[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var tile = new TileCoordinate(X: window.Origin.X + x, Y: window.Origin.Y + y);
                solid[y * size + x] = findTileType.Execute(tile) == TileType.Solid;
            }
        }

        if (solid[Reach * size + Reach])
        {
            return window;
        }

        var grid = new Grid(size, solid, window.PathLengths);
        for (var i = 0; i < RayCount; i++)
        {
            // The offset keeps rays off exact axes and diagonals, where they would run along tile edges.
            TraceRay(grid, ox: Reach + 0.5, oy: Reach + 0.5, theta: i * 2 * Math.PI / RayCount + 1e-5);
        }

        return window;
    }

    private static void TraceRay(Grid grid, double ox, double oy, double theta)
    {
        var dx = Math.Cos(theta);
        var dy = Math.Sin(theta);
        var cx = (int)Math.Floor(ox);
        var cy = (int)Math.Floor(oy);
        var distance = 0.0;
        var bounces = 0;

        grid.Record(cx, cy, ox, oy, dx, dy, distance);

        while (bounces <= MaxBounces && distance < MaxRange + 1.0)
        {
            var stepX = Math.Sign(dx);
            var stepY = Math.Sign(dy);
            var tDeltaX = dx == 0 ? double.PositiveInfinity : Math.Abs(1 / dx);
            var tDeltaY = dy == 0 ? double.PositiveInfinity : Math.Abs(1 / dy);
            var tMaxX = dx > 0 ? (cx + 1 - ox) / dx : dx < 0 ? (cx - ox) / dx : double.PositiveInfinity;
            var tMaxY = dy > 0 ? (cy + 1 - oy) / dy : dy < 0 ? (cy - oy) / dy : double.PositiveInfinity;
            var reflected = false;

            while (!reflected)
            {
                var hitBoth = Math.Abs(tMaxX - tMaxY) < CornerEpsilon;
                var hitXAxis = !hitBoth && tMaxX < tMaxY;
                var tHit = hitBoth ? 0.5 * (tMaxX + tMaxY) : hitXAxis ? tMaxX : tMaxY;

                if (!double.IsFinite(tHit) || distance + tHit > MaxRange + 1.5)
                {
                    return;
                }

                if (hitBoth)
                {
                    // The ray passes exactly through a tile corner.
                    var nx = cx + stepX;
                    var ny = cy + stepY;
                    var cornerX = stepX > 0 ? cx + 1 : cx;
                    var cornerY = stepY > 0 ? cy + 1 : cy;

                    if (!grid.Contains(x: nx, y: ny))
                    {
                        return;
                    }

                    var solidX = grid.IsSolid(x: nx, y: cy);
                    var solidY = grid.IsSolid(x: cx, y: ny);

                    if (solidX && solidY)
                    {
                        // Into an inside corner: straight back.
                        ox = cornerX - stepX * Nudge;
                        oy = cornerY - stepY * Nudge;
                        dx = -dx;
                        dy = -dy;
                    }
                    else if (solidX)
                    {
                        ox = cornerX - stepX * Nudge;
                        oy = cornerY + stepY * Nudge;
                        cy = ny;
                        dx = -dx;
                    }
                    else if (solidY)
                    {
                        ox = cornerX + stepX * Nudge;
                        oy = cornerY - stepY * Nudge;
                        cx = nx;
                        dy = -dy;
                    }
                    else if (grid.IsSolid(x: nx, y: ny))
                    {
                        // Head on into an outside corner: the light stops.
                        return;
                    }
                    else
                    {
                        cx = nx;
                        cy = ny;
                        tMaxX += tDeltaX;
                        tMaxY += tDeltaY;
                        grid.Record(cx, cy, ox, oy, dx, dy, distance);
                        continue;
                    }

                    distance += tHit;
                    bounces++;
                    reflected = true;
                    if (solidX != solidY)
                    {
                        grid.Record(cx, cy, ox, oy, dx, dy, distance);
                    }
                }
                else if (hitXAxis)
                {
                    var nx = cx + stepX;
                    if (!grid.Contains(x: nx, y: cy))
                    {
                        return;
                    }

                    if (grid.IsSolid(x: nx, y: cy))
                    {
                        // Off a vertical face.
                        ox = stepX > 0 ? cx + 1 : cx;
                        oy = Math.Clamp(value: oy + tHit * dy, min: cy + Nudge, max: cy + 1 - Nudge);
                        distance += tHit;
                        dx = -dx;
                        bounces++;
                        reflected = true;
                    }
                    else
                    {
                        cx = nx;
                        tMaxX += tDeltaX;
                        grid.Record(cx, cy, ox, oy, dx, dy, distance);
                    }
                }
                else
                {
                    var ny = cy + stepY;
                    if (!grid.Contains(x: cx, y: ny))
                    {
                        return;
                    }

                    if (grid.IsSolid(x: cx, y: ny))
                    {
                        // Off a horizontal face.
                        ox = Math.Clamp(value: ox + tHit * dx, min: cx + Nudge, max: cx + 1 - Nudge);
                        oy = stepY > 0 ? cy + 1 : cy;
                        distance += tHit;
                        dy = -dy;
                        bounces++;
                        reflected = true;
                    }
                    else
                    {
                        cy = ny;
                        tMaxY += tDeltaY;
                        grid.Record(cx, cy, ox, oy, dx, dy, distance);
                    }
                }
            }
        }
    }

    /// <summary>The dense window being traced, in window cell coordinates.</summary>
    private sealed class Grid(int size, bool[] solid, float[] pathLengths)
    {
        public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < size && y < size;

        public bool IsSolid(int x, int y) => solid[y * size + x];

        /// <summary>Keeps the path length to a cell's centre for a ray at (ox, oy) that has already travelled distance.</summary>
        public void Record(int cx, int cy, double ox, double oy, double dx, double dy, double distance)
        {
            if (!Contains(x: cx, y: cy))
            {
                return;
            }

            var rx = cx + 0.5 - ox;
            var ry = cy + 0.5 - oy;
            var length = (float)Math.Sqrt(Square(distance + rx * dx + ry * dy) + Square(rx * dy - ry * dx));
            ref var cell = ref pathLengths[cy * size + cx];
            if (length < cell)
            {
                cell = length;
            }
        }

        private static double Square(double value) => value * value;
    }
}
