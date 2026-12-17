namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Chooses which layers Tiles mode shows. A view setting: it never modifies the document.</summary>
public sealed class SetLayerVisibility
{
    public void Execute(EditorState state, LayerVisibility visibility) => state.LayerVisibility = visibility;
}
