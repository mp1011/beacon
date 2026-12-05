namespace Beacon.Core.Commands.Level;

/// <summary>Places every actor on its spawn tile, and resets the jump timers they carry.</summary>
public sealed class SpawnActors(TileMap tileMap, Player player, DummyTestNPC npc, PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(player, tileMap.Spawn);
        placeOnTile.Execute(npc, tileMap.NpcSpawn);
        player.CoyoteStepsLeft = 0;
        player.JumpBufferStepsLeft = 0;
        npc.StepsUntilJump = DummyTestNPC.JumpIntervalSteps;
    }
}
