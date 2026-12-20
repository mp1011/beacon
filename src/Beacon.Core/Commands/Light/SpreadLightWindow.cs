namespace Beacon.Core.Commands.Light;

/// <summary>
/// Spreads a Beacon's light through the empty tiles of its window by diffusion, then replaces the window's traced path
/// lengths with the equivalent distance of the spread light. Every empty tile joined to the Beacon by empty tiles takes
/// part; solid tiles pass nothing, so a doorway lets little through, a room fills nearly evenly, and rooms further along
/// get darker. The light of a tile is the steady state of a point source at the Beacon with each tile exchanging light with
/// its empty 4-neighbours and losing <see cref="LightSpreadTuning.Absorption"/> of what it holds. Its equivalent distance is
/// <c>DistanceScale · ln(Beacon light / tile light)</c>, so the Beacon tile is 0, the distance never falls with the light,
/// and it stays in tiles. Tiles the light cannot reach, and those at or past <see cref="LightMap.FalloffRadius"/>, are
/// +∞. The traced lengths seed the relaxation to speed it up. A change that alters any length must raise
/// <see cref="ComputeBeaconLightKey.LightVersion"/>, and the tuning is part of the light key.
/// </summary>
public sealed class SpreadLightWindow(LightSpreadTuning tuning)
{
    /// <summary>Successive over-relaxation factor: well past 1 for speed, below 2 for stability.</summary>
    private const float Relaxation = 1.9f;

    /// <summary>Tiles of light distance a buried solid tile adds to the mean of its lit neighbours (about 1.2% brightness).</summary>
    private const float DepthPenalty = 3f;

    /// <param name="window">The traced window, rewritten in place.</param>
    /// <param name="solid">Which tiles of the window are solid, row-major.</param>
    public LightWindow Execute(LightWindow window, bool[] solid)
    {
        if (tuning.MaxIterations <= 0)
        {
            LightSolidTiles(window, solid);
            return window;
        }

        var size = window.Size;
        var centre = LightWindow.Reach * size + LightWindow.Reach;
        if (solid[centre])
        {
            return window;
        }

        var (region, degree) = FindRegion(solid, size, centre);
        var light = Seed(window, region);
        Relax(light, region, degree, size, centre);
        WriteDistances(window, light, region, centre);
        LightSolidTiles(window, solid);
        return window;
    }

    /// <summary>
    /// Each solid tile touching an empty tile takes the nearest (smallest) distance of its empty 8-neighbours; with none lit
    /// it is +∞. The solid tiles buried behind those then take the mean of their already-lit neighbours plus a small
    /// <see cref="DepthPenalty"/>, ring by ring inwards, so they are a little darker than the surface in front of them.
    /// </summary>
    private static void LightSolidTiles(LightWindow window, bool[] solid)
    {
        var size = window.Size;
        var lengths = window.PathLengths;
        for (var cell = 0; cell < lengths.Length; cell++)
        {
            if (!solid[cell])
            {
                continue;
            }

            var x = cell % size;
            var y = cell / size;
            var nearest = float.PositiveInfinity;
            for (var dy = -1; dy <= 1; dy++)
            {
                for (var dx = -1; dx <= 1; dx++)
                {
                    var nx = x + dx;
                    var ny = y + dy;
                    if ((dx == 0 && dy == 0) || nx < 0 || ny < 0 || nx >= size || ny >= size)
                    {
                        continue;
                    }

                    var neighbour = ny * size + nx;
                    if (!solid[neighbour])
                    {
                        nearest = MathF.Min(x: nearest, y: lengths[neighbour]);
                    }
                }
            }

            lengths[cell] = nearest;
        }

        LightBuriedTiles(window, solid);
    }

    /// <summary>Lights the solid tiles with no empty neighbour, one ring at a time, from the surface inwards.</summary>
    private static void LightBuriedTiles(LightWindow window, bool[] solid)
    {
        var size = window.Size;
        var lengths = window.PathLengths;
        var lit = new bool[lengths.Length];
        var frontier = new List<int>();
        for (var cell = 0; cell < lengths.Length; cell++)
        {
            if (float.IsFinite(lengths[cell]))
            {
                lit[cell] = true;
                frontier.Add(cell);
            }
        }

        var done = new bool[lengths.Length];
        while (frontier.Count > 0)
        {
            var ring = new List<int>();
            foreach (var cell in frontier)
            {
                foreach (var neighbour in NeighboursOf(cell: cell, size: size))
                {
                    if (solid[neighbour] && !lit[neighbour] && !done[neighbour])
                    {
                        done[neighbour] = true;
                        ring.Add(neighbour);
                    }
                }
            }

            var values = new float[ring.Count];
            for (var i = 0; i < ring.Count; i++)
            {
                var sum = 0f;
                var count = 0;
                foreach (var neighbour in NeighboursOf(cell: ring[i], size: size))
                {
                    if (lit[neighbour])
                    {
                        sum += lengths[neighbour];
                        count++;
                    }
                }

                values[i] = sum / count + DepthPenalty;
            }

            frontier = [];
            for (var i = 0; i < ring.Count; i++)
            {
                if (values[i] < LightMap.FalloffRadius)
                {
                    lengths[ring[i]] = values[i];
                    lit[ring[i]] = true;
                    frontier.Add(ring[i]);
                }
            }
        }
    }

