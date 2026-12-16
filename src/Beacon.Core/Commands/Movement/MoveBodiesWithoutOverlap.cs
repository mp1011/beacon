namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Advances bodies' physics by one fixed step without letting the first one's box overlap any other's, unless one of the pair does not collide with actors.
/// The others are not separated from each other: orcs may overlap one another and only the player is kept out of them.
/// </summary>
public sealed class MoveBodiesWithoutOverlap(MoveBody moveBody, SeparateBodies separateBodies)
{
    public void Execute(ICollidable first, IReadOnlyList<ICollidable> others)
    {
        var firstBefore = Box(first);
        var othersBefore = others.Select(Box).ToList();
        moveBody.Execute(first);
        foreach (var other in others)
        {
            moveBody.Execute(other);
        }

        for (var i = 0; i < others.Count; i++)
        {
            if (first.CollidesWithActors && others[i].CollidesWithActors)
            {
                separateBodies.Execute(first, firstBefore, second: others[i], secondBefore: othersBefore[i]);
            }
        }
    }

    private static PixelRect Box(IBounded body) => new(X: body.BoxLeft, Y: body.BoxTop, body.Width, body.Height);
}
