using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Integration;

/// <summary>Dying, walking away and coming back, through the whole fixed step. The camera follows the player.</summary>
public class RespawnTests : StepSimulationFixture
{
    private const int DeathX = 160;

    public RespawnTests() =>
        _provider.GetRequiredService<DarkLevelBands>().Bands =
            [new(UpToDistance: null, StaminaLimit: 100, RespawnHpLimit: 100)];

    /// <summary>Puts the player and the camera far from the floor's enemies, or back.</summary>
    private void MovePlayerTo(int x)
    {
        _player.BoxLeft = x;
        _player.BoxTop = FloorTop - _player.Height;
        _player.Velocity.Y = 0;
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
    }

    private void WalkAwayAndBack()
    {
        MovePlayerTo(5 * Camera.ViewWidth);
        Step();
        MovePlayerTo(40);
    }

    [Fact]
    public void AnOrcCanDieAndRespawnAgainAndAgain()
    {
        var orc = _provider.AddOrc();
        orc.Position.X = DeathX;
        orc.Position.Y = FloorTop;
        MovePlayerTo(40);

        for (var death = 0; death < 2; death++)
        {
            orc.Health = 0;
            Step(count: 5);
            Assert.True(orc.IsDead());

            WalkAwayAndBack();

            Assert.Equal(
                expected: (orc.MaxHealth, DeathX, FloorTop),
                actual: (orc.Health, orc.Position.X, orc.Position.Y)
            );
        }
    }

    [Fact]
    public void AJawBatKilledInTheAirRespawnsWhereItLandedAndHoversThere()
    {
        var jawBat = _provider.AddJawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];
        jawBat.Position.X = DeathX;
        jawBat.Position.Y = FloorTop - 100;
        jawBat.SettleHere();
        jawBat.Health = 0;
        // Out of its sight, so that it only hovers once it is back.
        MovePlayerTo(5 * Camera.ViewWidth);

        Step();
        Assert.True(jawBat.IsDead()); // still in the air
        for (var i = 0; i < 120 && jawBat.IsDead(); i++)
        {
            Step();
        }

        Assert.False(jawBat.IsDead());
        Assert.InRange(actual: jawBat.Position.Y, low: FloorTop - TileMap.TileSize, high: FloorTop);
        for (var i = 0; i < 180; i++)
        {
            Step();
            Assert.NotEqual(expected: EnemyAnimations.Hurt, actual: jawBat.Sprite.Animation);
        }

        Assert.InRange(
            actual: jawBat.Position.X,
            low: DeathX - jawBat.DriftRange - 1,
            high: DeathX + jawBat.DriftRange + 1
        );
    }
}
