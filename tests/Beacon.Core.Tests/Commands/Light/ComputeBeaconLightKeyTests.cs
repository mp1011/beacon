namespace Beacon.Core.Tests.Commands.Light;

public class ComputeBeaconLightKeyTests
{
    private static readonly TileCoordinate Tile = new(X: 3, Y: -2);

    private readonly ComputeBeaconLightKey _compute = new(new LightSpreadTuning());

    private byte[] Key(TileCoordinate tile, int version = 1, int? solidAt = null)
    {
        var solid = new bool[81];
        if (solidAt is { } index)
        {
            solid[index] = true;
        }

        return _compute.Execute(beacon: tile, lightVersion: version, solid);
    }

    [Fact]
    public void TheSameInputsGiveTheSameKey() => Assert.Equal(expected: Key(Tile), actual: Key(Tile));

    [Fact]
    public void AnotherTileGivesAnotherKey()
    {
        Assert.NotEqual(expected: Key(Tile), actual: Key(Tile with { X = 4 }));
        Assert.NotEqual(expected: Key(Tile), actual: Key(Tile with { Y = 4 }));
    }

    [Fact]
    public void AnotherLightVersionGivesAnotherKey() =>
        Assert.NotEqual(expected: Key(Tile, version: 1), actual: Key(Tile, version: 2));

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(80)]
    public void ASolidTileAnywhereInTheWindowGivesAnotherKey(int index) =>
        Assert.NotEqual(expected: Key(Tile), actual: Key(Tile, solidAt: index));
}
