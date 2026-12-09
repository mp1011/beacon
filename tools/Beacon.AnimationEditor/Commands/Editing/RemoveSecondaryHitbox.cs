namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>Removes the current frame's secondary hitbox, in the mode that edits it.</summary>
public sealed class RemoveSecondaryHitbox
{
    public void Execute(EditorState state)
    {
        var frames = state.Frames;
        if (state.Mode != EditMode.SecondaryHitbox || frames.Count == 0 || frames[state.FrameIndex].SecondaryHitbox is null)
        {
            return;
        }

        frames[state.FrameIndex] = frames[state.FrameIndex] with { SecondaryHitbox = null };
        state.Drag = null;
        state.Dirty = true;
    }
}
