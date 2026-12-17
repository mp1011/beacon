namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// How opaque a layer is drawn (1 opaque, 0 hidden) under a <see cref="LayerVisibility"/> and the active layer. A layer is a
/// Secondary Region's name, or null for the Main Layer, which follows the same rule as the others.
/// </summary>
public sealed class ResolveLayerOpacity
{
    public const double Faded = 0.3;

    public double Execute(LayerVisibility visibility, string? activeLayer, string? layer)
    {
        if (layer == activeLayer)
        {
            return 1;
        }

        return visibility switch
        {
            LayerVisibility.ShowOthersFaded => Faded,
            LayerVisibility.ShowActiveOnly => 0,
            _ => 1,
        };
    }
}
