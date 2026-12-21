namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a walker's horizontal velocity one fixed step toward walking in a direction (-1 left, 1 right) at its
/// <see cref="IWalker.WalkSpeed"/>, or toward standing still for 0, by at most <c>acceleration</c> subpixels per step.
/// A walker going against the direction slows to a stop first, so its speed passes through zero rather than jumping
/// from one direction to the other. A speed above the target (the Dark Level slowed it) is brought down at the same rate.
/// </summary>
public sealed class AccelerateWalk
{
    public void Execute(IWalker walker, int direction, int acceleration)
    {
        var velocity = walker.Velocity.X;
        var braking = velocity != 0 && Math.Sign(velocity) != direction;
        var target = braking ? 0 : direction * walker.WalkSpeed;
        walker.Velocity.X = velocity + Math.Clamp(value: target - velocity, min: -acceleration, max: acceleration);
    }
}
