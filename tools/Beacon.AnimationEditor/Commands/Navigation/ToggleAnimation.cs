namespace Beacon.AnimationEditor.Commands.Navigation;

/// <summary>Starts or stops cycling through the frames. Starting it turns editing off (mode None).</summary>
public sealed class ToggleAnimation
{
    public void Execute(EditorState state)
    {
        state.Animating = !state.Animating;
        if (state.Animating)
        {
            state.Mode = EditMode.None;
            state.Drag = null;
        }
    }
}
