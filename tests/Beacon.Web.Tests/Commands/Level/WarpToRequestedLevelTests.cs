namespace Beacon.Web.Tests.Commands.Level;

public class WarpToRequestedLevelTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    public WarpToRequestedLevelTests() => Get<LoadEnemyTypes>().Execute();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Fact]
    public void LoadsTheRequestedLevelOnce()
    {
        Get<InputState>().RequestedLevel = 2;

        Get<WarpToRequestedLevel>().Execute();

        Assert.Equal(expected: new TileCoordinate(X: 12, Y: 28), actual: Get<TileMap>().Spawn);
        Assert.Null(Get<InputState>().RequestedLevel);
    }

    [Fact]
    public void LoadsTheRequestedWorldOnce()
    {
        Get<InputState>().WorldRequested = true;

        Get<WarpToRequestedLevel>().Execute();

        Assert.NotEmpty(Get<TileMap>().Beacons);
        Assert.False(Get<InputState>().WorldRequested);
    }

    [Fact]
    public void WithoutARequestLeavesTheGameAlone()
    {
        var player = Get<Player>();
        player.BoxLeft = 123;

        Get<WarpToRequestedLevel>().Execute();

        Assert.Empty(Get<TileMap>().Regions);
        Assert.Equal(expected: 123, actual: player.BoxLeft);
    }
}
