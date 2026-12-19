namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class PaintTilesTests : IDisposable
{
    private readonly WorldImages _images = new();
    private readonly EditorState _state;
    private readonly PaintTiles _paint;

    public PaintTilesTests()
    {
        _state = TestEditing.State(_images);
        _paint = new PaintTiles(
            TestEditing.SetTile(_images),
            new SetSecondaryTile(),
            new SetSecondaryMask(),
            new ChooseAutoTile(new Random(1))
        );
        _state.Mode = EditorMode.Tiles;
        _state.Regions.Add(TestEditing.Region(name: "world", x: 0, y: -100, width: 50, height: 200));
        _state.SelectedRegion = 0;
    }

    public void Dispose() => _images.Dispose();

    /// <summary>One screen pixel a tile, with screen (0,0) at tile (0,-100), the top of the sky.</summary>
    private static WorldView View() => new() { Top = -100, Fitted = false };

    [Fact]
    public void DrawsGroundUnderThePoint()
    {
        var reached = _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: false);

        Assert.Equal(expected: new TileCoordinate(X: 3, Y: -98), actual: reached);
        Assert.Equal(expected: [reached], actual: _state.Painted.Keys);
        Assert.Equal(expected: WorldTiles.Ground, actual: _state.World!.At(x: 3, y: -98));
    }

    /// <summary>The mouse moves several tiles between events, which must not leave gaps.</summary>
    [Fact]
    public void DrawsEveryTileFromThePreviousOne()
    {
        _paint.Execute(
            _state,
            View(),
            screen: new Point(x: 4, y: 2),
            previous: new TileCoordinate(X: 0, Y: -100),
            erase: false
        );

        var columns = _state.Painted.Keys.Select(tile => tile.X).Order();
        Assert.Equal(expected: [0, 1, 2, 3, 4], actual: columns);
    }

    [Fact]
    public void WhileEditingAMaskTheLeftButtonMasksAndTheRightUnmasksWithoutDrawing()
    {
        _state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "house",
                Bounds: new Rectangle(x: 0, y: -100, width: 10, height: 10),
                Layer: new SecondaryLayer()
            )
        );
        _state.SelectedSecondary = 0;
        _state.Mode = EditorMode.SecondaryRegions;
        _state.EditingMask = true;
        var screen = new Point(x: 3, y: 2);

        _paint.Execute(_state, View(), screen, previous: null, erase: false);

        Assert.Contains(expected: new TileCoordinate(X: 3, Y: -98), collection: _state.SecondaryMasks["house"]);
        Assert.Empty(_state.Painted);

        _paint.Execute(_state, View(), screen, previous: null, erase: true);

        Assert.Empty(_state.SecondaryMasks);
    }

    [Fact]
    public void DrawsTheSelectedTile()
    {
        _state.SelectedTile = 7;

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: false);

        Assert.Equal(expected: 7, actual: _state.World!.At(x: 3, y: -98));
    }

    [Theory]
    [InlineData(-90, WorldTiles.Empty)]
    [InlineData(0, WorldTiles.Water)]
    [InlineData(10, WorldTiles.Water)]
    public void ErasingLeavesWaterFromSeaLevelDownAndNothingAbove(int y, int expected)
    {
        TestEditing.SetTile(_images).Execute(_state, tile: new TileCoordinate(X: 3, y), id: WorldTiles.Ground);

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: y + 100), previous: null, erase: true);

        Assert.Equal(expected, actual: _state.World!.At(x: 3, y));
    }

    /// <summary>Tile 2 may go right of 1 and 3, and 3 right of 2, all in one auto group.</summary>
    private void UseAutoTiles()
    {
        _state.TileSheet = TestEditing.PaletteSheet() with
        {
            AutoTiles = new Dictionary<int, AutoTileRule>
            {
                [1] = TestEditing.AutoRule(right: [2]),
                [2] = TestEditing.AutoRule(right: [3]),
                [3] = TestEditing.AutoRule(right: [2]),
            },
        };
        _state.SelectedTile = 1;
        _state.AutoTiles = true;
    }

    private int[] DrawRow(int from, int to)
    {
        _paint.Execute(
            _state,
            View(),
            screen: new Point(x: to, y: 0),
            previous: new TileCoordinate(X: from, Y: -100),
            erase: false
        );
        return [.. Enumerable.Range(start: from, count: to - from + 1).Select(x => _state.World!.At(x, y: -100))];
    }

    [Fact]
    public void AStrokeWithAutoTilesFollowsTheRulesFromTileToTile()
    {
        UseAutoTiles();

        Assert.Equal(expected: [1, 2, 3, 2], actual: DrawRow(from: 0, to: 3));
    }

    [Fact]
    public void AStrokeWithAutoTilesOffDrawsTheSelectedTile()
    {
        UseAutoTiles();
        _state.AutoTiles = false;

        Assert.Equal(expected: [1, 1, 1], actual: DrawRow(from: 0, to: 2));
    }

    [Fact]
    public void AStrokeWithAutoTilesFollowsTheRulesInASecondaryRegion()
    {
        SelectSky();
        UseAutoTiles();

        DrawRow(from: 2, to: 4);

        var tiles = _state.SecondaryTiles["sky"];
        Assert.Equal(expected: [1, 2, 3], actual: tiles.OrderBy(entry => entry.Key.X).Select(entry => entry.Value));
    }

    [Fact]
    public void OnlyThePressRerollsATileThatIsAlreadyAValidChoice()
    {
        UseAutoTiles();
        _state.TileSheet = _state.TileSheet! with
        {
            AutoTiles = new Dictionary<int, AutoTileRule>
            {
                [1] = TestEditing.AutoRule(right: [2, 3]),
                [2] = TestEditing.AutoRule(),
                [3] = TestEditing.AutoRule(),
            },
        };
        var set = TestEditing.SetTile(_images);
        set.Execute(_state, tile: new TileCoordinate(X: 0, Y: -100), id: 1);
        set.Execute(_state, tile: new TileCoordinate(X: 1, Y: -100), id: 2);
        var target = new TileCoordinate(X: 1, Y: -100);

        for (var i = 0; i < 20; i++)
        {
            _paint.Execute(_state, View(), screen: new Point(x: 1, y: 0), previous: target, erase: false);
            Assert.Equal(expected: 2, actual: _state.World!.At(x: 1, y: -100));
        }

        _paint.Execute(_state, View(), screen: new Point(x: 1, y: 0), previous: null, erase: false);
        Assert.Equal(expected: 3, actual: _state.World!.At(x: 1, y: -100));
    }

    private void SelectSky()
    {
        _state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 2, y: -100, width: 3, height: 5),
                Layer: new SecondaryLayer()
            )
        );
        _state.SelectedRegion = -1;
        _state.SelectedSecondary = 0;
    }

    [Fact]
    public void ASecondaryTargetTakesOnlyTheTilesInsideItAndLeavesTheWorldAlone()
    {
        SelectSky();
        _state.SelectedTile = 7;

        _paint.Execute(
            _state,
            View(),
            screen: new Point(x: 6, y: 0),
            previous: new TileCoordinate(X: 0, Y: -100),
            erase: false
        );

        Assert.Equal(expected: [2, 3, 4], actual: _state.SecondaryTiles["sky"].Keys.Select(tile => tile.X).Order());
        Assert.All(
            collection: _state.SecondaryTiles["sky"].Values,
            action: id => Assert.Equal(expected: 7, actual: id)
        );
        Assert.Empty(_state.Painted);
    }

    [Fact]
    public void ErasingASecondaryTargetEmptiesOnlyInsideIt()
    {
        SelectSky();
        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 0), previous: null, erase: false);

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 0), previous: null, erase: true);

        Assert.Empty(_state.SecondaryTiles["sky"]);
    }

    [Fact]
    public void AStrokeCrossingTheEdgeOfTheSelectedMainRegionChangesOnlyTheTilesInside()
    {
        _state.Regions[0] = TestEditing.Region(name: "world", x: 2, y: -100, width: 3, height: 5);

        _paint.Execute(
            _state,
            View(),
            screen: new Point(x: 6, y: 0),
            previous: new TileCoordinate(X: 0, Y: -100),
            erase: false
        );

        Assert.Equal(expected: [2, 3, 4], actual: _state.Painted.Keys.Select(tile => tile.X).Order());
        Assert.False(_state.Painted.ContainsKey(new TileCoordinate(X: 5, Y: -100)));
    }

    [Fact]
    public void WithNothingSelectedAStrokeChangesNothingAndLeavesTheDocumentClean()
    {
        _state.SelectedRegion = -1;
        _state.Dirty = false;

        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: false);
        _paint.Execute(_state, View(), screen: new Point(x: 3, y: 2), previous: null, erase: true);

        Assert.Empty(_state.Painted);
        Assert.False(_state.Dirty);
    }

    [Fact]
    public void ErasingInsideTheSelectedMainRegionLeavesTilesOutsideItAlone()
    {
        TestEditing.SetTile(_images).Execute(_state, tile: new TileCoordinate(X: 60, Y: -90), id: WorldTiles.Ground);
        _paint.Execute(_state, View(), screen: new Point(x: 60, y: 10), previous: null, erase: true);

        Assert.Equal(expected: WorldTiles.Ground, actual: _state.World!.At(x: 60, y: -90));
    }
}
