namespace Beacon.Core.Tests.Integration;

/// <summary>Bodies moving over, under and through slanted tiles.</summary>
public class SlantMovementTests : SlantFixture
{
    public static TheoryData<int[]> Terrain => new()
    {
        new[] { 0, 0, 4, 8, 12, 12, 8, 4, 0, 0 },   // up, over a flat top and down, 45 degrees
        new[] { 0, 0, 4, 0, 4, 8, 4, 0, 0 },        // sharp peaks and valleys
        new[] { 0, 0, 2, 4, 6, 8, 6, 4, 2, 0, 0 },  // gentle
        new[] { 0, 1, 4, 5, 8, 7, 4, 3, 0 },        // changing steepness inside a run
    };

    [Theory]
    [MemberData(nameof(Terrain))]
    public void WalkingFollowsTheGroundWithoutSlowingOrLeavingIt(int[] heights)
    {
        // Widths and origins of a slim body, a wide one, and a lopsided one facing either way.
        foreach (var (width, offsetX) in new[] { (12, -6), (20, -10), (25, -8), (25, -17) })
        {
            foreach (var type in new[] { TileType.SlantFloor, TileType.SlantFloorPlatform })
            {
                foreach (var direction in new[] { 1, -1 })
                {
                    var ground = Lay(type, heights);
                    var body = Body(width, offsetX, x: direction > 0 ? -2 * Tile : 12 * Tile, bottom: GroundRow * Tile);
                    var track = new List<string>();
                    var expected = new List<string>();
                    void Check()
                    {
                        var at = $"{type} width {width} offset {offsetX} direction {direction} x {body.Position.X}";
                        var (onGround, y, speed) = (body.Collision.IsGrounded, body.Position.Y, body.Velocity.X);
                        track.Add($"{at}: y {y}, speed {speed}, grounded {onGround}");
                        expected.Add($"{at}: y {ground(body.Position.X)}, speed {direction * Speed}, grounded True");
                    }

                    Walk(body, velocityX: direction * Speed, steps: 140, Check);
                    Assert.Equal(expected, actual: track);
                    Clear();
                }
            }
        }
    }

    private void Clear()
    {
        foreach (var region in Map.Regions)
        {
            Array.Clear(region.Tiles);
        }
    }

    [Fact]
    public void ABodyStandingOnASlantDoesNotSlide()
    {
        var ground = Lay(TileType.SlantFloor, 0, 4, 8);
        var body = Body(width: 20, offsetX: -10, x: 21, bottom: ground(21));

        for (var step = 0; step < 60; step++)
        {
            Step(body);

            Assert.Equal(expected: (21, ground(21)), actual: (body.Position.X, body.Position.Y));
            Assert.True(body.Collision.IsGrounded);
        }
    }

    [Theory]
    [InlineData(TileType.SlantFloor, 0)]
    [InlineData(TileType.SlantFloor, Speed)]
    [InlineData(TileType.SlantFloor, -Speed)]
    [InlineData(TileType.SlantFloorPlatform, 0)]
    [InlineData(TileType.SlantFloorPlatform, Speed)]
    [InlineData(TileType.SlantFloorPlatform, -Speed)]
    public void AFallingBodyLandsWithItsOriginOnTheLine(TileType type, int velocityX)
    {
        var ground = Lay(type, 0, 0, 4, 8, 12, 8, 4, 0, 0);
        for (var x = 0; x < 8 * Tile; x++)
        {
            var body = Body(width: 20, offsetX: -10, x, bottom: 2 * Tile);
            for (var step = 0; step < 200 && !body.Collision.IsGrounded; step++)
            {
                body.Velocity.X = velocityX;
                Step(body);
            }

            Assert.True(body.Collision.IsGrounded);
            Assert.Equal(expected: ground(body.Position.X), actual: body.Position.Y);
        }
    }

    [Fact]
    public void AStepUpBesideASlantIsStillAWall()
    {
        // The line ends halfway up the solid tile next to it.
        Lay(TileType.SlantFloor, 0, 2);
        Map.SetSolid(x: 1, y: GroundRow - 1);
        for (var x = 2; x < 20; x++)
        {
            Map.SetSolid(x, y: GroundRow - 1);
        }

        var body = Body(width: 12, offsetX: -6, x: -Tile, bottom: GroundRow * Tile);
        Walk(body, velocityX: Speed, steps: 60, check: () => { });

        Assert.Equal(expected: (Tile, true), actual: (body.BoxRight, body.Collision.HitWall));
    }

