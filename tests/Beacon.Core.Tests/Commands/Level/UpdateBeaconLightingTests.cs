namespace Beacon.Core.Tests.Commands.Level;

public class UpdateBeaconLightingTests
{
    private static readonly SpriteFrame Frame = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 22),
        Hitbox: new PixelRect(X: 2, Y: 1, Width: 17, Height: 20),
        Origin: new PixelPoint(X: 10, Y: 7)
    );

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();
    private readonly Player _player = new();
    private readonly PlayerVitals _vitals = new() { LightCharges = 1 };
    private readonly InputState _input = new();
    private readonly BeaconLighting _lighting = new();
    private readonly UpdateBeaconLighting _update;

    public UpdateBeaconLightingTests()
    {
        // The lit Beacon is far from the unlit one the player stands at.
        _map.SetBeacon(x: 100, y: 0);
        _map.AddBeacon(x: 3, y: 0, active: false);
        var sheets = new BeaconSheets { Sheets = [TestSpriteSheets.Of(BeaconAnimations.Idle, Frame)] };
        new PlaceBeaconsOnTiles(tileMap: _map, beaconSheets: sheets).Execute();
        foreach (var beacon in _map.Beacons)
        {
            beacon.Sprite.Animation = BeaconAnimations.Idle;
        }

        StandAtTheUnlitBeacon();
        var lightBeacon = new LightBeacon(_vitals, traceBeaconLight: Trace());
        _update = new UpdateBeaconLighting(
            new FindBeaconToLight(tileMap: _map, _player, _vitals),
            _input,
            _lighting,
            lightBeacon
        );
    }

    private TraceBeaconLight Trace() => new(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder());

    private LevelBeacon Unlit => _map.Beacons[1];

    private void StandAtTheUnlitBeacon()
    {
        _player.BoxLeft = Unlit.BoxLeft + 2;
        _player.BoxTop = Unlit.BoxTop + 2;
    }

    private void Hold(int steps)
    {
        _input.AttackHeld = true;
        for (var i = 0; i < steps; i++)
        {
            _update.Execute();
        }
    }

    [Fact]
    public void HoldingForOneStepShortOfThreeSecondsLightsNothing()
    {
        Hold(BeaconLighting.StepsRequired - 1);

        Assert.False(Unlit.Active);
        Assert.Equal(expected: 1, actual: _vitals.LightCharges);
        Assert.Same(expected: Unlit, actual: _lighting.Target);
    }

    [Fact]
    public void TheLastStepOfTheHoldLightsTheBeaconSpendsACharge()
    {
        Hold(BeaconLighting.StepsRequired);

        Assert.True(Unlit.Active);
        Assert.Equal(expected: 0, actual: _vitals.LightCharges);
        Assert.Null(_lighting.Target);
    }

    [Fact]
    public void LightingRetracesSoTilesNextToTheBeaconAreLit()
    {
        Trace().Execute();
        var beside = new TileCoordinate(X: 4, Y: 0);
        Assert.True(_light.PathLengthAt(beside) > 50);

        Hold(BeaconLighting.StepsRequired);

        Assert.True(_light.PathLengthAt(beside) < 2);
    }

    [Fact]
    public void ReleasingTheKeyStartsTheCountOver()
    {
        Hold(100);
        _input.AttackHeld = false;
        _update.Execute();
        Assert.Equal(expected: 0, actual: _lighting.StepsHeld);

        Hold(BeaconLighting.StepsRequired - 1);
        Assert.False(Unlit.Active);

        Hold(1);
        Assert.True(Unlit.Active);
    }

    [Fact]
    public void LeavingTheBeaconStartsTheCountOver()
    {
        Hold(100);
        _player.BoxLeft = Unlit.BoxRight + 50;
        _update.Execute();
        StandAtTheUnlitBeacon();

        Hold(BeaconLighting.StepsRequired - 1);

        Assert.False(Unlit.Active);
    }

    [Fact]
    public void WithNoLightChargesThereIsNoPromptAndNoLighting()
    {
        _vitals.LightCharges = 0;

        Hold(BeaconLighting.StepsRequired + 10);

        Assert.Null(_lighting.Target);
        Assert.False(Unlit.Active);
        Assert.Equal(expected: 0, actual: _lighting.StepsHeld);
    }

    [Fact]
    public void WithoutOverlappingAnyBeaconThereIsNoPromptAndNoProgress()
    {
        _player.BoxLeft = Unlit.BoxRight + 50;

        Hold(BeaconLighting.StepsRequired + 10);

        Assert.Null(_lighting.Target);
        Assert.False(Unlit.Active);
        Assert.Equal(expected: 1, actual: _vitals.LightCharges);
    }

    [Fact]
    public void AtAnAlreadyLitBeaconThereIsNoPromptAndNothingChanges()
    {
        var lit = _map.Beacons[0];
        _player.BoxLeft = lit.BoxLeft + 2;
        _player.BoxTop = lit.BoxTop + 2;

        Hold(BeaconLighting.StepsRequired + 10);

        Assert.Null(_lighting.Target);
        Assert.Equal(expected: 1, actual: _vitals.LightCharges);
    }

    [Fact]
    public void StandingAtTheBeaconShowsThePromptBeforeAnythingIsHeld()
    {
        _update.Execute();

        Assert.Same(expected: Unlit, actual: _lighting.Target);
        Assert.Equal(expected: 0f, actual: _lighting.Progress);
    }

    [Fact]
    public void ProgressRisesToOneOverTheHold()
    {
        Hold(BeaconLighting.StepsRequired / 2);

        Assert.Equal(expected: 0.5f, actual: _lighting.Progress, tolerance: 0.01f);
    }
}
