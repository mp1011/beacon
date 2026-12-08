namespace Beacon.Core.Commands.Movement;

/// <summary>Starts any pending jump, then shortens one whose key is up.</summary>
public sealed class ApplyPlayerJump(StartPlayerJump startPlayerJump, CutPlayerJump cutPlayerJump)
{
    public void Execute()
    {
        startPlayerJump.Execute();
        cutPlayerJump.Execute();
    }
}
