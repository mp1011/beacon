using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Commands.Movement;

/// <summary>One fixed step of the NPC's behavior: walk toward the player, and jump on a fixed interval.</summary>
public sealed class DriveDummyTestNPC(DummyTestNPC npc, Player player, StartJump startJump)
{
    public void Execute()
    {
        var offset = player.Position.X + player.Width / 2 - (npc.Position.X + npc.Width / 2);
        npc.Walk(Math.Sign(offset));

        npc.StepsUntilJump--;
        if (npc.StepsUntilJump <= 0)
        {
            startJump.Execute(npc);
            npc.StepsUntilJump = DummyTestNPC.JumpIntervalSteps;
        }
    }
}
