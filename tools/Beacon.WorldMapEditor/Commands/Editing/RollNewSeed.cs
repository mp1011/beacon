namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Takes a new seed from the random source and regenerates the world, asking first when there are drawn tiles to lose.
/// </summary>
public sealed class RollNewSeed(GenerateWorld generateWorld, Random random)
{
    public void Execute(EditorState state, Func<bool> confirmErase)
    {
        if (state.Settings is not { } settings || (state.Painted.Count > 0 && !confirmErase()))
        {
            return;
        }

        // Whatever was typed into the seed field is replaced.
        state.Rejected.Remove("seed");
        generateWorld.Execute(state, settings: settings with { Seed = random.Next() });
        state.Dirty = true;
    }
}
