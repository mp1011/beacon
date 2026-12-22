namespace Beacon.Core.Tests.Commands.Level;

public class SpawnActorsTests
{
    private readonly EnemyRoster _roster = new();
    private readonly EnemiesSetAside _setAside = new();
    private readonly OrcTemplate _template = new();
    private readonly JawBatTemplate _jawBatTemplate = new();

    private void Spawn(TileMap map, Player? player = null) =>
        new SpawnActors(
            tileMap: map,
            player: player ?? new Player(),
            _roster,
            _setAside,
            templates: TestEnemyTypes.Templates(orc: _template, jawBat: _jawBatTemplate),
            new PlaceOnTile()
        ).Execute();

    [Fact]
    public void PlacesEachActorOnItsOwnSpawnTile()
    {
        var map = new TileMap
        {
            Spawn = new TileCoordinate(X: 3, Y: 5),
            EnemySpawns = [TestEnemyTypes.OrcAt(x: 7, y: 2)],
        };
        var player = new Player();

        Spawn(map, player);

        var orc = Assert.Single(_roster.Orcs);
        Assert.Equal(expected: (3 * 16 + 2, 6 * 16 - 24), actual: (player.BoxLeft, player.BoxTop));
        Assert.Equal(expected: (7 * 16 - 2, 3 * 16 - 38), actual: (orc.BoxLeft, orc.BoxTop));
        Assert.Equal(expected: (7 * 16 + 8, 3 * 16), actual: (orc.Position.X, orc.Position.Y));
    }

