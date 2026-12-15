namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Aims a seeker above the player and to its own side of them: <see cref="ITargetSeeker.ChaseHeight"/> above their
/// position, and as far sideways as it already is, up to <see cref="ITargetSeeker.ChaseReach"/>.
/// </summary>
public sealed class TargetBesidePlayer(Player player)
{
    public void Execute(ITargetSeeker seeker)
    {
        var offset = Math.Clamp(
            value: seeker.Position.X - player.Position.X,
            min: -seeker.ChaseReach,
            max: seeker.ChaseReach
        );
        seeker.TargetPosition = new PixelPoint(
            X: player.Position.X + offset,
            Y: player.Position.Y - seeker.ChaseHeight
        );
    }
}
