namespace Beacon.Web.Tests.Commands.Level;

public class WarpToRequestedLevelTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Fact]
    public void LoadsTheRequestedLevelOnce()
    {
        Get<InputState>().RequestedLevel = 2;

        Get<WarpToRequestedLevel>().Execute();

        Assert.Equal(new TileCoordinate(12, 28), Get<TileMap>().Spawn);
        Assert.Null(Get<InputState>().RequestedLevel);
    }

    [Fact]
    public void WithoutARequestLeavesTheGameAlone()
    {
        var player = Get<Player>();
        player.Position.X = 123;

        Get<WarpToRequestedLevel>().Execute();

        Assert.Empty(Get<TileMap>().Regions);
        Assert.Equal(123, player.Position.X);
    }
}
