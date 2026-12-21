namespace Beacon.Core.Tests.Commands.Behavior;

public class ScaleEnemyToDarkBandTests
{
    private const int Width = TestDarkLevels.BandWidth;

    private readonly Orc _orc = new();

    [Fact]
    public void AnEnemyThatWalksIntoADarkerBandTakesItsMultipliers()
    {
        var bands = TestDarkLevels.Bands();
        bands.Bands[0] = bands.Bands[0] with { SpeedMultiplier = 0.5f, SightMultiplier = 0.25f };
        bands.Bands[1] = bands.Bands[1] with { SpeedMultiplier = 2, SightMultiplier = 3 };
        var scale = new ScaleEnemyToDarkBand(TestDarkLevels.Finder(bands));
        PlaceOnTile(Width);
        scale.Execute(_orc);
        var near = (_orc.SpeedMultiplier, _orc.SightMultiplier);

        PlaceOnTile(Width + 1);
        scale.Execute(_orc);

        Assert.Equal(expected: ((0.5f, 0.25f), (2f, 3f)), actual: (near, (_orc.SpeedMultiplier, _orc.SightMultiplier)));
    }

    [Fact]
    public void WithoutBandsNothingIsScaled()
    {
        _orc.SpeedMultiplier = 2;
        _orc.SightMultiplier = 2;

        new ScaleEnemyToDarkBand(TestDarkLevels.Finder(new DarkLevelBands())).Execute(_orc);

        Assert.Equal(expected: (1f, 1f), actual: (_orc.SpeedMultiplier, _orc.SightMultiplier));
    }

    private void PlaceOnTile(int x)
    {
        _orc.BoxLeft = x * TileMap.TileSize + TileMap.TileSize / 2 - _orc.Width / 2;
        _orc.BoxTop = TileMap.TileSize / 2 - _orc.Height / 2;
    }

    private static ScaleEnemyToDarkBand Scale(DarkLevelBands bands) =>
        new(TestDarkLevels.Finder(bands));

    private static void PlaceEnemyOnTile(IEnemy enemy, int x)
    {
        enemy.BoxLeft = x * TileMap.TileSize + TileMap.TileSize / 2 - enemy.Width / 2;
        enemy.BoxTop = TileMap.TileSize / 2 - enemy.Height / 2;
    }

    [Fact]
    public void AListedLevelReplacesTheSharedSightAndTheOthersKeepIt()
    {
        var bands = TestDarkLevels.Bands();
        bands.Bands[0] = bands.Bands[0] with { SightMultiplier = 0.5f };
        bands.Bands[1] = bands.Bands[1] with { SightMultiplier = 0.5f };
        var scittertooth = new Scittertooth { SightMultiplierByLevel = { [1] = 0.1f } };
        var scale = Scale(bands);

        PlaceEnemyOnTile(enemy: scittertooth, x: Width);
        scale.Execute(scittertooth);
        var level0 = scittertooth.SightMultiplier;
        PlaceEnemyOnTile(enemy: scittertooth, x: Width + 1);
        scale.Execute(scittertooth);

        Assert.Equal(expected: (0.5f, 0.1f), actual: (level0, scittertooth.SightMultiplier));
    }

    [Fact]
    public void AnEnemyWithoutOverridesIsUnaffected()
    {
        var bands = TestDarkLevels.Bands();
        bands.Bands[1] = bands.Bands[1] with { SightMultiplier = 0.5f };
        var orc = new Orc();
        PlaceEnemyOnTile(enemy: orc, x: Width + 1);

        Scale(bands).Execute(orc);

        Assert.Equal(expected: 0.5f, actual: orc.SightMultiplier);
    }
}
