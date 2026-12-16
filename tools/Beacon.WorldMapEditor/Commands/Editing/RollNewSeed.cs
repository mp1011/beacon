namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Takes a new seed from the random source and regenerates the world.</summary>
public sealed class RollNewSeed(GenerateWorld generateWorld, Random random)
{
    public void Execute(EditorState state)
    {
        if (state.Settings is not { } settings)
        {
            return;
        }

        // Whatever was typed into the seed field is replaced.
        state.Rejected.Remove("seed");
        generateWorld.Execute(state, settings: settings with { Seed = random.Next() });
        state.Dirty = true;
    }
}
