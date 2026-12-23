namespace Beacon.Core.Tests.Commands.Behavior;

public class BuildJawBatBehaviorTests
{
    [Fact]
    public void StartsHoveringAndWorksItsWings()
    {
        var jawBat = new JawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];
        jawBat.Sprite.Frame = JawBat.FlapFrame;
        jawBat.Sprite.Animation = EnemyAnimations.Flying;

        TestJawBatBehaviors.Build(jawBat).Execute();

        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: -JawBatTuning.FlapBoost, actual: jawBat.Velocity.Y);
    }

    [Fact]
    public void ChasesThePlayerWhileTheyAreInRangeAndGoesHomeWhenTheyLeave()
    {
        var player = new Player();
        var jawBat = new JawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];
        var behavior = TestJawBatBehaviors.Build(jawBat, player);
        var outOfRange = JawBatTuning.AggroRangeX + TileMap.TileSize;

        player.Position.X = outOfRange;
        behavior.Execute();
        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);

        player.Position.X = JawBatTuning.AggroRangeX / 2;
        behavior.Execute();
        Assert.IsType<FlyingChaseBehavior>(jawBat.CurrentState?.Behavior);

        behavior.Execute();
        Assert.Equal(
            expected: new PixelPoint(
                X: player.Position.X - JawBatTuning.OffsetBesidePlayer,
                Y: -JawBatTuning.HeightAbovePlayer
            ),
            actual: jawBat.TargetPosition
        );

        player.Position.X = outOfRange;
        behavior.Execute();
        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: jawBat.HomePosition.Y, actual: jawBat.TargetPosition.Y);
        Assert.InRange(
            actual: jawBat.TargetPosition.X - jawBat.HomePosition.X,
            low: -JawBatTuning.DriftRange,
            high: JawBatTuning.DriftRange
        );
    }

    [Fact]
    public void BitesFromTheChaseWhenCloseWithAClearLine()
    {
        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());

        behavior.Execute();

        Assert.IsType<JawBatBiteBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: -JawBatTuning.BiteHop, actual: jawBat.Velocity.Y);
    }

    [Fact]
    public void KeepsChasingWhenAWallIsInTheWay()
    {
        var map = TestTileMaps.Open();
        map.SetSolid(x: 0, y: -1); // the tile between the bat and the player
        var (jawBat, _, behavior) = ChasingCloseAbove(map);

        behavior.Execute();

        Assert.IsType<FlyingChaseBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void DoesNotFlapWhileItsJawsAreHeldOpen()
    {
        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        behavior.Execute();
        jawBat.Sprite.Frame = JawBat.BiteHoldFrame;
        jawBat.Velocity.Y = 0;

        for (var step = 0; step < FixedStepAccumulator.StepsPerSecond; step++)
        {
            behavior.Execute();
        }

        Assert.IsType<JawBatBiteBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: 0, actual: jawBat.Velocity.Y);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ABiteThatLandedClimbsAway(bool playerStillInRange)
    {
        var (jawBat, player, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        behavior.Execute();
        jawBat.AttackHitRegistered = true;
        if (!playerStillInRange)
        {
            player.Position.X = 2 * JawBatTuning.AggroRangeX;
        }

        behavior.Execute();

        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: EnemyAnimations.Flying, actual: jawBat.Sprite.Animation);
    }

    public enum Contact { Floor, Wall, Ceiling }

    [Theory]
    [InlineData(Contact.Floor)]
    [InlineData(Contact.Wall)]
    [InlineData(Contact.Ceiling)]
    public void TouchingATileWhileHoveringDoesNothing(Contact contact)
    {
        var jawBat = new JawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        Touch(jawBat, contact);

        behavior.Execute();

        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Theory]
    [InlineData(Contact.Floor)]
    [InlineData(Contact.Wall)]
    [InlineData(Contact.Ceiling)]
    public void TouchingATileWhileChasingDoesNothing(Contact contact)
    {
        var map = TestTileMaps.Open();
        map.SetSolid(x: 0, y: -1); // no line of sight, so it does not bite
        var (jawBat, _, behavior) = ChasingCloseAbove(map);
        Touch(jawBat, contact);

        behavior.Execute();

        Assert.IsType<FlyingChaseBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Theory]
    [InlineData(Contact.Floor)]
    [InlineData(Contact.Wall)]
    public void ADiveIntoTheFloorOrAWallBumpsIt(Contact contact)
    {
        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        behavior.Execute();
        jawBat.AttackHitRegistered = true; // hitting the tile wins over the bite that landed
        Touch(jawBat, contact);

        behavior.Execute();

        Assert.IsType<BumpBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void ADiveThatTouchesACeilingGoesOn()
    {
        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        behavior.Execute();
        Touch(jawBat, Contact.Ceiling);

        behavior.Execute();

        Assert.IsType<JawBatBiteBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void RecoversOnceTheBumpAnimationEndsAndIdlesAtTheRecoverHeight()
    {
        var (jawBat, player, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting(), HurtSheet()];
        behavior.Execute();
        player.Position.X = 2 * JawBatTuning.AggroRangeX;
        Touch(jawBat, Contact.Floor);
        behavior.Execute();
        jawBat.Collision.IsGrounded = false;

        behavior.Execute();
        Assert.IsType<BumpBehavior>(jawBat.CurrentState?.Behavior);

        jawBat.Sprite.Finished = true;
        behavior.Execute();
        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);

        jawBat.Position.Y = jawBat.TargetPosition.Y + 1;
        behavior.Execute();
        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);

        jawBat.Position.Y = jawBat.TargetPosition.Y;
        behavior.Execute();
        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void GivesUpClimbingUnderACeiling()
    {
        var (jawBat, player, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        behavior.Execute();
        jawBat.AttackHitRegistered = true;
        behavior.Execute();
        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);
        player.Position.X = 2 * JawBatTuning.AggroRangeX;
        jawBat.Position.Y = jawBat.TargetPosition.Y + TileMap.TileSize;
        jawBat.Collision.HitCeiling = true;

        behavior.Execute();

        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void AHitBouncesItAndItRecoversOnceHurtHasPlayed()
    {
        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying(), HurtSheet()];
        jawBat.PendingKnockbackDirection = 1;

        behavior.Execute();

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: jawBat.Sprite.Animation);
        Assert.Equal(expected: -JawBatTuning.BumpBounce, actual: jawBat.Velocity.Y);
        Assert.Equal(expected: 0, actual: jawBat.PendingKnockbackDirection);

        jawBat.Sprite.Finished = true;
        behavior.Execute();

        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void AHitDuringHurtRestartsIt()
    {
        var jawBat = new JawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying(), HurtSheet()];
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        jawBat.PendingKnockbackDirection = 1;
        behavior.Execute();
        jawBat.Sprite.Finished = true;
        jawBat.Velocity.Y = 0;
        jawBat.PendingKnockbackDirection = -1;

        behavior.Execute();

        Assert.Equal(
            expected: (EnemyAnimations.Hurt, false),
            actual: (jawBat.Sprite.Animation, jawBat.Sprite.Finished)
        );
        Assert.Equal(expected: -JawBatTuning.BumpBounce, actual: jawBat.Velocity.Y);
    }

    [Fact]
    public void RestsWhenItCannotAffordAFlap()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        var behavior = TestJawBatBehaviors.Build(jawBat);
        jawBat.Velocity.X = 50;

        behavior.Execute();

        Assert.IsType<RestBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: EnemyAnimations.Hurt, actual: jawBat.Sprite.Animation);
        Assert.Equal(expected: 0, actual: jawBat.Velocity.X);
    }

    [Fact]
    public void DoesNotRestWhileItCanAffordAFlap()
    {
        var jawBat = ExhaustedBat(stamina: 1);

        TestJawBatBehaviors.Build(jawBat).Execute();

        Assert.IsType<HoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void StopsFlappingWhileResting()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        jawBat.Sprite.Animation = EnemyAnimations.Flying; // even if the wings were somehow going
        jawBat.Sprite.Frame = JawBat.FlapFrame;
        jawBat.Velocity.Y = 0;

        behavior.Execute();

        Assert.Equal(expected: 0, actual: jawBat.Velocity.Y);
    }

    [Fact]
    public void RestsOnTheFloorWithoutBumping()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        Touch(jawBat, Contact.Floor);

        behavior.Execute();
        behavior.Execute();

        Assert.IsType<RestBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void GetsUpOnceItsStaminaIsBack()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        jawBat.MaxStamina = 3;
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        Assert.IsType<RestBehavior>(jawBat.CurrentState?.Behavior);
        jawBat.StaminaRecoveryPerSecond = FixedStepAccumulator.StepsPerSecond; // a point a step

        behavior.Execute();
        behavior.Execute();
        Assert.IsType<RestBehavior>(jawBat.CurrentState?.Behavior);

        behavior.Execute();
        Assert.IsType<RecoverBehavior>(jawBat.CurrentState?.Behavior);
    }

    [Fact]
    public void AHitWakesItFromItsRest()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        jawBat.Velocity.Y = 0;
        jawBat.PendingKnockbackDirection = 1;

        behavior.Execute();

        Assert.IsType<BumpBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: -JawBatTuning.BumpBounce, actual: jawBat.Velocity.Y);
    }

    [Fact]
    public void DiesWhileResting()
    {
        var jawBat = ExhaustedBat(stamina: 0);
        var behavior = TestJawBatBehaviors.Build(jawBat);
        behavior.Execute();
        jawBat.Health = 0;
        jawBat.PendingKnockbackDirection = 1;

        behavior.Execute();

        Assert.IsType<DeathBehavior>(jawBat.CurrentState?.Behavior);
    }

    private static JawBat ExhaustedBat(int stamina)
    {
        var jawBat = new JawBat { MaxStamina = 100, Stamina = stamina };
        jawBat.StaminaCosts[EnemyActions.Flap] = 1;
        jawBat.Sprite.Sheets = [TestSpriteSheets.Flying(), HurtSheet()];
        return jawBat;
    }

    public enum Stage { Hover, Chase, Bite, Bump, Recover }

    [Theory]
    [InlineData(Stage.Hover)]
    [InlineData(Stage.Chase)]
    [InlineData(Stage.Bite)]
    [InlineData(Stage.Bump)]
    [InlineData(Stage.Recover)]
    public void DiesFromAnyStateForGood(Stage stage)
    {
        var (jawBat, behavior) = At(stage);
        jawBat.Health = 0;
        jawBat.PendingKnockbackDirection = 1; // the killing blow

        behavior.Execute();
        Assert.IsType<DeathBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: EnemyAnimations.Dead, actual: jawBat.Sprite.Animation);

        jawBat.Collision.IsGrounded = true;
        jawBat.PendingKnockbackDirection = 1;
        behavior.Execute();
        Assert.IsType<DeathBehavior>(jawBat.CurrentState?.Behavior);
        Assert.Equal(expected: 0, actual: jawBat.Velocity.X);
    }

    /// <summary>A JawBat whose machine has been played into the stage.</summary>
    private static (JawBat JawBat, RunEnemyBehavior Behavior) At(Stage stage)
    {
        if (stage == Stage.Hover)
        {
            var hovering = new JawBat();
            hovering.Sprite.Sheets = [TestSpriteSheets.Flying()];
            var hover = TestJawBatBehaviors.Build(hovering);
            hover.Execute();
            return (hovering, hover);
        }

        var (jawBat, _, behavior) = ChasingCloseAbove(TestTileMaps.Open());
        if (stage == Stage.Chase)
        {
            return (jawBat, behavior);
        }

        behavior.Execute(); // the bite
        if (stage == Stage.Bite)
        {
            return (jawBat, behavior);
        }

        jawBat.Collision.IsGrounded = stage == Stage.Bump;
        jawBat.AttackHitRegistered = stage == Stage.Recover;
        behavior.Execute();
        jawBat.Collision.IsGrounded = false;
        return (jawBat, behavior);
    }

    private static SpriteSheet HurtSheet() => TestSpriteSheets.Of(EnemyAnimations.Hurt, TestSpriteSheets.OrcFrame);

    private static void Touch(JawBat jawBat, Contact contact)
    {
        jawBat.Collision.IsGrounded = contact == Contact.Floor;
        jawBat.Collision.HitWall = contact == Contact.Wall;
        jawBat.Collision.HitCeiling = contact == Contact.Ceiling;
    }

    /// <summary>A JawBat two tiles straight above the player's feet, one step from leaving Hover for the chase.</summary>
    private static (JawBat JawBat, Player Player, RunEnemyBehavior Behavior) ChasingCloseAbove(TileMap map)
    {
        var player = new Player();
        player.Position.X = TileMap.TileSize / 2;
        player.Position.Y = TileMap.TileSize;
        var jawBat = new JawBat();
        jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting()];
        jawBat.Position.X = player.Position.X;
        jawBat.Position.Y = player.Position.Y - 2 * TileMap.TileSize - TileMap.TileSize / 2;
        var behavior = TestJawBatBehaviors.Build(jawBat, player, map);
        behavior.Execute(); // Hover, then the chase: the player is in range
        Assert.IsType<FlyingChaseBehavior>(jawBat.CurrentState?.Behavior);
        return (jawBat, player, behavior);
    }
}
