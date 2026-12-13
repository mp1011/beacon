namespace Beacon.AnimationEditor.Commands.Viewing;

/// <summary>One line naming the frame and its values, for the status bar.</summary>
public sealed class DescribeFrame
{
    public string Execute(EditorState state)
    {
        var frames = state.Frames;
        var text = frames.Count == 0 ? $"{state.AnimationName} (no frames)" : Describe(state.AnimationName, state.FrameIndex, frames);
        return state.Dirty ? $"{text}   (unsaved)" : text;
    }

    private static string Describe(string name, int index, List<SpriteFrame> frames)
    {
        var frame = frames[index];
        var damage = frame.DamageHitbox is { } box ? $"   damage {Numbers(box)}" : "";
        var weakspot = frame.WeakspotHitbox is { } weak ? $"   weakspot {Numbers(weak)}" : "";
        return $"{name} {index + 1}/{frames.Count}   region {Numbers(frame.Region)}   hitbox {Numbers(frame.Hitbox)}{damage}{weakspot}"
            + $"   origin {frame.Origin.X},{frame.Origin.Y}";
    }

    private static string Numbers(PixelRect rect) => $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
}
