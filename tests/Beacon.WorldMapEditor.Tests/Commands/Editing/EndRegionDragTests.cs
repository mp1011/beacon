namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class EndRegionDragTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ReturnsOnlyAValidNewRectangleAndEndsTheDrag(bool valid)
    {
        var state = TestEditing.State(_images);
        var bounds = new Rectangle(x: 1, y: 2, width: 20, height: 30);
        TestEditing.BeginDrag().Execute(state, TestEditing.View(), screen: new Point(x: 1, y: 2));
        state.Ghost = new RegionGhost(Bounds: bounds, valid);

        var drawn = new EndRegionDrag().Execute(state);

        Assert.Equal(expected: valid ? bounds : (Rectangle?)null, actual: drawn);
        Assert.Null(state.Drag);
        Assert.Null(state.Ghost);
    }

    [Fact]
    public void AMoveDrawsNoNewRegion()
    {
        var state = TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 10, y: 10));
        TestEditing.BeginDrag().Execute(state, TestEditing.View(), screen: new Point(x: 20, y: 20));
        state.Ghost = new RegionGhost(Bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20), Valid: true);

        Assert.Null(new EndRegionDrag().Execute(state));
    }
}
