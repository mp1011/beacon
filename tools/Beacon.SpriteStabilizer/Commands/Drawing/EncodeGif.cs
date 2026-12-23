namespace Beacon.SpriteStabilizer.Commands.Drawing;

/// <summary>
/// Encodes opaque images of one size as a GIF that loops forever. Alpha is ignored. Up to 256 colors are kept exactly;
/// past that they are rounded to 3, 3 and 2 bits.
/// </summary>
public sealed class EncodeGif
{
    private const int MaxCodes = 4096;

    /// <param name="frames">The images, in play order.</param>
    /// <param name="delays">How long each is shown, in hundredths of a second.</param>
    public byte[] Execute(IReadOnlyList<RgbaImage> frames, IReadOnlyList<int> delays)
    {
        var colors = frames.SelectMany(frame => frame.Pixels).Select(Rgb).Distinct().ToList();
        var exact = colors.Count <= 256;
        var palette = exact ? colors : [.. Enumerable.Range(start: 0, count: 256).Select(FromIndex)];
        var indices = exact
            ? colors.Select((color, index) => (color, index)).ToDictionary(
                keySelector: pair => pair.color,
                elementSelector: pair => pair.index
            )
            : colors.ToDictionary(keySelector: color => color, elementSelector: ToIndex);

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write("GIF89a"u8);
        writer.Write((ushort)frames[0].Width);
        writer.Write((ushort)frames[0].Height);
        writer.Write([0xF7, 0, 0]); // A global table of 256 colors, 8 bits each.
        for (var i = 0; i < 256; i++)
        {
            var color = i < palette.Count ? palette[i] : 0;
            writer.Write([(byte)(color >> 16), (byte)(color >> 8), (byte)color]);
        }

        writer.Write([0x21, 0xFF, 11]);
        writer.Write("NETSCAPE2.0"u8);
        writer.Write([3, 1, 0, 0, 0]); // Loop without end.
        for (var i = 0; i < frames.Count; i++)
        {
            writer.Write([0x21, 0xF9, 4, 0]);
            writer.Write((ushort)delays[i]);
            writer.Write([0, 0, 0x2C, 0, 0, 0, 0]);
            writer.Write((ushort)frames[i].Width);
            writer.Write((ushort)frames[i].Height);
            writer.Write([0, 8]); // No table of its own; codes start from 8 bits.
            WriteBlocks(writer, data: Compress([.. frames[i].Pixels.Select(pixel => (byte)indices[Rgb(pixel)])]));
        }

        writer.Write((byte)0x3B);
        writer.Flush();
        return stream.ToArray();
    }

    /// <summary>GIF's LZW: codes grow from 9 to 12 bits, and the table starts over when it is full.</summary>
    private static List<byte> Compress(byte[] pixels)
    {
        const int clear = 256;
        const int end = 257;
        var output = new List<byte>();
        var table = new Dictionary<(int Prefix, byte Next), int>();
        var (buffer, filled, size, next) = (0, 0, 9, end + 1);

        void Emit(int code)
        {
            buffer |= code << filled;
            filled += size;
            while (filled >= 8)
            {
                output.Add((byte)buffer);
                buffer >>= 8;
                filled -= 8;
            }
        }

        Emit(clear);
        int prefix = pixels[0];
        foreach (var pixel in pixels.Skip(1))
        {
            if (table.TryGetValue(key: (prefix, pixel), value: out var known))
            {
                prefix = known;
                continue;
            }

            Emit(prefix);
            if (next < MaxCodes)
            {
                table[(prefix, pixel)] = next;
                size = next == 1 << size ? size + 1 : size;
                next++;
            }
            else
            {
                Emit(clear);
                table.Clear();
                (size, next) = (9, end + 1);
            }

            prefix = pixel;
        }

        Emit(prefix);
        // The reader adds an entry for that code too, which may widen the next one.
        size = next == 1 << size && size < 12 ? size + 1 : size;
        Emit(end);
        if (filled > 0)
        {
            output.Add((byte)buffer);
        }

        return output;
    }

    private static void WriteBlocks(BinaryWriter writer, List<byte> data)
    {
        foreach (var block in data.Chunk(255))
        {
            writer.Write((byte)block.Length);
            writer.Write(block);
        }

        writer.Write((byte)0);
    }

    private static int Rgb(Rgba pixel) => pixel.R << 16 | pixel.G << 8 | pixel.B;

    private static int ToIndex(int color) => color >> 16 & 0xE0 | color >> 11 & 0x1C | color >> 6 & 0x03;

    private static int FromIndex(int index) =>
        (index >> 5) * 255 / 7 << 16 | (index >> 2 & 7) * 255 / 7 << 8 | (index & 3) * 255 / 3;
}
