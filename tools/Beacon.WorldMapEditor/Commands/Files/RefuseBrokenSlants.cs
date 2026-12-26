namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>Throws <see cref="FormatException"/> when a slanted tile's line breaks off, as the game would not load the world.</summary>
public sealed class RefuseBrokenSlants(FindBrokenWorldSlants findBroken, DescribeBrokenSlants describe)
{
    public void Execute(EditorState state)
    {
        if (describe.Execute(findBroken.Execute(state)) is { Length: > 0 } problem)
        {
            throw new FormatException(problem);
        }
    }
}
