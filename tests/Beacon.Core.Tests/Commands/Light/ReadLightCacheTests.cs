namespace Beacon.Core.Tests.Commands.Light;

public class ReadLightCacheTests
{
    private static readonly TileCoordinate Tile = new(X: 3, Y: -2);

    private static byte[] Written() =>
        new WriteLightCache().Execute([TestLightCaches.Beacon(Tile, (Tile, 0f), (Tile with { X = 4 }, 1f))]);

    private static void Rejects(byte[] bytes) =>
        Assert.Throws<FormatException>(() => new ReadLightCache().Execute(bytes));

    private static byte[] Changed(int at, byte value)
    {
        var bytes = Written();
        bytes[at] = value;
        return bytes;
    }

    [Fact]
    public void RejectsAnotherMagic() => Rejects(Changed(at: 0, value: (byte)'X'));

    [Fact]
    public void RejectsAnotherVersion() => Rejects(Changed(at: 4, value: 99));

    [Fact]
    public void RejectsAFileCutShortAnywhere()
    {
        var bytes = Written();
        for (var length = 0; length < bytes.Length; length++)
        {
            Rejects(bytes[..length]);
        }
    }

    [Fact]
    public void RejectsAnOverlongFile() => Rejects([.. Written(), 0]);

    [Fact]
    public void RejectsADamagedCount() => Rejects(Changed(at: 9, value: 0xFF));
}