    private static IEnumerable<int> NeighboursOf(int cell, int size)
    {
        var x = cell % size;
        var y = cell / size;
        for (var dy = -1; dy <= 1; dy++)
        {
            for (var dx = -1; dx <= 1; dx++)
            {
                var nx = x + dx;
                var ny = y + dy;
                if ((dx != 0 || dy != 0) && nx >= 0 && ny >= 0 && nx < size && ny < size)
                {
                    yield return ny * size + nx;
                }
            }
        }
    }

    /// <summary>The empty tiles joined to the Beacon's, and for each how many empty neighbours it has.</summary>
    private static (bool[] Region, byte[] Degree) FindRegion(bool[] solid, int size, int centre)
    {
        var region = new bool[solid.Length];
        var degree = new byte[solid.Length];
        var pending = new Stack<int>();
        region[centre] = true;
        pending.Push(centre);
        while (pending.Count > 0)
        {
            var cell = pending.Pop();
            var x = cell % size;
            var y = cell / size;
            if (x > 0) { Visit(cell - 1); }
            if (x < size - 1) { Visit(cell + 1); }
            if (y > 0) { Visit(cell - size); }
            if (y < size - 1) { Visit(cell + size); }
        }

        for (var cell = 0; cell < region.Length; cell++)
        {
            if (!region[cell])
            {
                continue;
            }

            var x = cell % size;
            var y = cell / size;
            degree[cell] = (byte)((x > 0 && region[cell - 1] ? 1 : 0) + (x < size - 1 && region[cell + 1] ? 1 : 0)
                + (y > 0 && region[cell - size] ? 1 : 0) + (y < size - 1 && region[cell + size] ? 1 : 0));
        }

        return (region, degree);

        void Visit(int neighbour)
        {
            if (solid[neighbour])
            {
                return;
            }

            if (!region[neighbour])
            {
                region[neighbour] = true;
                pending.Push(neighbour);
            }
        }
    }

    private float[] Seed(LightWindow window, bool[] region)
    {
        var light = new float[region.Length];
        for (var i = 0; i < light.Length; i++)
        {
            if (region[i] && float.IsFinite(window.PathLengths[i]))
            {
                light[i] = MathF.Exp(-window.PathLengths[i] / tuning.DistanceScale);
            }
        }

        return light;
    }

    private void Relax(float[] light, bool[] region, byte[] degree, int size, int centre)
    {
        var absorption = tuning.Absorption;
        for (var sweep = 0; sweep < tuning.MaxIterations; sweep++)
        {
            var largest = 0f;
            for (var cell = 0; cell < light.Length; cell++)
            {
                if (!region[cell])
                {
                    continue;
                }

                var x = cell % size;
                var y = cell / size;
                var sum = cell == centre ? 1f : 0f;
                if (x > 0 && region[cell - 1]) { sum += light[cell - 1]; }
                if (x < size - 1 && region[cell + 1]) { sum += light[cell + 1]; }
                if (y > 0 && region[cell - size]) { sum += light[cell - size]; }
                if (y < size - 1 && region[cell + size]) { sum += light[cell + size]; }

                var target = sum / (degree[cell] + absorption);
                var change = Relaxation * (target - light[cell]);
                light[cell] += change;
                largest = MathF.Max(x: largest, y: MathF.Abs(change));
            }

            if (largest <= tuning.Tolerance * light[centre])
            {
                return;
            }
        }
    }

    private void WriteDistances(LightWindow window, float[] light, bool[] region, int centre)
    {
        Array.Fill(array: window.PathLengths, value: float.PositiveInfinity);
        for (var i = 0; i < light.Length; i++)
        {
            if (!region[i] || light[i] <= 0)
            {
                continue;
            }

            var distance = MathF.Max(x: 0, y: tuning.DistanceScale * MathF.Log(light[centre] / light[i]));
            if (distance < LightMap.FalloffRadius)
            {
                window.PathLengths[i] = distance;
            }
        }
    }
}
