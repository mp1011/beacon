namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ResolveLayerOpacityTests
{
    private static readonly ResolveLayerOpacity Command = new();

    private static double Opacity(LayerVisibility mode, string? active, string? layer) =>
        Command.Execute(visibility: mode, activeLayer: active, layer: layer);

    [Theory]
    [InlineData(null)]
    [InlineData("a")]
    public void TheActiveLayerIsOpaqueInEveryMode(string? active)
    {
        foreach (var mode in Enum.GetValues<LayerVisibility>())
        {
            Assert.Equal(expected: 1, actual: Opacity(mode: mode, active, layer: active));
        }
    }

    [Theory]
    [InlineData(null, "a")]
    [InlineData("a", null)]
    [InlineData("a", "b")]
    public void OtherLayersFollowTheModeWhetherMainOrSecondary(string? active, string? other)
    {
        Assert.Equal(expected: 1, actual: Opacity(mode: LayerVisibility.ShowAll, active, layer: other));
        Assert.Equal(
            expected: ResolveLayerOpacity.Faded,
            actual: Opacity(mode: LayerVisibility.ShowOthersFaded, active, layer: other)
        );
        Assert.Equal(expected: 0, actual: Opacity(mode: LayerVisibility.ShowActiveOnly, active, layer: other));
    }

    [Fact]
    public void FadedIsBetweenHiddenAndOpaque() =>
        Assert.InRange(actual: ResolveLayerOpacity.Faded, low: 0.01, high: 0.99);

    [Fact]
    public void ShowAllIsTheDefault() =>
        Assert.Equal(expected: LayerVisibility.ShowAll, actual: new EditorState().LayerVisibility);

    [Fact]
    public void ChangingTheModeDoesNotMarkTheDocumentUnsaved()
    {
        var state = new EditorState();

        new SetLayerVisibility().Execute(state, visibility: LayerVisibility.ShowActiveOnly);

        Assert.Equal(expected: LayerVisibility.ShowActiveOnly, actual: state.LayerVisibility);
        Assert.False(state.Dirty);
    }
}
