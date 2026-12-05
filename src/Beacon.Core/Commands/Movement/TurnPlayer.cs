namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Faces the player the way the held keys point, at once, even while they are still sliding the other way. With no
/// direction held the facing is kept. The box stays where it is, so a turn cannot push it into a wall; the position
/// moves instead if the box is off-centre.
/// </summary>
public sealed class TurnPlayer(Player player, InputState input)
{
    public void Execute()
    {
        if (input.WalkDirection == 0)
        {
            return;
        }

        var boxLeft = player.BoxLeft;
        player.FacingLeft = input.WalkDirection < 0;
        player.BoxLeft = boxLeft;
    }
}
