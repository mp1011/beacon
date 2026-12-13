namespace Beacon.RegionEditor.Models.Editing;

/// <summary>
/// A drag in progress: what it changes, the selected region's rectangle when it began (unused for a new region), where
/// the mouse went down (in sheet pixels, unrounded) and the view, which stays fixed until the drag ends.
/// </summary>
public sealed record DragState(DragHandle Handle, PixelRect StartRect, double StartX, double StartY, SheetView View);
