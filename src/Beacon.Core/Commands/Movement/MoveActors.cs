using Beacon.Core.Models.Actors;

namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the physics of every actor by one fixed step.</summary>
public sealed class MoveActors(Player player, DummyTestNPC npc, MoveBody moveBody)
{
    public void Execute()
    {
        moveBody.Execute(player);
        moveBody.Execute(npc);
    }
}
