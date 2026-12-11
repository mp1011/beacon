namespace Beacon.AnimationEditor.Tests.Models.Editing;

public class EditorStateTests
{
    [Theory]
    [InlineData(null, null, null, 166)]
    [InlineData(null, null, 3, 50)]
    [InlineData(null, 2, 3, 33)]
    [InlineData(1, 2, 3, 16)]
    public void TheCurrentFrameLastsAsLongAsInTheGame(int? frame, int? animation, int? sheet, int milliseconds)
    {
        var durations = new Dictionary<string, int>();
        if (animation is { } steps)
        {
            durations["walk"] = steps;
        }

        var state = new EditorState
        {
            Document = new AnimationDocument(
                path: "unused.json",
                animations: new OrderedDictionary<string, List<List<SpriteFrame>>> { ["walk"] = [[TestSheets.Frame with { Duration = frame }]] },
                duration: sheet,
                animationDurations: durations
            ),
            AnimationName = "walk",
        };

        Assert.Equal(expected: milliseconds, actual: state.FrameMilliseconds);
    }
}
