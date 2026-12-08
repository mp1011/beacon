namespace Beacon.AnimationEditor.Tests.Commands.Viewing;

public class FitFrameViewTests
{
    private readonly FitFrameView _fit = new();

    [Fact]
    public void UsesTheLargestWholeScaleThatFitsWithAMarginAndCentres()
    {
        // 32 px of margin a side leaves 336x536: the region fits 11x (352 wide is too much), so 10x: 320x480.
        var view = _fit.Execute(new Size(400, 600), new PixelRect(32, 48, 32, 48));

        Assert.Equal(10, view.Scale);
        Assert.Equal(40, view.ScreenX(32));
        Assert.Equal(60, view.ScreenY(48));
    }

    [Fact]
    public void NeverScalesBelowOne() =>
        Assert.Equal(1, _fit.Execute(new Size(10, 10), new PixelRect(0, 0, 32, 48)).Scale);
}
