namespace Beacon.Core.Commands.Level;

/// <summary>Places every actor on its spawn tile, resets the jump allowances the player carries and refills the orc's stamina.</summary>
public sealed class SpawnActors(TileMap tileMap, Player player, Orc orc, PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(body: player, tileMap.Spawn);
        placeOnTile.Execute(body: orc, tileMap.NpcSpawn);
        player.CoyoteStepsLeft = 0;
        player.JumpBufferStepsLeft = 0;
        orc.Stamina = orc.MaxStamina;
        orc.StaminaRecoveryProgress = 0;
    }
}
