namespace Beacon.Core.Commands.Light;

/// <summary>
/// The bytes of <c>beacons.light</c>, the world's precomputed Beacon light, little-endian. Only the tiles light reaches
/// take room. The layout is documented in <c>agent_docs/deep_dives/beacon_light.md</c>;
/// <see cref="ReadLightCache"/> reads it back.
/// </summary>
public sealed class WriteLightCache
{
    /// <param name="beacons">Each with a 32-byte key and a window of odd size centred on its tile.</param>
    public byte[] Execute(IReadOnlyList<CachedBeaconLight> beacons)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write("BWLC"u8);
        writer.Write((ushort)1);
        writer.Write(beacons.Count);
        foreach (var beacon in beacons)
        {
            writer.Write(beacon.Tile.X);
            writer.Write(beacon.Tile.Y);
            writer.Write(beacon.Key);
            writer.Write(checked((ushort)beacon.Window.Size));
            WriteRuns(writer, lengths: beacon.Window.PathLengths);
        }

        return stream.ToArray();
    }

    /// <summary>Pairs of runs until the window is covered: how many tiles are unreached, then the lengths after them.</summary>
    private static void WriteRuns(BinaryWriter writer, float[] lengths)
    {
        var at = 0;
        while (at < lengths.Length)
        {
            var start = at;
            while (at < lengths.Length && float.IsPositiveInfinity(lengths[at]))
            {
                at++;
            }

            var reached = at;
            while (at < lengths.Length && !float.IsPositiveInfinity(lengths[at]))
            {
                at++;
            }

            writer.Write(reached - start);
            writer.Write(at - reached);
            for (var i = reached; i < at; i++)
            {
                writer.Write(lengths[i]);
            }
        }
    }
}
