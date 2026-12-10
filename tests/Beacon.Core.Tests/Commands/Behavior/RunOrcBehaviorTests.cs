namespace Beacon.Core.Tests.Commands.Behavior;

public class RunOrcBehaviorTests
{
    private const int Tile = TileMap.TileSize;

    private readonly Player _player = new();
    private readonly Orc _orc = new();
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly RunOrcBehavior _drive;
    private readonly MoveBody _moveBody;

    public RunOrcBehaviorTests()
    {
        _orc.Sprite.Animation = EnemyAnimations.Idle;
        _moveBody = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new FindTileType(_map))));
        for (var x = -20; x < 40; x++)
        {
            _map.SetSolid(x, 0); // a floor with its top at y = 0
        }

        var sense = new SensePlayer(_player);
        var build = new BuildOrcBehavior(
            new IdleBehavior(sense), new ChaseBehavior(sense), new MeleeAttackBehavior(sense), new KnockbackBehavior(), sense);
        _drive = new RunOrcBehavior(_orc, build, new RunBehavior());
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
        Assert.Equal(EnemyAnimations.Idle, _orc.Sprite.Animation);
    }

    [Theory]
    [InlineData(4, false)]
    [InlineData(-4, true)]
    public void WalksTowardAPlayerInRangeAndFacesThem(int tilesRight, bool facingLeft)
    {
        PlayerAt(tilesRight);
        var x = _orc.Position.X;

        Run(30);

        Assert.Equal(EnemyAnimations.Walk, _orc.Sprite.Animation);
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

        Assert.Equal(EnemyAnimations.Idle, _orc.Sprite.Animation);
        Assert.Equal(x, _orc.Position.X);
    }

    [Fact]
    public void StopsAtTheAttackDistance()
    {
        PlayerAt(4);

        Run(600);

        Assert.Equal(EnemyAnimations.Idle, _orc.Sprite.Animation);
        Assert.InRange(_player.BoxCentreX - _orc.BoxCentreX, 1, Orc.AttackDistance);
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
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame, frame]],
                [EnemyAnimations.Attack] = [[frame, frame, swing, frame]],
            }),
        ];
        _orc.Sprite.Animation = EnemyAnimations.Idle;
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
        Assert.Equal(EnemyAnimations.Attack, _orc.Sprite.Animation);
        RunAnimated(SwingSteps - 2);

        Assert.Equal(EnemyAnimations.Attack, _orc.Sprite.Animation);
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
        Assert.NotEqual(EnemyAnimations.Attack, _orc.Sprite.Animation);

        RunAnimated(Orc.SwingCooldownSteps - 2);
        Assert.NotEqual(EnemyAnimations.Attack, _orc.Sprite.Animation);

        RunAnimated(3);
        Assert.Equal(EnemyAnimations.Attack, _orc.Sprite.Animation);
    }

    [Fact]
    public void LeavingAndComingBackDoesNotCutTheCooldownShort()
    {
        GiveAttackSheet();
        RunAnimated(SwingSteps + 1);
        PlayerAt(4);
        RunAnimated(2);
        Assert.Equal(EnemyAnimations.Walk, _orc.Sprite.Animation);
        _player.BoxLeft = _orc.BoxLeft + Tile;

        RunAnimated(Orc.SwingCooldownSteps - 4);
        Assert.NotEqual(EnemyAnimations.Attack, _orc.Sprite.Animation);

        RunAnimated(3);
        Assert.Equal(EnemyAnimations.Attack, _orc.Sprite.Animation);
    }

    [Fact]
    public void TheWalkDoesNotRestartWhenTheCooldownRunsOut()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(5);
        RunAnimated(SwingSteps + Orc.SwingCooldownSteps - 2);
        var shown = (_orc.Sprite.Frame, _orc.Sprite.StepsOnFrame);

        RunAnimated(1);

        Assert.Equal(EnemyAnimations.Walk, _orc.Sprite.Animation);
        Assert.NotEqual((0, 1), shown);
        Assert.NotEqual((0, 1), (_orc.Sprite.Frame, _orc.Sprite.StepsOnFrame));
    }

    [Fact]
    public void SwitchesAwayWhenThePlayerLeavesAfterTheSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps + Orc.SwingCooldownSteps + 5);

        Assert.Equal(EnemyAnimations.Walk, _orc.Sprite.Animation);
    }

    [Fact]
    public void FinishesTheSwingWhenThePlayerLeavesMidSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps / 2);

        Assert.Equal(EnemyAnimations.Attack, _orc.Sprite.Animation);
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

    private void GiveHurtSheet()
    {
        var frame = new SpriteFrame(new PixelRect(0, 0, 20, 38), new PixelRect(0, 0, 20, 38), new PixelPoint(10, 38));
        _orc.Sprite.Sheets =
        [
            new SpriteSheet(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
            {
                [EnemyAnimations.Idle] = [[frame]],
                [EnemyAnimations.Walk] = [[frame]],
                [EnemyAnimations.Hurt] = [[frame, frame, frame]],
            }),
        ];
    }

    [Fact]
    public void AHitStartsHurtAndAKickbackInsteadOfTheChase()
    {
        GiveHurtSheet();
        PlayerAt(4);
        RunAnimated(5);
        var x = _orc.Position.X;
        _orc.PendingKnockbackDirection = -1;

        RunAnimated(3);

        Assert.Equal(EnemyAnimations.Hurt, _orc.Sprite.Animation);
        Assert.True(_orc.Position.X < x);
        Assert.Equal(0, _orc.PendingKnockbackDirection);
    }

    [Fact]
    public void ChasesAgainOnceHurtAndTheKickbackAreOver()
    {
        GiveHurtSheet();
        PlayerAt(4);
        _orc.PendingKnockbackDirection = -1;

        RunAnimated(60);

        Assert.Equal(EnemyAnimations.Walk, _orc.Sprite.Animation);
        Assert.Equal(0, _orc.KnockbackStepsLeft);
    }

    [Fact]
    public void AHitDuringASwingInterruptsItWithoutACooldown()
    {
        GiveAttackSheet();
        RunAnimated(2);
        _orc.PendingKnockbackDirection = -1;

        RunAnimated(1);

        Assert.NotEqual(EnemyAnimations.Attack, _orc.Sprite.Animation);
        Assert.Equal(0, _orc.AttackCooldownStepsLeft);
    }
}
