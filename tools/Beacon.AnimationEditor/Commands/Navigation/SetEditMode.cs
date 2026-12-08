namespace Beacon.AnimationEditor.Commands.Navigation;

/// <summary>Chooses what the mouse edits. Choosing a mode stops the animation.</summary>
public sealed class SetEditMode
{
    public void Execute(EditorState state, EditMode mode)
    {
        state.Mode = mode;
        state.Animating = false;
        state.Drag = null;
    }
}
