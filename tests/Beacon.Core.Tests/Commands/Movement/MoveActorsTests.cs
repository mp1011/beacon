namespace Beacon.Core.Tests.Commands.Movement;

public class MoveActorsTests
{
    private readonly Player _player = new() { BoxLeft = -200 };
    private readonly Orc _orc = new() { BoxLeft = 200 };
    private readonly JawBat _jawBat = new();
    private readonly TileMap _map = TestTileMaps.Open();

    private MoveActors Build()
    {
        var findSolidTiles = new FindSolidTiles(_map.TypeFinder());
        var moveBody = new MoveBody(new ApplyGravity(), moveWithTileCollision: _map.Collider());
        var moveBodies = new MoveBodiesWithoutOverlap(moveBody, separateBodies: _map.Separator());
        _orc.InitialState = TestOrcBehaviors.Graph(_player).Execute();
        var farAway = TestJawBatBehaviors.FarAwayPlayer();
        _jawBat.InitialState = TestJawBatBehaviors.Graph(player: farAway, TestTileMaps.Open()).Execute();

        var roster = TestRosters.Of(_orc);
        roster.JawBats.Add(_jawBat);
        return new MoveActors(
            _player,
            roster,
            moveBody,
            new PushOutOfTiles(findSolidTiles),
            runEnemyBehavior: TestEnemyBehaviors.Run(roster, _map),
            moveBodies,
            new StompEnemy(_player, damageEnemy: TestDamage.Unscaled()),
            new StompJawBat(_player, damageEnemy: TestDamage.Unscaled()),
            new StompScittertooth(_player, damageEnemy: TestDamage.Unscaled())
        );
    }

    [Fact]
    public void MovesEveryActor()
    {
        Build().Execute();

        Assert.Equal(expected: ApplyGravity.Gravity, actual: _player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: _orc.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: _jawBat.Velocity.Y);
    }

    [Fact]
    public void TheJawBatFallsAndIsStoppedByTheFloor()
    {
        for (var x = -3; x <= 3; x++)
        {
            _map.SetSolid(x, y: 5);
        }

        var moveActors = Build();
        for (var step = 0; step < 120 && !_jawBat.Collision.IsGrounded; step++)
        {
            moveActors.Execute();
        }

        Assert.True(_jawBat.Collision.IsGrounded);
        Assert.Equal(expected: 5 * TileMap.TileSize, actual: _jawBat.BoxBottom);
    }

    [Fact]
    public void TheJawBatIsStoppedByAWall()
    {
        for (var y = -1; y <= 10; y++)
        {
            _map.SetSolid(x: 2, y);
        }

        // It has no wings here, so it walks along a floor. It steers itself, so home is put far past the wall.
        for (var x = -3; x < 2; x++)
        {
            _map.SetSolid(x, y: 5);
        }

        _jawBat.HomePosition = new PixelPoint(X: 20 * TileMap.TileSize, Y: 0);
        var moveActors = Build();
        for (var step = 0; step < 600; step++)
        {
            moveActors.Execute();
        }

        Assert.Equal(expected: 2 * TileMap.TileSize, actual: _jawBat.BoxRight);
    }
}
