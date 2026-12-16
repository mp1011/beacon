namespace Beacon.Core.Tests.Commands.Light;

public class WriteLightCacheTests
{
    private static readonly TileCoordinate First = new(X: 3, Y: -20);
    private static readonly TileCoordinate Second = new(X: -100, Y: 7);

    [Fact]
    public void WhatItWritesReadsBackTheSame()
    {
        // Lit tiles at both ends of the window, a run of them, and a lone one.
        CachedBeaconLight[] written =
        [
            TestLightCaches.Beacon(
                First,
                (First with { X = First.X - 4, Y = First.Y - 4 }, 5.5f),
                (First, 0f),
                (First with { X = First.X + 1 }, 1f),
                (First with { X = First.X + 4, Y = First.Y + 4 }, MathF.Sqrt(32))
            ),
            TestLightCaches.Beacon(Second),
        ];

        var read = new ReadLightCache().Execute(new WriteLightCache().Execute(written));

        Assert.Equal(expected: written.Select(beacon => beacon.Tile), actual: read.Select(beacon => beacon.Tile));
        Assert.Equal(expected: written.Select(beacon => beacon.Key), actual: read.Select(beacon => beacon.Key));
        Assert.Equal(
            expected: written.Select(beacon => beacon.Window.Origin),
            actual: read.Select(beacon => beacon.Window.Origin)
        );
        Assert.Equal(
            expected: written.Select(beacon => beacon.Window.PathLengths),
            actual: read.Select(beacon => beacon.Window.PathLengths)
        );
    }

    [Fact]
    public void UnreachedTilesTakeNoRoom()
    {
        var dark = new WriteLightCache().Execute([TestLightCaches.Beacon(First)]);
        var lit = new WriteLightCache().Execute([TestLightCaches.Beacon(First, (First, 0f))]);

        Assert.True(dark.Length < 9 * 9 * sizeof(float));
        Assert.True(lit.Length > dark.Length);
    }
}
