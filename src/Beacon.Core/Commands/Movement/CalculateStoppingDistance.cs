namespace Beacon.Core.Commands.Movement;

/// <summary>
/// How far, in whole pixels (rounded up), a walker travels from the step it moves at <c>speed</c> subpixels per step
/// until it stands still, slowing by <c>deceleration</c> subpixels each step after that one. That step's own travel is
/// included.
/// </summary>
public sealed class CalculateStoppingDistance
{
    public int Execute(int speed, int deceleration)
    {
        var magnitude = (long)Math.Abs(speed);
        var slowingSteps = magnitude / deceleration;
        var subpixels = (slowingSteps + 1) * magnitude - deceleration * slowingSteps * (slowingSteps + 1) / 2;
        return (int)((subpixels + IMovable.SubpixelsPerPixel - 1) / IMovable.SubpixelsPerPixel);
    }
}
