namespace Beacon.Web.Tests.Commands.Input;

public class ReadMovementKeysTests
{
    private readonly InputState _input = new();

    private void Frame(KeyboardKey[] held, params KeyboardKey[] pressed) =>
        new ReadMovementKeys(_input).Execute(isDown: held.Contains, isPressed: pressed.Contains);

    [Fact]
    public void CopiesTheHeldKeys()
    {
        Frame([KeyboardKey.Left, KeyboardKey.S]);
        Assert.Equal(expected: (true, false, true), actual: (_input.LeftHeld, _input.RightHeld, _input.JumpHeld));

        Frame([KeyboardKey.Right]);
        Assert.Equal(expected: (false, true, false), actual: (_input.LeftHeld, _input.RightHeld, _input.JumpHeld));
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
        Frame([KeyboardKey.S], KeyboardKey.S);
        Frame([]);

        Assert.True(_input.JumpPressed);
    }

    [Fact]
    public void SpaceDoesNotJump()
    {
        Frame([KeyboardKey.Space], KeyboardKey.Space);

        Assert.False(_input.JumpHeld || _input.JumpPressed);
    }

    [Fact]
    public void AnAttackPressStaysPendingUntilAStepConsumesIt()
    {
        Frame([KeyboardKey.A], KeyboardKey.A);
        Frame([]);

        Assert.True(_input.AttackPressed);
    }

    [Fact]
    public void TheAttackKeyIsHeldOnlyWhileItIsDown()
    {
        Frame([KeyboardKey.A]);
        Assert.True(_input.AttackHeld);

        Frame([]);
        Assert.False(_input.AttackHeld);
    }
}
