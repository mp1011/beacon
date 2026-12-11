namespace Beacon.Web.Tests.Commands.Input;

public class ToggleHitboxViewFromKeysTests
{
    private readonly DiagnosticsState _diagnostics = new();

    private void Frame(KeyboardKey[] held, params KeyboardKey[] pressed) =>
        new ToggleHitboxViewFromKeys(_diagnostics).Execute(isDown: held.Contains, isPressed: pressed.Contains);

    [Fact]
    public void PressingHWhileHoldingRightAltTurnsTheViewOnThenOff()
    {
        Frame([KeyboardKey.RightAlt, KeyboardKey.H], KeyboardKey.H);
        Assert.True(_diagnostics.ShowHitboxes);

        // Holding both keys does not toggle again; only a fresh press of H does.
        Frame([KeyboardKey.RightAlt, KeyboardKey.H]);
        Assert.True(_diagnostics.ShowHitboxes);

        Frame([KeyboardKey.RightAlt, KeyboardKey.H], KeyboardKey.H);
        Assert.False(_diagnostics.ShowHitboxes);
    }

    [Fact]
    public void RightAltReportedAsLeftAltAlsoToggles()
    {
        // Emscripten's GLFW maps both Alt keys to LeftAlt, so in the browser Right Alt + H arrives as this.
        Frame([KeyboardKey.LeftAlt, KeyboardKey.H], KeyboardKey.H);

        Assert.True(_diagnostics.ShowHitboxes);
    }

    [Fact]
    public void HAloneOrAltAloneDoesNothing()
    {
        Frame([KeyboardKey.H], KeyboardKey.H);
        Frame([KeyboardKey.RightAlt], KeyboardKey.RightAlt);
        Frame([KeyboardKey.LeftAlt], KeyboardKey.LeftAlt);

        Assert.False(_diagnostics.ShowHitboxes);
    }
}
