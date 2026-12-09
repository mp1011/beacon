namespace Beacon.Core.Tests.Commands.Movement;

public class DriveOrcTests
{
    private const int Tile = TileMap.TileSize;

    private readonly Player _player = new();
    private readonly Orc _orc = new();
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly DriveOrc _drive;
    private readonly MoveBody _moveBody;

    public DriveOrcTests()
    {
        _orc.Sprite.Animation = OrcAnimations.Idle;
        _moveBody = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new FindTileType(_map))));
        for (var x = -20; x < 40; x++)
        {
            _map.SetSolid(x, 0); // a floor with its top at y = 0
        }

        _drive = new DriveOrc(_orc, _player, new ApplyOrcKnockback(_orc));
        _orc.BoxLeft = 0;
        _orc.BoxTop = -_orc.Height;
        _player.BoxLeft = 0;
        _player.BoxTop = -_player.Height;
    }

    private void Run(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _drive.Execute();
            _moveBody.Execute(_orc);
        }
    }

    private void PlayerAt(int tilesRight) => _player.BoxLeft = _orc.BoxLeft + tilesRight * Tile;

    [Fact]
    public void StaysIdleWhenThePlayerIsOutOfRange()
    {
        PlayerAt(10);
        var x = _orc.Position.X;

        Run(60);

        Assert.Equal(x, _orc.Position.X);
        Assert.Equal(OrcAnimations.Idle, _orc.Sprite.Animation);
    }

    [Theory]
    [InlineData(4, false)]
    [InlineData(-4, true)]
    public void WalksTowardAPlayerInRangeAndFacesThem(int tilesRight, bool facingLeft)
    {
        PlayerAt(tilesRight);
        var x = _orc.Position.X;

        Run(30);

        Assert.Equal(OrcAnimations.Walk, _orc.Sprite.Animation);
        Assert.Equal(facingLeft, _orc.FacingLeft);
        Assert.Equal(facingLeft, _orc.Position.X < x);
        Assert.NotEqual(x, _orc.Position.X);
    }

    [Fact]
    public void ReturnsToIdleAndStopsWhenThePlayerLeavesTheRange()
    {
        PlayerAt(4);
        Run(10);
        PlayerAt(12);
        var x = _orc.Position.X;

        Run(10);

        Assert.Equal(OrcAnimations.Idle, _orc.Sprite.Animation);
        Assert.Equal(x, _orc.Position.X);
    }

    [Fact]
    public void StopsAtTheAttackDistance()
    {
        PlayerAt(4);

        Run(600);

        Assert.Equal(OrcAnimations.Idle, _orc.Sprite.Animation);
        Assert.InRange(_player.BoxCentreX - _orc.BoxCentreX, 1, DriveOrc.AttackDistance);
    }

    [Fact]
    public void StopsAtAWall()
    {
        for (var y = -4; y < 0; y++)
        {
            _map.SetSolid(2, y);
        }

        PlayerAt(5);

        Run(300);

        Assert.True(_orc.BoxRight <= 2 * Tile);
        Assert.True(_orc.BoxRight > 2 * Tile - 4);
    }

    private const int AttackFrames = 4;
    private static int SwingSteps => AttackFrames * SpriteSheet.DefaultFrameDuration;

    private void GiveAttackSheet(int playerTilesRight = 1)
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 20, 38), new PixelRect(0, 0, 20, 38), new PixelPoint(10, 38));
        var swing = frame with { SecondaryHitbox = new PixelRect(14, 10, 10, 10) };
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [OrcAnimations.Idle] = [[frame]],
                [OrcAnimations.Walk] = [[frame, frame]],
                [OrcAnimations.Attack] = [[frame, frame, swing, frame]],
            }),
        ];
        _orc.Sprite.Animation = OrcAnimations.Idle;
        PlayerAt(playerTilesRight);
    }

    private void RunAnimated(int steps)
    {
        var advance = new AdvanceActorAnimation(_orc.Sprite);
        for (var i = 0; i < steps; i++)
        {
            _drive.Execute();
            _moveBody.Execute(_orc);
            advance.Execute();
        }
    }

    [Fact]
    public void AttacksWithoutMovingWhenThePlayerIsInRange()
    {
        GiveAttackSheet();
        var x = _orc.Position.X;

        RunAnimated(1);
        Assert.Equal(OrcAnimations.Attack, _orc.Sprite.Animation);
        RunAnimated(SwingSteps - 2);

        Assert.Equal(OrcAnimations.Attack, _orc.Sprite.Animation);
        Assert.Equal(x, _orc.Position.X);
    }

    [Fact]
    public void FacesThePlayerAtTheStartOfTheSwing()
    {
        GiveAttackSheet();
        _orc.FacingLeft = true;

        RunAnimated(1);

        Assert.False(_orc.FacingLeft);
    }

    [Fact]
    public void ReAttacksOnlyAfterTheCooldown()
    {
        GiveAttackSheet();

        RunAnimated(SwingSteps + 1);
        Assert.NotEqual(OrcAnimations.Attack, _orc.Sprite.Animation);

        RunAnimated(DriveOrc.AttackCooldownSteps - 2);
        Assert.NotEqual(OrcAnimations.Attack, _orc.Sprite.Animation);

        RunAnimated(3);
        Assert.Equal(OrcAnimations.Attack, _orc.Sprite.Animation);
    }

    [Fact]
    public void SwitchesAwayWhenThePlayerLeavesAfterTheSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps + DriveOrc.AttackCooldownSteps + 5);

        Assert.Equal(OrcAnimations.Walk, _orc.Sprite.Animation);
    }

    [Fact]
    public void FinishesTheSwingWhenThePlayerLeavesMidSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps / 2);

        Assert.Equal(OrcAnimations.Attack, _orc.Sprite.Animation);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(-1, true)]
    public void TheSwingHitboxIsOnTheFacingSide(int tilesRight, bool facingLeft)
    {
        GiveAttackSheet(tilesRight);
        RunAnimated(1);
        var sprite = _orc.Sprite;
        sprite.Frame = 2;

        var box = new PlaceSecondaryHitbox(new PlaceSpriteFrame()).Execute(_orc, sprite.Frames[sprite.Frame], _orc.FacingLeft);

        Assert.Equal(facingLeft, _orc.FacingLeft);
        Assert.NotNull(box);
        Assert.Equal(facingLeft, box.Value.X + box.Value.Width <= _orc.BoxCentreX);
        Assert.Equal(!facingLeft, box.Value.X >= _orc.BoxCentreX);
    }

    [Fact]
    public void IsNotDrivenWhileHurt()
    {
        PlayerAt(4);
        _orc.Sprite.Animation = OrcAnimations.Hurt;
        _orc.Sprite.Finished = false;

        Run(10);

        Assert.Equal(OrcAnimations.Hurt, _orc.Sprite.Animation);
        Assert.Equal(0, _orc.Velocity.X);
    }
}
