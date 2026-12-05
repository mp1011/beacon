namespace Beacon.Web.Tests.Commands.Input;

public class ToggleHitboxViewFromKeysTests
{
    private readonly DiagnosticsState _diagnostics = new();

    private void Frame(KeyboardKey[] held, params KeyboardKey[] pressed) =>
        new ToggleHitboxViewFromKeys(_diagnostics).Execute(held.Contains, pressed.Contains);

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
    public void HAloneOrWithLeftAltDoesNothing()
    {
        Frame([KeyboardKey.H], KeyboardKey.H);
        Frame([KeyboardKey.LeftAlt, KeyboardKey.H], KeyboardKey.H);
        Frame([KeyboardKey.RightAlt], KeyboardKey.RightAlt);

        Assert.False(_diagnostics.ShowHitboxes);
    }
}
