namespace Beacon.Core.Tests.Commands.World;

/// <summary>Two regions side by side, 20 tiles wide, of which the test chooses those loaded.</summary>
public class SetAsideUnloadedEnemiesTests
{
    private const int Border = 20;

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly WorldStreaming _world = new();
    private readonly EnemyRoster _roster = new();
    private readonly EnemiesSetAside _setAside = new();
    private readonly TileRegion _home = Region(name: "home", x: 0);
    private readonly TileRegion _away = Region(name: "away", x: Border);

    public SetAsideUnloadedEnemiesTests() => _world.Regions = [_home, _away];

    private static TileRegion Region(string name, int x) =>
        new ReadRegionTileMap().Execute(TestWorlds.File(TestWorlds.Region(name: name, x: x, y: 0)));

    private void Load(params TileRegion[] regions)
    {
        new PlaceTileRegions(_map).Execute(regions);
        _world.Loaded = _map.Regions;
        Execute();
    }

    private void Execute() => new SetAsideUnloadedEnemies(tileMap: _map, _world, _roster, _setAside).Execute();

    private Orc OrcOn(int x)
    {
        var orc = new Orc();
        new PlaceOnTile().Execute(body: orc, tile: new TileCoordinate(X: x, Y: 10));
        _roster.Orcs.Add(orc);
        return orc;
    }

    [Fact]
    public void KeepsOnlyTheEnemiesOfTheLoadedRegionsInPlay()
    {
        var near = OrcOn(x: 5);
        var far = OrcOn(x: Border + 5);

        Load(_home);

        Assert.Same(expected: near, actual: Assert.Single(_roster.Orcs));
        Assert.Same(expected: far, actual: Assert.Single(_setAside.Orcs));
    }

    [Fact]
    public void SwapsThemWhenTheOtherRegionIsLoadedInstead()
    {
        var first = OrcOn(x: 5);
        var second = OrcOn(x: Border + 5);
        Load(_home);

        Load(_away);

        Assert.Same(expected: second, actual: Assert.Single(_roster.Orcs));
        Assert.Same(expected: first, actual: Assert.Single(_setAside.Orcs));
    }

    [Fact]
    public void SetsAsideAndBringsBackEveryKind()
    {
        var tile = new TileCoordinate(X: Border + 5, Y: 10);
        var orc = OrcOn(tile.X);
        var jawBat = new JawBat();
        var scittertooth = new Scittertooth();
        new PlaceOnTile().Execute(body: jawBat, tile);
        new PlaceOnTile().Execute(body: scittertooth, tile);
        _roster.JawBats.Add(jawBat);
        _roster.Scittertooths.Add(scittertooth);

        Load(_home);
        Assert.Empty(_roster.All);

        Load(_home, _away);
        Assert.Equal(expected: [orc, jawBat, scittertooth], actual: _roster.All);
        Assert.Empty(_setAside.Orcs);
        Assert.Empty(_setAside.JawBats);
        Assert.Empty(_setAside.Scittertooths);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void AnEnemyIsOutOfPlayFromTheFirstPixelInAnUnloadedRegion(int pixelsAcross, bool inPlay)
    {
        var orc = OrcOn(x: 5);
        orc.BoxLeft = Border * TileMap.TileSize - orc.Width + pixelsAcross;

        Load(_home);
        Assert.Equal(expected: inPlay, actual: _roster.Orcs.Contains(orc));

        Load(_away);
        Assert.DoesNotContain(expected: orc, collection: _roster.Orcs);

        Load(_home, _away);
        Assert.Contains(expected: orc, collection: _roster.Orcs);
    }

    [Fact]
    public void AnEnemyReachingOutsideEveryRegionStaysInPlay()
    {
        var orc = OrcOn(x: 0);
        orc.BoxLeft = -1;

        Load(_home);

        Assert.Same(expected: orc, actual: Assert.Single(_roster.Orcs));
    }

    [Fact]
    public void ALevelsEnemiesAreLeftAlone()
    {
        Load(_home);
        var orc = OrcOn(x: Border + 5);
        TestTileMaps.TextParser(_map).Execute("P.N\n###");

        Execute();

        Assert.Same(expected: orc, actual: Assert.Single(_roster.Orcs));
    }
}
