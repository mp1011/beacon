namespace Beacon.Core.Commands.Light;

/// <summary>
/// Reads the bytes <see cref="WriteLightCache"/> writes. Throws <see cref="FormatException"/> for another magic or
/// version, for a file shorter or longer than its contents say, and for contents that cannot be.
/// </summary>
public sealed class ReadLightCache
{
    private const int KeyLength = 32;

    /// <summary>Checked before a window is allocated, as a damaged file can ask for billions of tiles.</summary>
    private const int MaxWindowSize = 2049;

    public List<CachedBeaconLight> Execute(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new BinaryReader(stream);
        try
        {
            if (!reader.ReadBytes(4).AsSpan().SequenceEqual("BWLC"u8))
            {
                throw new FormatException("This is not a light cache: it does not start with BWLC.");
            }

            var version = reader.ReadUInt16();
            if (version != 1)
            {
                throw new FormatException($"Light cache version {version} is not supported.");
            }

            var count = reader.ReadInt32();
            if (count < 0)
            {
                throw new FormatException("The file holds a negative number of Beacons.");
            }

            var beacons = new List<CachedBeaconLight>();
            for (var i = 0; i < count; i++)
            {
                beacons.Add(ReadBeacon(reader));
            }

            return stream.Position == stream.Length
                ? beacons
                : throw new FormatException("The file goes on after its last Beacon.");
        }
        catch (EndOfStreamException exception)
        {
            throw new FormatException(message: "The file ends before its contents do.", innerException: exception);
        }
    }

    private static CachedBeaconLight ReadBeacon(BinaryReader reader)
    {
        var tile = new TileCoordinate(X: reader.ReadInt32(), Y: reader.ReadInt32());

        // A key cut short leaves too few bytes for the size, which then throws.
        var key = reader.ReadBytes(KeyLength);
        var size = reader.ReadUInt16();
        if (size % 2 == 0 || size > MaxWindowSize)
        {
            throw new FormatException($"A light window cannot be {size} tiles wide.");
        }

        var window = new LightWindow(
            origin: new TileCoordinate(X: tile.X - size / 2, Y: tile.Y - size / 2),
            size
        );
        ReadRuns(reader, lengths: window.PathLengths);
        return new CachedBeaconLight(tile, key, window);
    }

    private static void ReadRuns(BinaryReader reader, float[] lengths)
    {
        var at = 0;
        while (at < lengths.Length)
        {
            var unreached = reader.ReadInt32();
            var reached = reader.ReadInt32();
            var covered = (long)unreached + reached;
            if (unreached < 0 || reached < 0 || covered == 0 || covered > lengths.Length - at)
            {
                throw new FormatException("A run of light does not fit its window.");
            }

            at += unreached;
            for (var end = at + reached; at < end; at++)
            {
                lengths[at] = reader.ReadSingle();
            }
        }
    }
}
