namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>
/// A drag in progress: what it changes, the frame as it was when the drag began, where the mouse went down (in sheet
/// pixels, unrounded) and the view, which stays fixed until the drag ends so the edge stays under the mouse.
/// </summary>
public sealed record DragState(DragHandle Handle, SpriteFrame StartFrame, double StartX, double StartY, FrameView View);
