namespace Beacon.Web.Tests.Commands.Input;

public class ReadMovementKeysTests
{
    private readonly InputState _input = new();

    private void Frame(KeyboardKey[] held, params KeyboardKey[] pressed) =>
        new ReadMovementKeys(_input).Execute(held.Contains, pressed.Contains);

    [Fact]
    public void CopiesTheHeldKeys()
    {
        Frame([KeyboardKey.Left, KeyboardKey.Space]);
        Assert.Equal((true, false, true), (_input.LeftHeld, _input.RightHeld, _input.JumpHeld));

        Frame([KeyboardKey.Right]);
        Assert.Equal((false, true, false), (_input.LeftHeld, _input.RightHeld, _input.JumpHeld));
    }

    [Fact]
    public void TheDownKeyIsHeldOnlyWhileItIsDown()
    {
        Frame([KeyboardKey.Down]);
        Assert.True(_input.DownHeld);

        Frame([]);
        Assert.False(_input.DownHeld);
    }

    [Fact]
    public void AJumpPressStaysPendingUntilAStepConsumesIt()
    {
        Frame([KeyboardKey.Space], KeyboardKey.Space);
        Frame([]);

        Assert.True(_input.JumpPressed);
    }

    [Fact]
    public void AnAttackPressStaysPendingUntilAStepConsumesIt()
    {
        Frame([KeyboardKey.A], KeyboardKey.A);
        Frame([]);

        Assert.True(_input.AttackPressed);
    }
}
