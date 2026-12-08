namespace Beacon.AnimationEditor.Commands.Navigation;

/// <summary>Switches to an animation, on its first frame.</summary>
public sealed class SelectAnimation
{
    public void Execute(EditorState state, string animationName)
    {
        state.AnimationName = animationName;
        state.FrameIndex = 0;
        state.Drag = null;
    }
}
