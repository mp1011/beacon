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
}
