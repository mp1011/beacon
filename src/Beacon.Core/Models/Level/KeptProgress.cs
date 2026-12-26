namespace Beacon.Core.Models.Level;

/// <summary>
/// What the player keeps when the world is replaced under them: where they were, which Beacons were lit and how many Light
/// Charges they had. Taken together, so that a Beacon lit afterwards does not cost a charge once it is put back to unlit.
/// </summary>
public sealed record KeptProgress(
    PixelPoint Position,
    IReadOnlyDictionary<TileCoordinate, bool> LitByTile,
    int LightCharges)
{
    public static KeptProgress Of(Player player, TileMap tileMap, PlayerVitals vitals) => new(
        Position: new PixelPoint(X: player.Position.X, Y: player.Position.Y),
        LitByTile: tileMap.Beacons.ToDictionary(
            keySelector: beacon => beacon.Tile,
            elementSelector: beacon => beacon.Active
        ),
        LightCharges: vitals.LightCharges
    );

    /// <summary>
    /// Puts the player back, even inside solid tiles, and each Beacon on a tile that had one back to lit or unlit as it
    /// was. A Beacon on any other tile is left as it is.
    /// </summary>
    public void RestoreTo(Player player, TileMap tileMap, PlayerVitals vitals)
    {
        vitals.LightCharges = LightCharges;
        player.Position.X = Position.X;
        player.Position.Y = Position.Y;
        foreach (var beacon in tileMap.Beacons)
        {
            if (LitByTile.TryGetValue(key: beacon.Tile, value: out var lit))
            {
                beacon.Active = lit;
            }
        }
    }
}
