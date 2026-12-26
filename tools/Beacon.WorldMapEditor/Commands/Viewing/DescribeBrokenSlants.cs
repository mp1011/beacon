namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The warning for slanted tiles whose line breaks off, which stop the world being saved, or nothing for none.</summary>
public sealed class DescribeBrokenSlants
{
    public string Execute(IReadOnlyList<TileCoordinate> broken) => broken switch
    {
        [] => "",
        [var only] => $"The slanted tile at ({only.X}, {only.Y}) breaks off partway up a side. Join it to a slope at the same height to save.",
        [var first, ..] =>
            $"{broken.Count} slanted tiles break off partway up a side, one at ({first.X}, {first.Y}). " +
            "Join them to slopes at the same height to save.",
    };
}
