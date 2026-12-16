namespace Beacon.Core.Tests.Commands.Behavior;

public class KillEnemyNearBeaconTests
{
    private readonly TestLevelZero _level = new();
    private readonly Orc _orc = new();

    private void Kill(int tileX)
    {
        TestLevelZero.Place(enemy: _orc, tileX, tileY: 0);
        new KillEnemyNearBeacon(darkLevelBands: _level.Bands, measureLightDistance: _level.Distance).Execute(_orc);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(TestLevelZero.KillDistance)]
    public void KillsAnEnemyWithinTheKillDistanceWhateverItsHitpoints(int tileX)
    {
        _orc.MaxHealth = 100_000;
        _orc.Health = 100_000;

        Kill(tileX);

        Assert.Equal(expected: 0, actual: _orc.Health);
    }

    [Fact]
    public void SparesAnEnemyJustOutside()
    {
        Kill(TestLevelZero.KillDistance + 1);

        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
    }

    [Fact]
    public void KillsNothingWithoutAKillDistance()
    {
        _level.Bands.KillDistance = null;

        Kill(tileX: 1);

        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
    }
}
