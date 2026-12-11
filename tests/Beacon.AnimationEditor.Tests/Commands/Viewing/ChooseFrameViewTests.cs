namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class ChooseFrameViewTests
{
    private static readonly Size Canvas = new(width: 400, height: 600);
    private readonly ChooseFrameView _choose = new(new FitFrameView());

    /// <summary>Frames whose regions and origins differ, like the hero's jump.</summary>
    private static EditorState JumpState() => TestSheets.State(
        EditMode.None,
        new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 96, Width: 32, Height: 48),
            Hitbox: new PixelRect(X: 10, Y: 20, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 16, Y: 46)
        ),
        new SpriteFrame(
            Region: new PixelRect(X: 32, Y: 96, Width: 30, Height: 44),
            Hitbox: new PixelRect(X: 8, Y: 11, Width: 12, Height: 24),
            Origin: new PixelPoint(X: 14, Y: 37)
        ));

    [Fact]
    public void WhileEditingTheFrameFillsTheCanvas()
    {
        var state = JumpState();
        state.FrameIndex = 1;

        Assert.Equal(
            expected: new FitFrameView().Execute(Canvas, state.Frames[1].Region),
            actual: _choose.Execute(Canvas, state)
        );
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
        Assert.Equal(expected: first.Scale, actual: view.Scale);
        Assert.Equal(expected: first.ScreenX(0 + 16), actual: view.ScreenX(frame.Region.X + frame.Origin.X));
        Assert.Equal(expected: first.ScreenY(96 + 46), actual: view.ScreenY(frame.Region.Y + frame.Origin.Y));
    }

    [Fact]
    public void WhileAnimatingTheFirstFrameIsFittedAsUsual()
    {
        var state = JumpState();
        state.Animating = true;

        Assert.Equal(
            expected: new FitFrameView().Execute(Canvas, state.Frames[0].Region),
            actual: _choose.Execute(Canvas, state)
        );
    }
}
