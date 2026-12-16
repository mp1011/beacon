namespace Beacon.Core.Tests.Commands.Behavior;

public class BuildOrcBehaviorTests
{
    private const int Tile = TileMap.TileSize;

    private readonly Player _player = new();
    private const int MaxStamina = 100;
    private const int AttackCost = 40;
    private const int RecoveryPerSecond = 20;

    private readonly Orc _orc = new()
    {
        MaxStamina = MaxStamina,
        Stamina = MaxStamina,
        StaminaRecoveryPerSecond = RecoveryPerSecond,
        StaminaCosts = { [EnemyActions.Attack] = AttackCost },
    };
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly DarkLevelBands _bands = new();
    private readonly RunEnemyBehavior _drive;
    private readonly MoveBody _moveBody;

    public BuildOrcBehaviorTests()
    {
        _orc.Sprite.Animation = EnemyAnimations.Idle;
        _moveBody = new MoveBody(
            new ApplyGravity(),
            new MoveWithTileCollision(new FindSolidTiles(_map.TypeFinder()))
        );
        for (var x = -20; x < 40; x++)
        {
            _map.SetSolid(x, y: 0); // a floor with its top at y = 0
        }

        _drive = TestOrcBehaviors.Build(_orc, _player, map: _map, _bands);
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

        Assert.Equal(expected: x, actual: _orc.Position.X);
        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
    }

    [Theory]
    [InlineData(4, false)]
    [InlineData(-4, true)]
    public void WalksTowardAPlayerInRangeAndFacesThem(int tilesRight, bool facingLeft)
    {
        PlayerAt(tilesRight);
        var x = _orc.Position.X;

        Run(30);

        Assert.Equal(expected: EnemyAnimations.Walk, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: facingLeft, actual: _orc.FacingLeft);
        Assert.Equal(expected: facingLeft, actual: _orc.Position.X < x);
        Assert.NotEqual(expected: x, actual: _orc.Position.X);
    }

    [Fact]
    public void ReturnsToIdleAndStopsWhenThePlayerLeavesTheRange()
    {
        PlayerAt(4);
        Run(10);
        PlayerAt(12);
        var x = _orc.Position.X;

        Run(10);

        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: x, actual: _orc.Position.X);
    }

    [Fact]
    public void StopsAtTheAttackDistance()
    {
        PlayerAt(4);

        Run(600);

        Assert.Equal(expected: EnemyAnimations.Idle, actual: _orc.Sprite.Animation);
        Assert.InRange(actual: _player.BoxCentreX - _orc.BoxCentreX, low: 1, high: OrcTuning.AttackDistance);
    }

    [Fact]
    public void StopsAtAWall()
    {
        for (var y = -4; y < 0; y++)
        {
            _map.SetSolid(x: 2, y);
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
        var frame = TestSpriteSheets.OrcFrame;
        var swing = frame with { DamageHitbox = new PixelRect(X: 14, Y: 10, Width: 10, Height: 10) };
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
        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        RunAnimated(SwingSteps - 2);

        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: x, actual: _orc.Position.X);
    }

    [Fact]
    public void ASwingSpendsTheAttackCost()
    {
        GiveAttackSheet();

        RunAnimated(1);

        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: MaxStamina - AttackCost, actual: _orc.Stamina);
    }

    [Fact]
    public void NeverSwingsWhereItsStaminaLimitIsBelowTheAttackCost()
    {
        _bands.Bands = [new DarkLevelBand(UpToDistance: null, StaminaLimit: AttackCost - 1)];
        GiveAttackSheet();

        for (var i = 0; i < FixedStepAccumulator.StepsPerSecond * 5; i++)
        {
            RunAnimated(1);
            Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        }
    }

    [Fact]
    public void WaitsForStaminaToRecoverBeforeSwinging()
    {
        GiveAttackSheet();
        _orc.Stamina = 0;

        RunAnimated(1);
        Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);

        var stepsToRecover = AttackCost * FixedStepAccumulator.StepsPerSecond / RecoveryPerSecond;
        RunAnimated(stepsToRecover + 1);
        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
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
        Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);

        RunAnimated(OrcTuning.SwingCooldownSteps - 2);
        Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);

        RunAnimated(3);
        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void LeavingAndComingBackDoesNotCutTheCooldownShort()
    {
        GiveAttackSheet();
        RunAnimated(SwingSteps + 1);
        PlayerAt(4);
        RunAnimated(2);
        Assert.Equal(expected: EnemyAnimations.Walk, actual: _orc.Sprite.Animation);
        _player.BoxLeft = _orc.BoxLeft + Tile;

        RunAnimated(OrcTuning.SwingCooldownSteps - 4);
        Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);

        RunAnimated(3);
        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void TheWalkDoesNotRestartWhenTheCooldownRunsOut()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(5);
        RunAnimated(SwingSteps + OrcTuning.SwingCooldownSteps - 2);
        var shown = (_orc.Sprite.Frame, _orc.Sprite.StepsOnFrame);

        RunAnimated(1);

        Assert.Equal(expected: EnemyAnimations.Walk, actual: _orc.Sprite.Animation);
        Assert.NotEqual(expected: (0, 1), actual: shown);
        Assert.NotEqual(expected: (0, 1), actual: (_orc.Sprite.Frame, _orc.Sprite.StepsOnFrame));
    }

    [Fact]
    public void SwitchesAwayWhenThePlayerLeavesAfterTheSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps + OrcTuning.SwingCooldownSteps + 5);

        Assert.Equal(expected: EnemyAnimations.Walk, actual: _orc.Sprite.Animation);
    }

    [Fact]
    public void FinishesTheSwingWhenThePlayerLeavesMidSwing()
    {
        GiveAttackSheet();
        RunAnimated(2);
        PlayerAt(4);

        RunAnimated(SwingSteps / 2);

        Assert.Equal(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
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

        var box = new PlaceFrameHitbox(new PlaceSpriteFrame()).Execute(
            body: _orc,
            sprite.Frames[sprite.Frame],
            hitbox: sprite.Frames[sprite.Frame].DamageHitbox,
            mirrored: _orc.FacingLeft
        );

        Assert.Equal(expected: facingLeft, actual: _orc.FacingLeft);
        Assert.NotNull(box);
        Assert.Equal(expected: facingLeft, actual: box.Value.X + box.Value.Width <= _orc.BoxCentreX);
        Assert.Equal(expected: !facingLeft, actual: box.Value.X >= _orc.BoxCentreX);
    }

    private void GiveHurtSheet()
    {
        var frame = TestSpriteSheets.OrcFrame;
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

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _orc.Sprite.Animation);
        Assert.True(_orc.Position.X < x);
        Assert.Equal(expected: 0, actual: _orc.PendingKnockbackDirection);
    }

    [Fact]
    public void ChasesAgainOnceHurtAndTheKickbackAreOver()
    {
        GiveHurtSheet();
        PlayerAt(4);
        _orc.PendingKnockbackDirection = -1;

        RunAnimated(60);

        Assert.Equal(expected: EnemyAnimations.Walk, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: 0, actual: _orc.KnockbackStepsLeft);
    }

    [Fact]
    public void AHitDuringASwingInterruptsItWithoutACooldown()
    {
        GiveAttackSheet();
        RunAnimated(2);
        _orc.PendingKnockbackDirection = -1;

        RunAnimated(1);

        Assert.NotEqual(expected: EnemyAnimations.Attack, actual: _orc.Sprite.Animation);
        Assert.Equal(expected: 0, actual: _orc.AttackCooldownStepsLeft);
    }
}
