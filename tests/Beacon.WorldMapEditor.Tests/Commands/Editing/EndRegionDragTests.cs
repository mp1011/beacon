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

        var drawn = new EndRegionDrag(new AddUsedTileSets()).Execute(state);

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

        Assert.Null(new EndRegionDrag(new AddUsedTileSets()).Execute(state));
    }

    [Fact]
    public void ShrinkingASecondaryRegionDropsTheTilesOutsideItAndKeepsTheRest()
    {
        var state = TestEditing.Secondary(_images);
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "sky",
                Bounds: new Rectangle(x: 0, y: 0, width: 10, height: 10),
                Layer: new SecondaryLayer()
            )
        );
        var kept = new TileCoordinate(X: 2, Y: 2);
        var dropped = new TileCoordinate(X: 8, Y: 8);
        state.SecondaryTiles["sky"] = new Dictionary<TileCoordinate, int> { [kept] = 1, [dropped] = 1 };
        state.SelectedSecondary = 0;
        state.Drag = new RegionDrag(
            Handle: RegionDragHandle.Move,
            Start: new Rectangle(x: 0, y: 0, width: 10, height: 10),
            StartX: 0,
            StartY: 0,
            StartScreen: new Point(x: 0, y: 0)
        );
        var shrunk = new Rectangle(x: 0, y: 0, width: 5, height: 5);
        state.SecondaryRegions[0] = state.SecondaryRegions[0] with { Bounds = shrunk };

        new EndRegionDrag(new AddUsedTileSets()).Execute(state);

        Assert.Equal(expected: [kept], actual: state.SecondaryTiles["sky"].Keys);
    }
}
