namespace Beacon.Core.Tests.Models.Input;

public class InputStateTests
{
    [Theory]
    [InlineData(false, true, 1)]
    [InlineData(true, false, -1)]
    [InlineData(false, false, 0)]
    [InlineData(true, true, 0)]
    public void TheWalkDirectionComesFromTheHeldKeys(bool left, bool right, int direction) =>
        Assert.Equal(expected: direction, actual: new InputState { LeftHeld = left, RightHeld = right }.WalkDirection);
}
