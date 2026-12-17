namespace Beacon.Core.Commands.World;

/// <summary>
/// Reads the bytes <see cref="WriteSecondaryRegion"/> writes, rebuilding the tiles over the region's full bounds. Throws
/// <see cref="FormatException"/> for another magic or version, a layer Order of 0, stored tiles outside the bounds, and a
/// file shorter or longer than its header says.
/// </summary>
public sealed class ReadSecondaryRegion
{
    public SecondaryRegionTiles Execute(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var reader = new BinaryReader(stream);
        try
        {
            if (!reader.ReadBytes(4).AsSpan().SequenceEqual(Encoding.ASCII.GetBytes(WriteSecondaryRegion.Magic)))
            {
                throw new FormatException(
                    $"This is not a secondary region: it does not start with {WriteSecondaryRegion.Magic}."
                );
            }

            var version = reader.ReadUInt16();
            if (version != WriteSecondaryRegion.Version)
            {
                throw new FormatException($"Secondary region version {version} is not supported.");
            }

            var name = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()));
            var order = reader.ReadInt32();
            var parallaxX = reader.ReadDouble();
            var parallaxY = reader.ReadDouble();
            var repeat = reader.ReadByte();
            var bounds = new Rectangle(
                x: reader.ReadInt32(),
                y: reader.ReadInt32(),
                width: reader.ReadUInt16(),
                height: reader.ReadUInt16()
            );
            var sheet = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()));
            var stored = new Rectangle(
                x: reader.ReadInt32(),
                y: reader.ReadInt32(),
                width: reader.ReadUInt16(),
                height: reader.ReadUInt16()
            );

            if (order == 0 || repeat > 3 || double.IsNaN(parallaxX) || double.IsNaN(parallaxY))
            {
                throw new FormatException("The layer settings are not valid.");
            }

            var inside = stored.Width == 0 || stored.Height == 0
                ? stored.Width == 0 && stored.Height == 0
                : bounds.Contains(stored);
            if (!inside)
            {
                throw new FormatException("The stored tiles are not inside the region's bounds.");
            }

            // Checked before the tiles are allocated, as a damaged header can ask for billions.
            if (stream.Length - stream.Position != 2L * stored.Width * stored.Height)
            {
                throw new FormatException($"The file does not hold exactly {stored.Width} x {stored.Height} tiles.");
            }

            var tiles = new int[bounds.Width, bounds.Height];
            for (var y = 0; y < stored.Height; y++)
            {
                for (var x = 0; x < stored.Width; x++)
                {
                    tiles[stored.X - bounds.X + x, stored.Y - bounds.Y + y] = reader.ReadUInt16();
                }
            }

            var layer = new SecondaryLayer(
                Order: order,
                ParallaxX: parallaxX,
                ParallaxY: parallaxY,
                RepeatX: (repeat & 1) != 0,
                RepeatY: (repeat & 2) != 0
            );
            return new SecondaryRegionTiles(new WorldRegion(name, bounds, layer), sheet, tiles);
        }
        catch (EndOfStreamException exception)
        {
            throw new FormatException(message: "The file ends inside its header.", innerException: exception);
        }
    }
}
