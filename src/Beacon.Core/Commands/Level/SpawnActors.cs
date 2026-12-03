namespace Beacon.Core.Commands.Level;

/// <summary>Places every actor on its spawn tile and restarts the NPC's jump timer.</summary>
public sealed class SpawnActors(TileMap tileMap, Player player, DummyTestNPC npc, PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(player, tileMap.Spawn);
        placeOnTile.Execute(npc, tileMap.NpcSpawn);
        npc.StepsUntilJump = DummyTestNPC.JumpIntervalSteps;
    }
}
