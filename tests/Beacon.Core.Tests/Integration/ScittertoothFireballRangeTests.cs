namespace Beacon.Core.Tests.Integration;

/// <summary>When a Scittertooth shoots: the player's distance, height and cover, and its stamina.</summary>
public sealed class ScittertoothFireballRangeTests : ScittertoothFireballFixture
{
    [Theory]
    [InlineData(Min)]
    [InlineData(120)]
    [InlineData(Max)]
    public void ItShootsAPlayerWithinRangeAndLevel(int distance)
    {
        PlayerAt(distance);

        Watch(120);

        Assert.NotEmpty(_shots);
    }

    [Theory]
    [InlineData(Min - 10)]
    [InlineData(0)]
    [InlineData(Max + 20)]
    public void ItDoesNotShootAPlayerCloserThanTheMinimumOrBeyondTheMaximum(int distance)
    {
        PlayerAt(distance);

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void TheMaximumDoesNotGrowWithTheSightMultiplier()
    {
        _scittertooth.SightRangeX = 1_000;
        PlayerAt(Max + 40);

        Watch(240);

        Assert.Empty(_shots);
    }

    [Fact]
    public void ItShootsAtAPlayerBehindAWallAndTheFireballBurstsOnIt()
    {
        var wallX = (_scittertooth.BoxCentreX + 60) / TileMap.TileSize;
        for (var y = 6; y < 10; y++)
        {
            Solid(x: wallX, y: y);
        }

        Watch(240);

        Assert.NotEmpty(_shots);
        Assert.Contains(collection: _shots, filter: shot => shot.IsExploding);
        Assert.Equal(expected: 0, actual: HealthLost);
    }

    [Fact]
    public void ItShootsAtAPlayerWellAboveItButWithinItsSight()
    {
        var platformX = (_scittertooth.BoxCentreX + 120) / TileMap.TileSize;
        for (var x = platformX - 3; x <= platformX + 3; x++)
        {
            Solid(x: x, y: 7);
        }

        _player.BoxTop = 7 * TileMap.TileSize - _player.Height;

        Watch(240);

        Assert.NotEmpty(_shots);
    }

    [Fact]
    public void ItStopsShootingOnceThePlayerIsOutOfItsSight()
    {
        WatchUntilItShoots();

        _scittertooth.SightRangeY = 0;
        _player.BoxTop -= TileMap.TileSize;
        _scittertooth.SightRangeX = 1;

        Watch(400);

        Assert.Single(_shots);
    }

    [Fact]
    public void WithAStaminaLimitBelowTheCostItNeverShoots()
    {
        _scittertooth.MaxStamina = 90;
        _scittertooth.Stamina = 90;

        Watch(600);

        Assert.Empty(_shots);
    }

    [Fact]
    public void WithAHigherLimitAndFasterRecoveryItShootsMoreOften()
    {
        _scittertooth.FireballDamage = 0;
        _scittertooth.FireballCooldownSteps = 0;
        _scittertooth.MaxStamina = 100;
        _scittertooth.Stamina = 100;
        _scittertooth.StaminaRecoveryPerSecond = 20;
        Watch(1800);
        var slow = _shots.Count;

        _shots.Clear();
        _scittertooth.StaminaRecoveryPerSecond = 60;
        _scittertooth.Stamina = 100;
        Watch(1800);
        var fast = _shots.Count;

        Assert.InRange(actual: slow, low: 1, high: fast - 1);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void ItShootsUpToItsVerticalRangeEvenBeyondItsSight(int pixelsTooFar, bool shoots)
    {
        const int Drop = 4 * TileMap.TileSize;
        _scittertooth.SightRangeY = 1;
        _scittertooth.FireballRangeY = Drop - pixelsTooFar;
        StandOnALedge(tilesUp: 4);

        Watch(240);

        Assert.Equal(expected: shoots, actual: _shots.Count > 0);
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(0, false)]
    public void ItShootsACloserPlayerOnlyWhenTheyAreOnAnotherLevel(int tilesUp, bool shoots)
    {
        StandOnALedge(tilesUp);
        _scittertooth.BiteDistance = 0;
        PlayerAt(Min / 2);

        Watch(240);

        Assert.Equal(expected: shoots, actual: _shots.Count > 0);
    }

    /// <summary>Puts it on a ledge that far above the floor the player stands on, too narrow to walk on.</summary>
    private void StandOnALedge(int tilesUp)
    {
        if (tilesUp > 0)
        {
            Solid(x: 2, y: 10 - tilesUp);
            Solid(x: 3, y: 10 - tilesUp);
        }

        _scittertooth.BoxTop = FloorTop - tilesUp * TileMap.TileSize - Height;
    }
}
