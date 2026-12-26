namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves a body one pixel sideways (-1 left, 1 right), ignoring what blocks it, and up or down with a slanted floor: a
/// body whose origin would go under the line is lifted onto it, and a grounded one is kept on it going down.
/// </summary>
public sealed class StepAlongFloor(FindFloorSurface findFloorSurface)
{
    public void Execute(ICollidable body, int direction, bool grounded)
    {
        var bottom = body.BoxBottom;
        var before = findFloorSurface.Execute(x: body.Position.X, bottom);
        body.Position.X += direction;
        if (findFloorSurface.Execute(x: body.Position.X, bottom) is not { } after)
        {
            return;
        }

        // Positive when the floor is higher. A line changes by at most one pixel per column, so more is another floor.
        var rise = bottom - after.Y;
        var wasAbove = before is { } floor ? bottom <= floor.Y : grounded;
        var lifted = rise == 1 && after.Shape.Type.IsSlantedFloor && wasAbove;
        var lowered = rise == -1 && grounded && bottom == before?.Y
            && (after.Shape.Type.IsSlantedFloor || before.Value.Shape.Type.IsSlantedFloor);
        if (lifted || lowered)
        {
            body.Position.Y -= rise;
        }
    }
}
