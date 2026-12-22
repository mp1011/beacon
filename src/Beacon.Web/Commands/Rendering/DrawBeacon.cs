namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws every Beacon's parts 1:1, unshaded: a Beacon is a light. Needs an active camera.</summary>
public sealed class DrawBeacon(TileMap tileMap, DrawSpriteParts drawSpriteParts)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            drawSpriteParts.Execute(beacon);
        }
    }
}
