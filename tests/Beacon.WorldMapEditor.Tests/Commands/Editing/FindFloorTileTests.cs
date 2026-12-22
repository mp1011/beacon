namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class FindFloorTileTests
{
    private const int Solid = 1;
    private const int Window = 2;
    private const int Platform = 3;
    private const int Background = 4;

    /// <summary>The column the enemy falls down; the others stay empty.</summary>
    private const int Column = 1;

    /// <summary>One region, 3 wide and as high as the column, which holds these tiles from the top down.</summary>
    private static EditorState State(params int[] column)
    {
        var state = TestEditing.LightState(width: 3, height: column.Length);
        state.TileSheet = state.TileSheet! with
        {
            Types = new Dictionary<int, TileType>
            {
                [Solid] = TileType.Solid,
                [Window] = TileType.Window,
                [Platform] = TileType.Platform,
                [Background] = TileType.Background,
            },
        };
        for (var y = 0; y < column.Length; y++)
        {
            state.World!.Tiles[Column, y] = column[y];
        }

        return state;
    }

    private static void SetRegions(EditorState state, params (int Top, int Height)[] regions)
    {
        state.Regions.Clear();
        foreach (var (top, height) in regions)
        {
            state.Regions.Add(TestEditing.Region(name: $"r{top}", x: 0, y: top, width: 3, height));
        }
    }

    private static TileCoordinate? Find(EditorState state, int fromY) =>
        TestEditing.FindFloor().Execute(state, start: new TileCoordinate(X: Column, Y: fromY));

    private static void AssertFallsTo(int expectedY, EditorState state, int fromY) =>
        Assert.Equal(expected: new TileCoordinate(X: Column, Y: expectedY), actual: Find(state, fromY));

    [Theory]
    [InlineData(Solid)]
    [InlineData(Window)]
    [InlineData(Platform)]
    public void FallsToTheTileDirectlyAboveTheGround(int ground) =>
        AssertFallsTo(expectedY: 3, State(0, 0, 0, 0, ground, 0), fromY: 0);

    [Fact]
    public void PassesThroughBackgroundTiles() =>
        AssertFallsTo(expectedY: 3, State(0, Background, 0, Background, Solid), fromY: 0);

    [Fact]
    public void ChoosesTheUpperOfTwoFloors() =>
        AssertFallsTo(expectedY: 1, State(0, 0, Platform, 0, 0, Solid), fromY: 0);

    [Fact]
    public void StaysOnAFloor() =>
        AssertFallsTo(expectedY: 2, State(0, 0, 0, Solid, 0, Solid), fromY: 2);

    [Fact]
    public void FallsOutOfSolidIntoTheCaveBelow() =>
        AssertFallsTo(expectedY: 4, State(Solid, Solid, 0, 0, 0, Solid), fromY: 0);

    [Fact]
    public void FindsNothingInSolidWithNoOpeningBelow() =>
        Assert.Null(Find(State(0, Solid, Window, Solid), fromY: 1));

    [Fact]
    public void LandsOnTheBottomRowOfAnEmptyRegion()
    {
        var state = State(0, 0, 0, 0, 0, 0);
        SetRegions(state, (Top: 0, Height: 4));

        AssertFallsTo(expectedY: 3, state, fromY: 0);
    }

    [Fact]
    public void FallsOnIntoARegionDirectlyBelow()
    {
        var state = State(0, 0, 0, 0, 0, 0);
        // The lower one is first, as regions are in file order.
        SetRegions(state, (Top: 3, Height: 2), (Top: 0, Height: 3));

        AssertFallsTo(expectedY: 4, state, fromY: 0);
    }

    [Fact]
    public void TreatsARegionsTilesOutsideTheWorldAsEmpty()
    {
        var state = State(0, 0);
        SetRegions(state, (Top: -2, Height: 7));

        AssertFallsTo(expectedY: 4, state, fromY: -2);
    }

    [Fact]
    public void FindsNothingFromOutsideEveryRegion()
    {
        var state = State(0, 0, 0, 0, 0, 0);
        SetRegions(state, (Top: 2, Height: 3));

        Assert.Null(Find(state, fromY: 0));
    }
}
