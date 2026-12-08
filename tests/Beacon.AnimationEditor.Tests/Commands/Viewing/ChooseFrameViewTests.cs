namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class ChooseFrameViewTests
{
    private static readonly Size Canvas = new(400, 600);
    private readonly ChooseFrameView _choose = new(new FitFrameView());

    /// <summary>Frames whose regions and origins differ, like the hero's jump.</summary>
    private static EditorState JumpState() => TestSheets.State(
        EditMode.None,
        new SpriteFrame(new PixelRect(0, 96, 32, 48), new PixelRect(10, 20, 12, 24), new PixelPoint(16, 46)),
        new SpriteFrame(new PixelRect(32, 96, 30, 44), new PixelRect(8, 11, 12, 24), new PixelPoint(14, 37)));

    [Fact]
    public void WhileEditingTheFrameFillsTheCanvas()
    {
        var state = JumpState();
        state.FrameIndex = 1;

        Assert.Equal(new FitFrameView().Execute(Canvas, state.Frames[1].Region), _choose.Execute(Canvas, state));
    }

    [Fact]
    public void WhileAnimatingEveryOriginLandsWhereTheFirstFramesDoes()
    {
        var state = JumpState();
        state.Animating = true;
        var first = new FitFrameView().Execute(Canvas, state.Frames[0].Region);
        state.FrameIndex = 1;

        var view = _choose.Execute(Canvas, state);

        var frame = state.Frames[1];
        Assert.Equal(first.Scale, view.Scale);
        Assert.Equal(first.ScreenX(0 + 16), view.ScreenX(frame.Region.X + frame.Origin.X));
        Assert.Equal(first.ScreenY(96 + 46), view.ScreenY(frame.Region.Y + frame.Origin.Y));
    }

    [Fact]
    public void WhileAnimatingTheFirstFrameIsFittedAsUsual()
    {
        var state = JumpState();
        state.Animating = true;

        Assert.Equal(new FitFrameView().Execute(Canvas, state.Frames[0].Region), _choose.Execute(Canvas, state));
    }
}