    [Fact]
    public void SpawnsOneDistinctOrcPerSpawnTileFromTheTemplate()
    {
        _template.Prototype.MaxHealth = 31;
        _template.Prototype.MaxStamina = 55;
        _template.Prototype.StaminaCosts["attack"] = 9;
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.OrcAt(x: 7, y: 2),
                TestEnemyTypes.OrcAt(x: 12, y: 4),
            ],
        };

        Spawn(map);

        Assert.Equal(expected: 2, actual: _roster.Orcs.Count);
        var (first, second) = (_roster.Orcs[0], _roster.Orcs[1]);
        Assert.NotSame(expected: first, actual: second);
        Assert.Equal(expected: (7 * 16 + 8, 12 * 16 + 8), actual: (first.Position.X, second.Position.X));
        Assert.All(
            collection: _roster.Orcs,
            action: orc => Assert.Equal(
                expected: (31, 31, 55, 55, 9),
                actual: (orc.Health, orc.MaxHealth, orc.Stamina, orc.MaxStamina, orc.StaminaCosts["attack"])
            )
        );
    }

    [Fact]
    public void ALevelWithNoOrcMarkerSpawnsNoOrc()
    {
        _roster.Orcs.Add(new Orc());

        Spawn(new TileMap());

        Assert.Empty(_roster.Orcs);
    }

    [Fact]
    public void SpawningAgainRebuildsTheRosterWithFreshOrcs()
    {
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.OrcAt(x: 7, y: 2),
                TestEnemyTypes.OrcAt(x: 12, y: 4),
            ],
        };
        Spawn(map);
        _roster.Orcs[0].Health = 1;
        _roster.Orcs[1].Stamina = 0;

        Spawn(map);

        Assert.Equal(expected: 2, actual: _roster.Orcs.Count);
        Assert.All(
            collection: _roster.Orcs,
            action: orc => Assert.Equal(expected: (orc.MaxHealth, orc.MaxStamina), actual: (orc.Health, orc.Stamina))
        );
    }

    [Fact]
    public void ForgetsTheEnemiesSetAside()
    {
        _setAside.Orcs.Add(new Orc());
        _setAside.JawBats.Add(new JawBat());
        _setAside.Scittertooths.Add(new Scittertooth());

        Spawn(new TileMap());

        Assert.Empty(_setAside.Orcs);
        Assert.Empty(_setAside.JawBats);
        Assert.Empty(_setAside.Scittertooths);
    }

    [Fact]
    public void PlacesEachJawBatOnItsOwnSpawnTile()
    {
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.JawBatAt(x: 4, y: 6),
                TestEnemyTypes.JawBatAt(x: 9, y: 3),
            ],
        };

        Spawn(map);

        var (first, second) = (_roster.JawBats[0], _roster.JawBats[1]);
        Assert.NotSame(expected: first, actual: second);
        Assert.Equal(expected: (4 * 16 + 2, 7 * 16 - 12), actual: (first.BoxLeft, first.BoxTop));
        Assert.Equal(expected: (9 * 16 + 2, 4 * 16 - 12), actual: (second.BoxLeft, second.BoxTop));
        Assert.Equal(expected: (0, 0), actual: (first.Velocity.X, first.Velocity.Y));
    }

    [Fact]
    public void MakesEachJawBatsSpawnPlaceItsOwnHome()
    {
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.JawBatAt(x: 4, y: 6),
                TestEnemyTypes.JawBatAt(x: 9, y: 3),
            ],
        };

        Spawn(map);

        Assert.All(
            collection: _roster.JawBats,
            action: jawBat =>
            {
                var here = new PixelPoint(X: jawBat.Position.X, Y: jawBat.Position.Y);
                Assert.Equal(expected: (here, here), actual: (jawBat.HomePosition, jawBat.TargetPosition));
            }
        );
        Assert.NotEqual(expected: _roster.JawBats[0].HomePosition, actual: _roster.JawBats[1].HomePosition);
    }

    [Fact]
    public void SpawnsEachJawBatFromTheTemplateAtFullHealthAndStamina()
    {
        _jawBatTemplate.Prototype.MaxHealth = 27;
        _jawBatTemplate.Prototype.MaxStamina = 40;
        _jawBatTemplate.Prototype.StaminaCosts["flap"] = 2;
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.JawBatAt(x: 4, y: 6),
                TestEnemyTypes.JawBatAt(x: 9, y: 3),
            ],
        };

        Spawn(map);

        Assert.Equal(expected: 2, actual: _roster.JawBats.Count);
        Assert.All(
            collection: _roster.JawBats,
            action: jawBat => Assert.Equal(
                expected: (27, 27, 40, 40, 2, 0),
                actual: (jawBat.Health, jawBat.MaxHealth, jawBat.Stamina, jawBat.MaxStamina, jawBat.StaminaCosts["flap"], jawBat.StaminaRecoveryProgress)
            )
        );
    }

    [Fact]
    public void ALevelWithNoJawBatMarkerSpawnsNoJawBat()
    {
        _roster.JawBats.Add(new JawBat());

        Spawn(new TileMap());

        Assert.Empty(_roster.JawBats);
    }

    [Fact]
    public void ForgetsTheJumpAllowancesCarriedFromBefore()
    {
        var player = new Player { CoyoteStepsLeft = 3, JumpBufferStepsLeft = 3 };

        Spawn(new TileMap(), player);

        Assert.Equal(expected: (0, 0), actual: (player.CoyoteStepsLeft, player.JumpBufferStepsLeft));
    }

    [Fact]
    public void LeavesTheDummyNpcAtItsDefault()
    {
        var dummy = new DummyTestNPC();
        var map = new TileMap { EnemySpawns = [TestEnemyTypes.OrcAt(x: 7, y: 2)] };

        Spawn(map);

        Assert.Equal(expected: (0, 0), actual: (dummy.Position.X, dummy.Position.Y));
    }

    [Fact]
    public void TwoTypesOfOneKindSpawnWithTheirOwnStats()
    {
        var brute = new OrcTemplate();
        brute.Prototype.MaxHealth = 90;
        _template.Prototype.MaxHealth = 30;
        var templates = TestEnemyTypes.Templates(orc: _template);
        templates.ByType["brute"] = brute;
        var map = new TileMap
        {
            EnemySpawns =
            [
                TestEnemyTypes.OrcAt(x: 7, y: 2),
                TestEnemyTypes.BruteAt(x: 12, y: 4),
            ],
        };

        new SpawnActors(tileMap: map, new Player(), _roster, _setAside, templates, new PlaceOnTile()).Execute();

        Assert.Equal(expected: [30, 90], actual: _roster.Orcs.Select(orc => orc.Health));
        Assert.Equal(expected: [7 * 16 + 8, 12 * 16 + 8], actual: _roster.Orcs.Select(orc => orc.Position.X));
    }

    [Fact]
    public void AnUnloadedTypeFailsNamingIt()
    {
        var map = new TileMap { EnemySpawns = [TestEnemyTypes.GhostAt(x: 1, y: 1)] };

        var error = Assert.Throws<InvalidOperationException>(() => Spawn(map));

        Assert.Contains(expectedSubstring: "'ghost'", actualString: error.Message);
    }
}
