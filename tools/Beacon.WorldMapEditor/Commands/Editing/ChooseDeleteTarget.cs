namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// What the Delete key acts on: what a focused list holds, else what the mode places on the map. So in Beacons and Object
/// Placement modes only the region list can delete a region.
/// </summary>
public sealed class ChooseDeleteTarget
{
    public DeleteTarget Execute(EditorMode mode, bool regionListFocused, bool beaconListFocused) =>
        (regionListFocused, beaconListFocused, mode) switch
        {
            (true, _, _) => DeleteTarget.Region,
            (_, true, _) => DeleteTarget.Beacon,
            (_, _, EditorMode.Beacons) => DeleteTarget.Beacon,
            (_, _, EditorMode.ObjectPlacement) => DeleteTarget.Enemy,
            _ => DeleteTarget.Region,
        };
}
