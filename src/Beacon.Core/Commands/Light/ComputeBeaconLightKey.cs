namespace Beacon.Core.Commands.Light;

/// <summary>
/// The key of one Beacon's light: a SHA-256 hash of everything it is traced from, so a cached window is current exactly
/// when its key is. It covers the Beacon's tile, the light version, <see cref="LightMap.FalloffRadius"/>,
/// <see cref="TraceLightWindow.RayCount"/> and which tiles of its window are solid. It is the same on every platform.
/// </summary>
public sealed class ComputeBeaconLightKey
{
    /// <summary>Raise this when the tracer changes any length it records, so that every cached window goes stale.</summary>
    public const int LightVersion = 1;

    /// <param name="solid">Which tiles of the Beacon's window are solid, row-major.</param>
    public byte[] Execute(TileCoordinate beacon, int lightVersion, bool[] solid)
    {
        int[] header = [lightVersion, LightMap.FalloffRadius, TraceLightWindow.RayCount, beacon.X, beacon.Y];
        var headerBytes = header.Length * sizeof(int);
        var input = new byte[headerBytes + (solid.Length + 7) / 8];
        for (var i = 0; i < header.Length; i++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(destination: input.AsSpan(i * sizeof(int)), value: header[i]);
        }

        for (var i = 0; i < solid.Length; i++)
        {
            if (solid[i])
            {
                input[headerBytes + i / 8] |= (byte)(1 << (i % 8));
            }
        }

        return SHA256.HashData(input);
    }
}
