namespace Beacon.AnimationEditor.Commands.Navigation;

/// <summary>Moves by <c>delta</c> frames, wrapping at either end. A drag in progress ends.</summary>
public sealed class StepFrame
{
    public void Execute(EditorState state, int delta)
    {
        var count = state.Frames.Count;
        if (count == 0)
        {
            return;
        }

        state.FrameIndex = ((state.FrameIndex + delta) % count + count) % count;
        state.Drag = null;
    }
}
