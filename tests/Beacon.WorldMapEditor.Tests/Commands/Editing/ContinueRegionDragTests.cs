namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ContinueRegionDragTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    /// <summary>A 40x40 region at (100,-50), and a neighbour 20 tiles to its right.</summary>
    private EditorState State()
    {
        var state = TestEditing.Regions(
            _images,
            TestEditing.Region(name: "a", x: 100, y: -50, width: 40, height: 40),
            TestEditing.Region(name: "b", x: 160, y: -50, width: 40, height: 40)
        );
        state.SelectedRegion = 0;
        return state;
    }

    /// <summary>One tile to a pixel, with tile (0,-100) at the top left of the screen.</summary>
    private static WorldView View() => new() { Scale = 1, Top = -100, Fitted = false };

    /// <summary>Where a world position is on that screen.</summary>
    private static Point At(int x, int y) => new(x, y: y + 100);

    private static void Drag(EditorState state, Point from, params Point[] through)
    {
        TestEditing.BeginDrag().Execute(state, View(), screen: from);
        foreach (var point in through)
        {
            TestEditing.ContinueDrag().Execute(state, View(), screen: point);
        }
    }

    [Theory]
    [InlineData(100, -50, 90, -70, 90, -70, 50, 60)]
    [InlineData(140, -50, 150, -70, 100, -70, 50, 60)]
    [InlineData(100, -10, 90, 10, 90, -50, 50, 60)]
    [InlineData(140, -10, 150, 10, 100, -50, 50, 60)]
    public void ResizesFromTheOppositeCorner(
        int fromX,
        int fromY,
        int toX,
        int toY,
        int x,
        int y,
        int width,
        int height)
    {
        var state = State();

        Drag(state, from: At(fromX, y: fromY), At(toX, y: toY));

        Assert.Equal(expected: new Rectangle(x, y, width, height), actual: state.Regions[0].Bounds);
        Assert.True(state.Dirty);
        Assert.Null(state.Ghost);
    }

    [Theory]
    [InlineData(500, 500, TileRegion.MinSize)]
    [InlineData(-500, -500, TileRegion.MaxSize)]
    public void ClampsTheSizeWhenResizing(int dx, int dy, int size)
    {
        var state = State();

        Drag(state, from: At(x: 100, y: -50), At(x: 100 + dx, y: -50 + dy));

        Assert.Equal(
            expected: new Rectangle(x: 140 - size, y: -10 - size, width: size, height: size),
            actual: state.Regions[0].Bounds
        );
    }

    [Fact]
    public void AnOverlappingResizeKeepsTheLastValidRectangle()
    {
        var state = State();

        Drag(state, from: At(x: 140, y: -10), At(x: 150, y: -10), At(x: 170, y: -10));

        Assert.Equal(expected: new Rectangle(x: 100, y: -50, width: 50, height: 40), actual: state.Regions[0].Bounds);
        Assert.Equal(
            expected: new RegionGhost(Bounds: new Rectangle(x: 100, y: -50, width: 70, height: 40), Valid: false),
            actual: state.Ghost
        );
    }

    [Fact]
    public void MovesByTheTilesDragged()
    {
        var state = State();

        Drag(state, from: At(x: 120, y: -30), At(x: 110, y: -5));

        Assert.Equal(expected: new Rectangle(x: 90, y: -25, width: 40, height: 40), actual: state.Regions[0].Bounds);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void AMoveIntoAnOverlapKeepsTheLastValidPosition()
    {
        var state = State();

        Drag(state, from: At(x: 120, y: -30), At(x: 130, y: -30), At(x: 150, y: -30));

        Assert.Equal(expected: new Point(x: 110, y: -50), actual: state.Regions[0].Bounds.Location);
        Assert.False(state.Ghost!.Valid);
    }

    /// <summary>Zoomed out a pixel is several tiles, so a shaky click must not move anything.</summary>
    [Fact]
    public void AClickChangesNothing()
    {
        var state = State();

        Drag(state, from: At(x: 120, y: -30), At(x: 122, y: -28));

        Assert.Equal(expected: new Point(x: 100, y: -50), actual: state.Regions[0].Bounds.Location);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void CanBeDraggedBackNearWhereItBegan()
    {
        var state = State();

        Drag(state, from: At(x: 120, y: -30), At(x: 100, y: -30), At(x: 121, y: -30));

        Assert.Equal(expected: new Point(x: 101, y: -50), actual: state.Regions[0].Bounds.Location);
    }

    [Theory]
    [InlineData(250, 0, 200, -20, 50, 20)]
    [InlineData(150, -60, 150, -60, 50, 40)]
    [InlineData(202, -18, 200, -20, TileRegion.MinSize, TileRegion.MinSize)]
    [InlineData(600, 500, 200, -20, TileRegion.MaxSize, TileRegion.MaxSize)]
    public void DrawsANewRegionOfAllowedSize(int toX, int toY, int x, int y, int width, int height)
    {
        var state = State();
        state.Regions.RemoveAt(1);

        Drag(state, from: At(x: 200, y: -20), At(x: 210, y: -10), At(toX, y: toY));

        var bounds = new Rectangle(x, y, width, height);
        Assert.Equal(expected: new RegionGhost(bounds, Valid: true), actual: state.Ghost);
        Assert.Single(state.Regions);
        Assert.False(state.Dirty);
    }

    [Theory]
    [InlineData(201, -19, 200, -20, 1, 1)]
    [InlineData(900, 500, 200, -20, 700, 520)]
    public void DrawsANewSecondaryRegionOfAnySize(int toX, int toY, int x, int y, int width, int height)
    {
        var state = State();
        state.Mode = EditorMode.SecondaryRegions;

        Drag(state, from: At(x: 200, y: -20), At(x: 210, y: -10), At(toX, y: toY));

        var bounds = new Rectangle(x, y, width, height);
        Assert.Equal(expected: new RegionGhost(bounds, Valid: true), actual: state.Ghost);
    }

    [Fact]
    public void ShowsAnOverlappingNewRegionAsInvalid()
    {
        var state = State();

        Drag(state, from: At(x: 150, y: -40), At(x: 180, y: -10));

        Assert.False(state.Ghost!.Valid);
    }

    [Fact]
    public void DraggingASecondaryRegionOverAnotherIsNotRefused()
    {
        var state = TestEditing.Secondary(_images);
        TestEditing.Add().Execute(state, name: "a", bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20));
        TestEditing.Add().Execute(state, name: "b", bounds: new Rectangle(x: 50, y: 0, width: 20, height: 20));
        var view = TestEditing.View();

        Assert.True(TestEditing.BeginDrag().Execute(state, view, screen: new Point(x: 60, y: 10)));
        TestEditing.ContinueDrag().Execute(state, view, screen: new Point(x: 20, y: 10));

        var moved = new Rectangle(x: 10, y: 0, width: 20, height: 20);
        Assert.Equal(expected: moved, actual: state.SecondaryRegions[1].Bounds);
        Assert.Null(state.Ghost);
    }
}
