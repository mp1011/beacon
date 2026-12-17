namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class SetRegionLayerTests : IDisposable
{
    private readonly WorldImages _images = new();

    public void Dispose() => _images.Dispose();

    [Fact]
    public void EditingTheLayerChangesTheSelectedRegionAndMarksItUnsaved()
    {
        var state = TestEditing.Secondary(_images);
        TestEditing.Add().Execute(state, name: "a", bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20));
        state.Dirty = false;
        var layer = new SecondaryLayer(Order: 2, ParallaxX: 0.5, ParallaxY: -1.5, RepeatX: true, RepeatY: false);

        Assert.Null(new SetRegionLayer().Execute(state, layer));

        Assert.Equal(expected: layer, actual: state.SecondaryRegions[0].Layer);
        Assert.True(state.Dirty);
    }

    [Fact]
    public void OrderZeroIsRefused()
    {
        var state = TestEditing.Secondary(_images);
        TestEditing.Add().Execute(state, name: "a", bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20));
        state.Dirty = false;

        var error = new SetRegionLayer().Execute(state, new SecondaryLayer(Order: 0));

        Assert.NotNull(error);
        Assert.Equal(expected: -1, actual: state.SecondaryRegions[0].Layer?.Order);
        Assert.False(state.Dirty);
    }
}
