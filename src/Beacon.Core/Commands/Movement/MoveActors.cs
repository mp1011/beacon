namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the physics of every actor by one fixed step.</summary>
public sealed class MoveActors(Player player, Orc orc, DriveOrc driveOrc, MoveBody moveBody)
{
    public void Execute()
    {
        driveOrc.Execute();
        moveBody.Execute(player);
        moveBody.Execute(orc);
    }
}
