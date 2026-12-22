namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Sets how far a Dark Level's band reaches, in tiles, and marks the bands and the document unsaved. The distance is held
/// a whole tile clear of the neighbouring bands' bounds and the kill distance, so the bands always stay valid (see
/// <see cref="ParseDarkLevelBands"/>). A level with no bound, or no room to move, does nothing.
/// </summary>
public sealed class SetDarkBandBound(DarkLevelBands darkLevelBands)
{
    public void Execute(EditorState state, int level, int distance)
    {
        var bands = darkLevelBands.Bands;
        if (level < 0 || level >= bands.Count || bands[level].UpToDistance is not { } current)
        {
            return;
        }

        var below = level == 0 ? darkLevelBands.KillDistance ?? 0 : bands[level - 1].UpToDistance ?? 0;
        var above = level + 1 < bands.Count ? bands[level + 1].UpToDistance : null;
        var lowest = (int)MathF.Floor(below) + 1;
        var highest = above is { } next ? (int)MathF.Ceiling(next) - 1 : int.MaxValue;
        if (lowest > highest)
        {
            return;
        }

        var bound = Math.Clamp(value: distance, min: lowest, max: highest);
        if (bound == current)
        {
            return;
        }

        bands[level] = bands[level] with { UpToDistance = bound };
        state.DarkBandsEdited = true;
        state.Dirty = true;
    }
}
