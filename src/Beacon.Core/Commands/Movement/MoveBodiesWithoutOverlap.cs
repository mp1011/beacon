namespace Beacon.Core.Commands.Movement;

/// <summary>Advances two bodies' physics by one fixed step without letting their boxes overlap, unless one of them does not collide with actors.</summary>
public sealed class MoveBodiesWithoutOverlap(MoveBody moveBody, SeparateBodies separateBodies)
{
    public void Execute(ICollidable first, ICollidable second)
    {
        var firstBefore = Box(first);
        var secondBefore = Box(second);
        moveBody.Execute(first);
        moveBody.Execute(second);
        if (first.CollidesWithActors && second.CollidesWithActors)
        {
            separateBodies.Execute(first, firstBefore, second, secondBefore);
        }
    }

    private static PixelRect Box(IBounded body) => new(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);
}
