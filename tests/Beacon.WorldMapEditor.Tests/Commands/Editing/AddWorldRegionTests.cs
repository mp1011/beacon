namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class AddWorldRegionTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    [Fact]
    public void AddsAtTheEndSelectsAndMarksDirty()
    {
        var state = TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 0, y: 0));
        var bounds = new Rectangle(x: 50, y: 0, width: 20, height: 20);

        Assert.Null(TestEditing.Add().Execute(state, name: " b ", bounds));

        Assert.Equal(expected: new WorldRegion(Name: "b", bounds), actual: state.Regions[1]);
        Assert.Equal(expected: 1, actual: state.SelectedRegion);
        Assert.True(state.Dirty);
    }

    [Theory]
    [InlineData("a", 50)]
    [InlineData("b", 10)]
    public void RefusesABadNameOrPlace(string name, int x)
    {
        var state = TestEditing.Regions(_images, TestEditing.Region(name: "a", x: 0, y: 0));

        var error = TestEditing.Add().Execute(state, name, bounds: new Rectangle(x, y: 0, width: 20, height: 20));

        Assert.NotNull(error);
        Assert.Single(state.Regions);
        Assert.False(state.Dirty);
    }

    [Fact]
    public void OverlappingSecondaryRegionsAreBothAcceptedWithADefaultLayer()
    {
        var state = TestEditing.Secondary(_images);
        var first = new Rectangle(x: 0, y: 0, width: 20, height: 20);
        var second = new Rectangle(x: 5, y: 5, width: 20, height: 20);

        Assert.Null(TestEditing.Add().Execute(state, name: "far", bounds: first));
        Assert.Null(TestEditing.Add().Execute(state, name: "near", bounds: second));

        Assert.Equal(expected: ["far", "near"], actual: state.SecondaryRegions.Select(region => region.Name));
        Assert.All(
            collection: state.SecondaryRegions,
            action: region => Assert.Equal(expected: new SecondaryLayer(), actual: region.Layer)
        );
        Assert.Equal(expected: 1, actual: state.SelectedSecondary);
        Assert.Single(state.Regions);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void ASecondaryRegionMayBeSmallerOrLargerThanAMainRegion()
    {
        var state = TestEditing.Secondary(_images);
        var tiny = new Rectangle(x: 0, y: 0, width: 4, height: 4);
        var huge = new Rectangle(x: 0, y: 0, width: TileRegion.MaxSize * 10, height: 4);

        Assert.Null(TestEditing.Add().Execute(state, name: "tiny", bounds: tiny));
        Assert.Null(TestEditing.Add().Execute(state, name: "huge", bounds: huge));

        Assert.Equal(expected: [tiny, huge], actual: state.SecondaryRegions.Select(region => region.Bounds));
    }

    [Fact]
    public void AMainRegionOverlappingIsStillRefusedInRegionsMode()
    {
        var state = TestEditing.Secondary(_images);
        state.Mode = EditorMode.Regions;

        var overlapping = new Rectangle(x: 5, y: 5, width: 20, height: 20);

        var error = TestEditing.Add().Execute(state, name: "b", bounds: overlapping);

        Assert.NotNull(error);
    }
}
