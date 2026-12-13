namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>Removes the current frame's damage or weakspot hitbox, in the mode that edits it.</summary>
public sealed class RemoveOptionalHitbox
{
    public void Execute(EditorState state)
    {
        var frames = state.Frames;
        if (!state.Mode.EditsOptionalHitbox()
            || frames.Count == 0
            || frames[state.FrameIndex].OptionalHitbox(state.Mode) is null)
        {
            return;
        }

        frames[state.FrameIndex] = frames[state.FrameIndex].WithOptionalHitbox(state.Mode, box: null);
        state.Drag = null;
        state.Dirty = true;
    }
}
