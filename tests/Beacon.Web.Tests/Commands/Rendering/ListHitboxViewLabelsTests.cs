namespace Beacon.Web.Tests.Commands.Rendering;

public class ListHitboxViewLabelsTests
{
    private readonly DiagnosticsState _diagnostics = new() { ShowHitboxes = true };
    private readonly Orc _orc = new() { Position = { X = 200, Y = 50 }, Stamina = 25, StaminaLimit = 60 };

    private IReadOnlyList<(string Text, PixelPoint Anchor)> List() => new ListHitboxViewLabels(_diagnostics, _orc).Execute();

    [Fact]
    public void ShowsTheOrcsCurrentStaminaAndLimitJustAboveItsBox()
    {
        Assert.Equal(
            expected: [("25/60", new PixelPoint(X: _orc.BoxCentreX, Y: _orc.BoxTop - ListHitboxViewLabels.Gap))],
            actual: List()
        );
    }

    [Fact]
    public void ListsNothingWhileTheViewIsOff()
    {
        _diagnostics.ShowHitboxes = false;

        Assert.Empty(List());
    }
}
