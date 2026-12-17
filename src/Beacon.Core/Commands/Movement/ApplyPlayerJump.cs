namespace Beacon.Core.Commands.Movement;

/// <summary>Drops through a platform, or else starts any pending jump, then shortens one whose key is up.</summary>
public sealed class ApplyPlayerJump(
    DropThroughPlatform dropThroughPlatform,
    StartPlayerJump startPlayerJump,
    CutPlayerJump cutPlayerJump)
{
    public void Execute()
    {
        dropThroughPlatform.Execute();
        startPlayerJump.Execute();
        cutPlayerJump.Execute();
    }
}
