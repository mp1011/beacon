namespace Beacon.SpriteStabilizer.Commands.Rebuild;

/// <summary>Every frame of a loaded animation made from its recipe, or null when it has none. Writes nothing.</summary>
public sealed class RebuildFromRecipe(LoadRecipe loadRecipe, RebuildFrame rebuildFrame, FindHoles findHoles)
{
    public RebuiltAnimation? Execute(LoadedAnimation loaded)
    {
        if (loadRecipe.Execute(loaded) is not { } recipe)
        {
            return null;
        }

        var frames = Enumerable.Range(start: 0, loaded.Generated.Count)
            .Select(frame => rebuildFrame.Execute(loaded.Generated, recipe, frame))
            .ToList();
        return new RebuiltAnimation(
            recipe,
            frames,
            Holes: [.. frames.Select((frame, index) => findHoles.Execute(loaded.Generated[index], rebuilt: frame))]
        );
    }
}