    [Theory]
    [InlineData(TileType.SlantFloor, true)]
    [InlineData(TileType.SlantFloorPlatform, false)]
    public void OnlyAPlatformLetsABodyJumpUpThroughIt(TileType type, bool stops)
    {
        Map.SetSlant(x: 0, y: 0, type, left: 0, right: 1);
        Map.SetSolid(x: 1, y: 0);
        var body = Body(width: 6, offsetX: -3, x: 5, bottom: Tile + 34);
        body.Velocity.Y = -1500;

        var highest = body.BoxTop;
        for (var step = 0; step < 200 && !body.Collision.IsGrounded; step++)
        {
            Step(body);
            highest = Math.Min(highest, body.BoxTop);
        }

        Assert.Equal(expected: stops, actual: highest == Tile);
        if (!stops)
        {
            Assert.Equal(expected: new Slant(LeftY: 0, RightY: 1).FloorAt(5), actual: body.Position.Y);
            Assert.True(body.Collision.OnPlatform);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    public void DownAndJumpDropsThroughASlantedPlatformAndStaysThrough(int direction)
    {
        for (var x = 0; x < 12; x++)
        {
            Map.SetSlant(x, y: x, TileType.SlantFloorPlatform, left: 1, right: 0);
        }

        var player = new Player { Velocity = { Y = 1 } };
        player.Position.X = 3 * Tile + 4;
        ((IBounded)player).BoxTop = 3 * Tile + 4 - player.Height;
        Step(player);
        Assert.True(player.Collision.OnPlatform);
        var input = new InputState { DownHeld = true, JumpPressed = true };
        TestPlayerInput.Apply(player, input);
        input.DownHeld = false;
        input.RightHeld = direction > 0;
        input.LeftHeld = direction < 0;

        for (var step = 0; step < 20; step++)
        {
            Step(player);
            Assert.False(player.Collision.IsGrounded);
            TestPlayerInput.Apply(player, input);
        }
    }

    [Fact]
    public void ASlantedPlatformEndingOnSolidGroundIsNotDroppedInto()
    {
        Lay(TileType.SlantFloorPlatform, 0, 4);
        var player = new Player();
        player.Position.X = 1;
        ((IBounded)player).BoxTop = GroundRow * Tile - 1 - player.Height;
        Step(player);
        TestPlayerInput.Apply(player, new InputState { DownHeld = true, JumpPressed = true });

        Assert.InRange(actual: player.BoxBottom, low: 0, high: GroundRow * Tile);
    }

    // A ceiling coming down to the right, over a flat floor.
    private void LayCeiling()
    {
        Lay(TileType.SlantFloor, 0);
        for (var x = -20; x < 20; x++)
        {
            Map.SetSolid(x, y: 4);
        }

        for (var x = 0; x < 5; x++)
        {
            Map.SetSlant(x, y: 5 + x, TileType.SlantCeiling, left: 1, right: 0);
            for (var y = 5; y < 5 + x; y++)
            {
                Map.SetSolid(x, y);
            }
        }

        for (var y = 5; y < GroundRow; y++)
        {
            Map.SetSolid(x: 5, y);
        }
    }

    private static int CeilingAt(int x) => 5 * Tile + (int)Math.Ceiling(x + 0.5);

    [Theory]
    [InlineData(12, -6)]
    [InlineData(20, -10)]
    [InlineData(25, -8)]
    public void WalkingUnderALoweringCeilingStopsWhereTheHeadMeetsIt(int width, int offsetX)
    {
        LayCeiling();
        var body = Body(width, offsetX, x: -2 * Tile, bottom: GroundRow * Tile);

        void Check() => Assert.True(body.Collision.IsGrounded);
        Walk(body, velocityX: Speed, steps: 120, Check);

        Assert.True(body.Collision.HitWall);
        Assert.Equal(expected: body.BoxTop, actual: CeilingAt(body.Position.X));
    }

    [Fact]
    public void AJumpStopsWithTheHeadAtTheSlantedCeiling()
    {
        LayCeiling();
        for (var x = 1; x < 45; x++)
        {
            var body = Body(width: 20, offsetX: -10, x, bottom: GroundRow * Tile);
            body.Velocity.Y = -1500;
            for (var step = 0; step < 60 && !body.Collision.HitCeiling; step++)
            {
                Step(body);
            }

            Assert.True(body.Collision.HitCeiling);
            Assert.Equal(expected: CeilingAt(x), actual: body.BoxTop);
        }
    }

    [Fact]
    public void TheFlatTopOfASlantedCeilingCanBeStoodOnAndWalkedAcross()
    {
        Map.SetSolid(x: -1, y: 5);
        Map.SetSlant(x: 0, y: 5, TileType.SlantCeiling, left: 0, right: 1);
        Map.SetSolid(x: 1, y: 5);
        var body = Body(width: 12, offsetX: -6, x: -8, bottom: 5 * Tile);

        void Check()
        {
            Assert.Equal(expected: 5 * Tile, actual: body.Position.Y);
            Assert.Equal(expected: (true, false), actual: (body.Collision.IsGrounded, body.Collision.HitWall));
        }

        Walk(body, velocityX: Speed, steps: 20, Check);
    }

    [Fact]
    public void JumpingUphillNeverPutsTheOriginUnderTheLine()
    {
        var ground = Lay(TileType.SlantFloor, 0, 0, 4, 8, 12, 16, 16);
        for (var launch = 100; launch <= 1600; launch += 100)
        {
            var body = Body(width: 20, offsetX: -10, x: Tile + 2, bottom: ground(Tile + 2));
            body.Velocity.Y = -launch;
            for (var step = 0; step < 60; step++)
            {
                body.Velocity.X = Speed;
                Step(body);

                Assert.InRange(actual: body.Position.Y, low: int.MinValue, high: ground(body.Position.X));
            }
        }
    }

    [Fact]
    public void AFrameThatGrowsOnASlantDoesNotMoveTheBody()
    {
        var ground = Lay(TileType.SlantFloor, 0, 4, 8, 8);
        for (var x = 0; x < 3 * Tile; x++)
        {
            var body = Body(width: 25, offsetX: -10, x, bottom: ground(x));

            Map.Pusher().Execute(body, facingLeft: false);

            Assert.Equal(expected: (x, ground(x)), actual: (body.Position.X, body.Position.Y));
        }
    }

    [Fact]
    public void ABodyPushedAlongASlantStaysOnIt()
    {
        foreach (var type in new[] { TileType.SlantFloor, TileType.SlantFloorPlatform })
        {
            var ground = Lay(type, 0, 4, 8, 12, 12);
            var mover = Body(width: 12, offsetX: -6, x: 2, bottom: ground(2));
            var pushed = Body(width: 20, offsetX: -10, x: 20, bottom: ground(20));
            var move = new MoveBodiesWithoutOverlap(
                moveBody: new MoveBody(new ApplyGravity(), moveWithTileCollision: Map.Collider()),
                separateBodies: Map.Separator()
            );
            for (var step = 0; step < 40; step++)
            {
                mover.Velocity.X = Speed;
                move.Execute(first: mover, others: [pushed]);

                Assert.Equal(expected: ground(pushed.Position.X), actual: pushed.Position.Y);
                Assert.Equal(expected: ground(mover.Position.X), actual: mover.Position.Y);
            }

            Assert.True(pushed.Position.X > 20);
            Clear();
        }
    }

    [Fact]
    public void ABodySpawnedOnASlantedTileStandsOnItsLine()
    {
        var ground = Lay(TileType.SlantFloor, 0, 4, 8);
        var body = Body(width: 20, offsetX: -10, x: 0, bottom: 0);
        new PlaceOnTile().Execute(body, new TileCoordinate(X: 0, Y: GroundRow - 1));

        Step(body);

        Assert.Equal(expected: ground(body.Position.X), actual: body.Position.Y);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void ASlopeIsNotALedgeButItsOpenEndIs(int direction)
    {
        // A hill, both feet of which end in a drop.
        for (var x = 0; x < 6; x++)
        {
            Map.SetSolid(x, y: GroundRow);
        }

        Map.SetSlant(x: 1, y: GroundRow - 1, TileType.SlantFloor, left: 0, right: 1);
        Map.SetSolid(x: 2, y: GroundRow - 1);
        Map.SetSolid(x: 3, y: GroundRow - 1);
        Map.SetSlant(x: 4, y: GroundRow - 1, TileType.SlantFloor, left: 1, right: 0);
        var body = Body(width: 20, offsetX: -10, x: 3 * Tile, bottom: (GroundRow - 1) * Tile);
        var find = Map.LedgeFinder();

        Assert.False(find.Execute(body, direction, distance: Tile + Tile / 2));
        Assert.True(find.Execute(body, direction, distance: 3 * Tile));
    }
}
