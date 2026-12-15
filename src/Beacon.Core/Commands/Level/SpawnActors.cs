namespace Beacon.Core.Commands.Level;

/// <summary>Places every actor on its spawn tile, resets the jump allowances the player carries makes the JawBat's spawn its home and refills the orc's stamina.</summary>
[ExceedsDependencyLimit("It places every actor, and each actor is a separate model.")]
public sealed class SpawnActors(TileMap tileMap, Player player, Orc orc, JawBat jawBat, PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(body: player, tileMap.Spawn);
        placeOnTile.Execute(body: orc, tileMap.NpcSpawn);
        placeOnTile.Execute(body: jawBat, tileMap.JawBatSpawn);
        jawBat.SettleHere();
        player.CoyoteStepsLeft = 0;
        player.JumpBufferStepsLeft = 0;
        orc.Stamina = orc.MaxStamina;
        orc.StaminaRecoveryProgress = 0;
    }
}
