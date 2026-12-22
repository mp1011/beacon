namespace Beacon.Core.Tests.Integration;

/// <summary>The JawBat's whole step (behavior, wings, physics, animation) played out over time.</summary>
public class JawBatFlightTests
{
    private const int TenSeconds = 10 * FixedStepAccumulator.StepsPerSecond;
    private const int ThreeSeconds = 3 * FixedStepAccumulator.StepsPerSecond;
    private const int HomeTile = 10;

    /// <summary>The floor's top is this many tiles under the bottom of the home tile.</summary>
    private const int TilesOfAirBelow = 2;

    private const int FloorRow = HomeTile + 1 + TilesOfAirBelow;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly JawBat _jawBat;
    private readonly Player _player = TestJawBatBehaviors.FarAwayPlayer();
    private readonly RunEnemyBehavior _behavior;
    private readonly MoveBody _moveBody;
    private readonly AdvanceActorAnimation _advance;

    public JawBatFlightTests()
    {
        for (var x = -10; x <= 30; x++)
        {
            _map.SetSolid(x, y: FloorRow);
        }

        var template = new JawBatTemplate();
        template.Prototype.Sprite.Sheets = [TestSpriteSheets.Flying()];
        _map.EnemySpawns = [TestEnemyTypes.JawBatAt(x: 10, y: HomeTile)];
        var roster = new EnemyRoster();
        new SpawnActors(
            tileMap: _map,
            new Player(),
            roster,
            new EnemiesSetAside(),
            TestEnemyTypes.Templates(jawBat: template),
            new PlaceOnTile()
        ).Execute();
        _jawBat = Assert.Single(roster.JawBats);
        _behavior = TestJawBatBehaviors.Build(_jawBat, _player);
        _moveBody = new MoveBody(
            new ApplyGravity(),
            moveWithTileCollision: _map.Collider()
        );
        _advance = new AdvanceActorAnimation(_jawBat.Sprite);
    }

    private void Step()
    {
        _behavior.Execute();
        _moveBody.Execute(_jawBat);
        _advance.Execute();
    }

    [Fact]
    public void HoversNearHomeWithoutTouchingTheFloor()
    {
        var home = _jawBat.HomePosition;
        var (leftMost, rightMost) = (home.X, home.X);
        for (var step = 0; step < TenSeconds; step++)
        {
            Step();

            Assert.False(condition: _jawBat.Collision.IsGrounded, userMessage: $"grounded on step {step}");
            Assert.InRange(
                actual: _jawBat.Position.Y,
                low: home.Y - TileMap.TileSize,
                high: home.Y + TileMap.TileSize
            );
            leftMost = Math.Min(leftMost, _jawBat.Position.X);
            rightMost = Math.Max(rightMost, _jawBat.Position.X);
        }

        var slack = TileMap.TileSize / 4;
        Assert.InRange(
            actual: leftMost,
            low: home.X - JawBatTuning.DriftRange - slack,
            high: home.X - JawBatTuning.DriftRange / 2
        );
        Assert.InRange(
            actual: rightMost,
            low: home.X + JawBatTuning.DriftRange / 2,
            high: home.X + JawBatTuning.DriftRange + slack
        );
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void SettlesAboveAndBesideAPlayerStandingInRange(int side)
    {
        PlayerStandsBelowHome(pixelsFromHome: side * JawBatTuning.AggroRangeX / 2);

        for (var step = 0; step < ThreeSeconds; step++)
        {
            Step();
        }

        var slack = TileMap.TileSize / 2;
        var targetX = _player.Position.X - side * JawBatTuning.OffsetBesidePlayer;
        var targetY = _player.Position.Y - JawBatTuning.HeightAbovePlayer;
        Assert.InRange(actual: _jawBat.Position.X, low: targetX - slack, high: targetX + slack);
        Assert.InRange(actual: _jawBat.Position.Y, low: targetY - slack, high: targetY + slack);
    }

    [Fact]
    public void DriftsBackHomeOnceThePlayerHasGone()
    {
        var home = _jawBat.HomePosition;
        PlayerStandsBelowHome(pixelsFromHome: JawBatTuning.AggroRangeX * 3 / 4);
        for (var step = 0; step < ThreeSeconds; step++)
        {
            Step();
        }

        Assert.True(
            condition: _jawBat.Position.X > home.X + JawBatTuning.DriftRange,
            userMessage: "it never left home"
        );
        _player.Position.X = home.X + 100 * JawBatTuning.AggroRangeX;
        for (var step = 0; step < TenSeconds; step++)
        {
            Step();
        }

        var slack = TileMap.TileSize / 2;
        Assert.InRange(
            actual: _jawBat.Position.X,
            low: home.X - JawBatTuning.DriftRange - slack,
            high: home.X + JawBatTuning.DriftRange + slack
        );
        Assert.InRange(
            actual: _jawBat.Position.Y,
            low: home.Y - TileMap.TileSize,
            high: home.Y + TileMap.TileSize
        );
    }

    /// <summary>Puts the player's feet on the floor, this far to the side of the JawBat's home.</summary>
    private void PlayerStandsBelowHome(int pixelsFromHome)
    {
        _player.Position.X = _jawBat.HomePosition.X + pixelsFromHome;
        _player.Position.Y = FloorRow * TileMap.TileSize;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-5)]
    public void ComesBackToItsHomeHeight(int tilesLower)
    {
        var home = _jawBat.HomePosition;
        _jawBat.Position.Y += tilesLower * TileMap.TileSize;

        for (var step = 0; step < TenSeconds; step++)
        {
            Step();
        }

        Assert.InRange(
            actual: _jawBat.Position.Y,
            low: home.Y - TileMap.TileSize,
            high: home.Y + TileMap.TileSize
        );
    }
}
