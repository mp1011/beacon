namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Turns auto tiles on or off for Tiles mode. A tool setting: it never modifies the document.</summary>
public sealed class SetAutoTiles
{
    public void Execute(EditorState state, bool enabled) => state.AutoTiles = enabled;
}
