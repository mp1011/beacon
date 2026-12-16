namespace Beacon.Core.Tests.Commands.Behavior;

public class CreateEnemyTemplateTests
{
    private const string Stamina = """{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": 1, "flap": 2 } }""";

    private const string OrcStats =
        $$"""
        { "hitpoints": 30, "damageStrength": 3, "moveSpeed": 100, "aggroRangeX": 90, "aggroRangeY": 30,
          "attackDistance": 20, "swingCooldownSteps": 9, "painChance": 0.5, "stamina": {{Stamina}} }
        """;

    private const string JawBatStats =
        $$"""
        { "hitpoints": 8, "biteDamage": 2,
          "flapBoost": 300, "minFlapDuration": 1, "hoverFlapDuration": 3, "maxFlapDuration": 5, "pixelsPerFlapStep": 2,
          "driftSpeed": 10, "driftRange": 11, "chasingSpeed": 12, "heightAbovePlayer": 13, "offsetBesidePlayer": 14,
          "aggroRangeX": 15, "aggroRangeY": 16, "biteRange": 17, "biteHop": 18, "bitingSpeed": 19, "bumpBounce": 20,
          "recoverHeight": 21, "stamina": {{Stamina}} }
        """;

    private readonly CreateEnemyTemplate _create =
        new ServiceCollection().AddBeaconCore().BuildServiceProvider().GetRequiredService<CreateEnemyTemplate>();

    private readonly EnemyRoster _roster = new();

    private void SpawnTwo(IEnemyTemplate template)
    {
        template.Spawn(_roster, tile: new TileCoordinate(X: 1, Y: 1), placeOnTile: new PlaceOnTile());
        template.Spawn(_roster, tile: new TileCoordinate(X: 3, Y: 1), placeOnTile: new PlaceOnTile());
    }

    [Fact]
    public void OrcsOfATypeStartInTheOrcMachine()
    {
        var sheet = TestSpriteSheets.Of(EnemyAnimations.Idle, TestSpriteSheets.OrcFrame);

        SpawnTwo(_create.Execute(kind: EnemyKinds.Orc, statsJson: OrcStats, sheet));

        var (first, second) = (_roster.Orcs[0], _roster.Orcs[1]);
        Assert.IsType<IdleBehavior>(first.InitialState?.Behavior);
        Assert.Same(expected: first.InitialState, actual: second.InitialState);
    }

    [Fact]
    public void JawBatsOfATypeStartInTheJawBatMachine()
    {
        var sheet = TestSpriteSheets.Flying();

        SpawnTwo(_create.Execute(kind: EnemyKinds.JawBat, statsJson: JawBatStats, sheet));

        var (first, second) = (_roster.JawBats[0], _roster.JawBats[1]);
        Assert.IsType<HoverBehavior>(first.InitialState?.Behavior);
        Assert.Same(expected: first.InitialState, actual: second.InitialState);
    }
}
