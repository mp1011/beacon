namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>Finishes the drag in progress, keeping what it changed.</summary>
public sealed class EndDrag
{
    public void Execute(EditorState state) => state.Drag = null;
}
