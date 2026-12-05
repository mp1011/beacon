namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Faces the player the way they are walking, keeping the current facing when they are not. The box stays where it is,
/// so a turn cannot push it into a wall; the position moves instead if the box is off-centre.
/// </summary>
public sealed class TurnPlayer(Player player)
{
    public void Execute()
    {
        if (player.Velocity.X == 0)
        {
            return;
        }

        var boxLeft = player.BoxLeft;
        player.FacingLeft = player.Velocity.X < 0;
        player.BoxLeft = boxLeft;
    }
}
