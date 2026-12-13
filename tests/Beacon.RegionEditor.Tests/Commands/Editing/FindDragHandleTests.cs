namespace Beacon.RegionEditor.Tests.Commands.Editing;

public class FindDragHandleTests
{
    private readonly FindDragHandle _find = new();

    [Theory]
    [InlineData(97, 140, DragHandle.Left)]
    [InlineData(203, 140, DragHandle.Right)]
    [InlineData(150, 96, DragHandle.Top)]
    [InlineData(150, 184, DragHandle.Bottom)]
    [InlineData(150, 140, DragHandle.Move)]
    public void GrabsTheSelectedRegionsEdgesAndInside(int x, int y, DragHandle handle) =>
        Assert.Equal(
            expected: (handle, 0),
            actual: _find.Execute(TestSheets.State(selected: 0), TestSheets.View, screen: new Point(x, y))
        );

    [Fact]
    public void MovesAnotherRegionFromInside() =>
        Assert.Equal(
            expected: (DragHandle.Move, 1),
            actual: _find.Execute(TestSheets.State(selected: 0), TestSheets.View, screen: new Point(x: 330, y: 130))
        );

    [Theory]
    [InlineData(500, 400, DragHandle.NewRegion)]
    [InlineData(297, 130, DragHandle.NewRegion)]
    [InlineData(700, 100, DragHandle.None)]
    public void EmptySheetSpaceStartsANewRegion(int x, int y, DragHandle handle) =>
        Assert.Equal(
            expected: (handle, -1),
            actual: _find.Execute(TestSheets.State(), TestSheets.View, screen: new Point(x, y))
        );

    [Fact]
    public void PicksTheSmallestOfOverlappingRegions()
    {
        var state = TestSheets.State();
        state.Document.Regions.Add(new NamedRegion(
            Name: "inner",
            Rect: new PixelRect(X: 12, Y: 12, Width: 2, Height: 2)
        ));

        Assert.Equal(
            expected: (DragHandle.Move, 2),
            actual: _find.Execute(state, TestSheets.View, screen: new Point(x: 130, y: 130))
        );
    }
}
