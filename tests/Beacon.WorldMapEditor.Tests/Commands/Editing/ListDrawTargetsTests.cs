namespace Beacon.WorldMapEditor.Tests.Commands.Editing;

public sealed class ListDrawTargetsTests
{
    private static EditorState State(params string[] names)
    {
        var state = new EditorState();
        foreach (var name in names)
        {
            state.SecondaryRegions.Add(
                new WorldRegion(
                    Name: name,
                    Bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20),
                    Layer: new SecondaryLayer()
                )
            );
        }

        return state;
    }

    [Fact]
    public void ListsTheMainLayerThenTheSecondaryRegionsInOrder()
    {
        var targets = new ListDrawTargets().Execute(State("b", "a"));

        Assert.Equal(expected: [ListDrawTargets.MainLayer, "b", "a"], actual: targets);
    }

    [Fact]
    public void KeepsAChosenTargetThatStillExists()
    {
        var state = State("a");
        state.DrawTarget = "a";

        new ListDrawTargets().Execute(state);

        Assert.Equal(expected: "a", actual: state.DrawTarget);
    }

    [Fact]
    public void FallsBackToTheMainLayerWithoutTouchingTheDocument()
    {
        var state = State("a");
        state.DrawTarget = "gone";

        new ListDrawTargets().Execute(state);

        Assert.Null(state.DrawTarget);
        Assert.False(state.Dirty);
    }
}
