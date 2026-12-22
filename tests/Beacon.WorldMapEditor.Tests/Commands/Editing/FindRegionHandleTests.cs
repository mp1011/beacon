namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class FindRegionHandleTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    private (RegionDragHandle Handle, int Index) Find(int x, int y, int selected = 0)
    {
        var state = TestEditing.Regions(
            _images,
            TestEditing.Region(name: "a", x: 10, y: 10, width: 100, height: 40),
            TestEditing.Region(name: "b", x: 200, y: 10)
        );
        state.SelectedRegion = selected;
        return new FindRegionHandle().Execute(state, TestEditing.View(), screen: new Point(x, y));
    }

    [Theory]
    [InlineData(10, 10, RegionDragHandle.TopLeft)]
    [InlineData(110, 10, RegionDragHandle.TopRight)]
    [InlineData(10, 50, RegionDragHandle.BottomLeft)]
    [InlineData(112, 53, RegionDragHandle.BottomRight)]
    public void GrabsTheSelectedRegionsCorners(int x, int y, RegionDragHandle handle) =>
        Assert.Equal(expected: (handle, 0), actual: Find(x, y));

    [Theory]
    [InlineData(60, 30, 0, 0)]
    [InlineData(60, 10, 0, 0)]
    [InlineData(210, 20, 0, 1)]
    [InlineData(11, 11, -1, 0)]
    public void MovesTheRegionUnderThePoint(int x, int y, int selected, int index) =>
        Assert.Equal(expected: (RegionDragHandle.Move, index), actual: Find(x, y, selected));

    [Fact]
    public void DrawsANewRegionOnEmptyWorld() =>
        Assert.Equal(expected: (RegionDragHandle.NewRegion, -1), actual: Find(x: 150, y: 30));

    [Fact]
    public void DoesNothingOffTheWorld() =>
        Assert.Equal(expected: (RegionDragHandle.None, -1), actual: Find(x: 500, y: 30));

    [Theory]
    [InlineData(10, 10)] // the selected region's corner
    [InlineData(60, 30)] // inside a region
    [InlineData(150, 30)] // empty world
    public void GrabsNothingInObjectPlacementMode(int x, int y)
    {
        var state = TestEditing.Regions(
            _images,
            TestEditing.Region(name: "a", x: 10, y: 10, width: 100, height: 40)
        );
        state.SelectedRegion = 0;
        state.Mode = EditorMode.ObjectPlacement;

        var found = new FindRegionHandle().Execute(state, TestEditing.View(), screen: new Point(x, y));

        Assert.Equal(expected: RegionDragHandle.None, actual: found.Handle);
        Assert.False(TestEditing.BeginDrag().Execute(state, TestEditing.View(), screen: new Point(x, y)));
        Assert.Equal(expected: 0, actual: state.SelectedRegion);
    }

    /// <summary>Zoomed out, the corners' reach must not cover the whole region.</summary>
    [Fact]
    public void LeavesTheMiddleOfASmallRegionForMoving()
    {
        var state = TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 20, y: 20, width: 16, height: 16));
        state.SelectedRegion = 0;

        var middle = new FindRegionHandle().Execute(
            state,
            TestEditing.View(scale: 0.5),
            screen: new Point(x: 14, y: 14)
        );

        Assert.Equal(expected: RegionDragHandle.Move, actual: middle.Handle);
    }
}
