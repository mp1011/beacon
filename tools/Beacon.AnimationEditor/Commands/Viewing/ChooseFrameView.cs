namespace Beacon.AnimationEditor.Commands.Viewing;

/// <summary>
/// The view for the current frame. While editing, the frame's region is fitted to the canvas. While animating, the
/// first frame is fitted and every frame is drawn at that scale with its origin on the first frame's origin, as the
/// game draws them (the origin is the actor's position), so the art moves only as it will in game.
/// </summary>
public sealed class ChooseFrameView(FitFrameView fitFrameView)
{
    public FrameView Execute(Size canvas, EditorState state)
    {
        var frames = state.Frames;
        if (frames.Count == 0)
        {
            return fitFrameView.Execute(canvas, region: default);
        }

        if (!state.Animating)
        {
            return fitFrameView.Execute(canvas, frames[state.FrameIndex].Region);
        }

        var first = frames[0];
        var basis = fitFrameView.Execute(canvas, first.Region);
        var originX = basis.ScreenX(first.Region.X + first.Origin.X);
        var originY = basis.ScreenY(first.Region.Y + first.Origin.Y);
        var frame = frames[state.FrameIndex];
        return new FrameView(
            basis.Scale,
            OriginX: originX - (frame.Region.X + frame.Origin.X) * basis.Scale,
            OriginY: originY - (frame.Region.Y + frame.Origin.Y) * basis.Scale
        );
    }
}
