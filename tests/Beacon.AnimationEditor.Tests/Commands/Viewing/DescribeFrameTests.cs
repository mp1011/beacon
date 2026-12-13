namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class DescribeFrameTests
{
    private readonly DescribeFrame _describe = new();

    [Fact]
    public void NamesTheFrameAndItsValues()
    {
        var state = TestSheets.State();
        state.FrameIndex = 1;

        Assert.Equal(
            expected: "walk 2/3   region 20,10,32,48   hitbox 10,22,12,24   origin 16,48",
            actual: _describe.Execute(state)
        );
    }

    [Fact]
    public void MarksUnsavedChanges()
    {
        var state = TestSheets.State();
        state.Dirty = true;

        Assert.EndsWith(expectedEndString: "   (unsaved)", actualString: _describe.Execute(state));
    }

    [Fact]
    public void IncludesTheWeakspotHitboxWhenThereIsOne() =>
        Assert.Equal(
            expected: "walk 1/1   region 20,10,32,48   hitbox 10,22,12,24   weakspot 23,10,6,8   origin 16,48",
            actual: _describe.Execute(TestSheets.State(EditMode.None, TestSheets.WeakFrame))
        );

    [Fact]
    public void IncludesTheDamageHitboxWhenThereIsOne() =>
        Assert.Equal(
            expected: "walk 1/1   region 20,10,32,48   hitbox 10,22,12,24   damage 23,10,6,8   origin 16,48",
            actual: _describe.Execute(TestSheets.State(EditMode.None, TestSheets.SwordFrame))
        );
}
