namespace Beacon.Core.Tests.Integration;

/// <summary>What happens on the steps after a frame change puts a box into a tile or another body.</summary>
public class FrameChangeIntoTileTests : StepSimulationFixture
{
    private const int CeilingRow = 8;

    /// <summary>Where the tunnel's floor and ceiling end.</summary>
    private const int TunnelEnd = 10 * TileMap.TileSize;

    private static readonly string[] AllMoves =
    [
        PlayerAnimations.Idle,
        PlayerAnimations.Walk,
        PlayerAnimations.Turn,
        PlayerAnimations.Jump,
        PlayerAnimations.Crouch,
    ];

    /// <summary>A one-tile tunnel over the floor, and the player in it with a box 4 px too tall.</summary>
    private void WedgeInATunnel()
    {
        for (var x = 0; x < 20; x++)
        {
            var type = x < TunnelEnd / TileMap.TileSize ? TileType.Solid : TileType.Empty;
            _map.Set(x, y: 10, type);
        }

        for (var x = 0; x < TunnelEnd / TileMap.TileSize; x++)
        {
            Solid(x, y: CeilingRow);
        }

        var frame = TestSpriteSheets.Boxed(width: 12, height: TileMap.TileSize + 4);
        _player.Sprite.Wear(frame, animations: AllMoves);
        _player.BoxTop = FloorTop - _player.Height;
        _player.Collision.IsGrounded = true;
    }

    [Fact]
    public void AWedgedPlayerIsNotMoved()
    {
        WedgeInATunnel();

        Step(10);

        Assert.Equal(expected: (40, FloorTop), actual: (_player.BoxLeft, _player.BoxBottom));
    }

    [Fact]
    public void AWedgedPlayerCanWalkAlongTheTunnelAndFallOutOfItsEnd()
    {
        WedgeInATunnel();
        _input.RightHeld = true;

        Step(100);

        Assert.True(condition: _player.BoxLeft > TunnelEnd, userMessage: $"stopped at {_player.BoxLeft}");
        Assert.True(condition: _player.BoxBottom > FloorTop, userMessage: $"still at {_player.BoxBottom}");
    }

    [Fact]
    public void AWallAWedgedPlayerDidNotOverlapStillStopsThem()
    {
        WedgeInATunnel();
        Solid(x: 5, y: CeilingRow + 1);
        _input.RightHeld = true;

        Step(100);

        Assert.Equal(expected: (5 * TileMap.TileSize, FloorTop), actual: (_player.BoxRight, _player.BoxBottom));
    }

    [Fact]
    public void AWedgedPlayerCannotRiseIntoTheCeiling()
    {
        WedgeInATunnel();
        var top = _player.BoxTop;

        for (var i = 0; i < 40; i++)
        {
            _input.JumpPressed = i % 10 == 0;
            _input.JumpHeld = true;
            Step();

            Assert.True(condition: _player.BoxTop >= top, userMessage: $"rose to {_player.BoxTop}");
        }
    }

    [Fact]
    public void AFrameGrownUnderACeilingIsPushedClearOnTheNextMove()
    {
        // One row up, clear of the floor, so there is room to move down.
        for (var x = 0; x < 20; x++)
        {
            Solid(x, y: CeilingRow - 1);
        }

        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 18));
        _player.BoxTop = CeilingRow * TileMap.TileSize;
        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 20));

        _provider.GetRequiredService<MoveActors>().Execute();

        Assert.True(
            condition: _player.BoxTop >= CeilingRow * TileMap.TileSize,
            userMessage: $"top at {_player.BoxTop}"
        );
    }

    [Fact]
    public void BodiesOverlappingBecauseAFrameGrewEndTheStepApartAndOutOfTheTiles()
    {
        var orc = _provider.AddOrc();
        orc.BoxLeft = 100;
        orc.BoxTop = FloorTop - orc.Height;
        _player.BoxLeft = orc.BoxLeft - _player.Width;
        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: _player.Width + 10, height: _player.Height));
        Assert.True(_player.Overlaps(orc));

        _provider.GetRequiredService<MoveActors>().Execute();

        Assert.False(_player.Overlaps(orc));
        var findSolidTiles = _provider.GetRequiredService<FindSolidTiles>();
        foreach (var body in new ICollidable[] { _player, orc })
        {
            Assert.Empty(findSolidTiles.Execute(body.BoxLeft, body.BoxTop, body.Width, body.Height));
        }
    }

    [Fact]
    public void AnOrcsSwingHitsWhereTheShownFrameReaches()
    {
        // The damage box is higher than a player with no frame to show would reach.
        _player.Sprite.Wear(TestSpriteSheets.Boxed(width: 12, height: 32));
        var orc = _provider.AddOrc();
        orc.BoxLeft = _player.BoxRight;
        orc.BoxTop = FloorTop - orc.Height;
        var swing = TestSpriteSheets.Boxed(width: 20, height: 38) with
        {
            DamageHitbox = new PixelRect(X: 8, Y: 48 - 31, Width: 14, Height: 4),
        };
        orc.Sprite.Wear(swing, EnemyAnimations.Attack);
        var vitals = _provider.GetRequiredService<PlayerVitals>();
        var health = vitals.Health;

        _provider.GetRequiredService<HurtPlayerWithOrcAttack>().Execute(orc);

        Assert.True(vitals.Health < health);
    }

    [Fact]
    public void ThePlayersSwordHitsWhereTheOrcsShownFrameReaches()
    {
        // The damage box passes over an orc with no frame to show.
        var swing = TestSpriteSheets.Boxed(width: 12, height: 24) with
        {
            DamageHitbox = new PixelRect(X: 38, Y: 48 - 46, Width: 12, Height: 4),
        };
        _player.Sprite.Wear(swing, PlayerAnimations.Attack);
        var orc = _provider.AddOrc();
        orc.Sprite.Wear(TestSpriteSheets.Boxed(width: 20, height: 48), EnemyAnimations.Idle);
        orc.BoxLeft = _player.BoxRight;
        orc.BoxTop = FloorTop - orc.Height;

        _provider.GetRequiredService<HitOrcWithPlayerAttack>().Execute(orc);

        Assert.True(orc.Health < orc.MaxHealth);
    }
}
