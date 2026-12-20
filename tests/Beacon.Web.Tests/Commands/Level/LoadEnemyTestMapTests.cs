namespace Beacon.Web.Tests.Commands.Level;

public class LoadEnemyTestMapTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    public LoadEnemyTestMapTests() => Get<LoadEnemyTypes>().Execute();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Theory]
    [InlineData("JawBat")]
    [InlineData("Orc")]
    public void LoadsAMapWithAnEnemyPerDarkLevelBand(string name)
    {
        Assert.True(Get<LoadEnemyTestMap>().Execute(name));

        Assert.Equal(expected: DarkLevelBands.BandCount, actual: Get<TileMap>().EnemySpawns.Count);
    }

    [Fact]
    public void AnUnknownNameLoadsNothing()
    {
        Assert.False(Get<LoadEnemyTestMap>().Execute("Dragon"));

        Assert.Empty(Get<TileMap>().EnemySpawns);
    }

    [Fact]
    public void WarpingToARequestedTestMapConsumesTheRequestAndALevelWarpEndsTheTest()
    {
        Get<InputState>().RequestedEnemyTest = "Orc";
        Get<WarpToRequestedLevel>().Execute();
        Assert.Null(Get<InputState>().RequestedEnemyTest);
        Assert.Equal(expected: "Orc", actual: Get<EnemyTestState>().Name);

        Get<InputState>().RequestedLevel = 3;
        Get<WarpToRequestedLevel>().Execute();
        Assert.Null(Get<EnemyTestState>().Name);
    }
}
