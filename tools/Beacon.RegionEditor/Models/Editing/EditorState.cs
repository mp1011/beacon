namespace Beacon.RegionEditor.Models.Editing;

/// <summary>Everything the editor window shows and changes.</summary>
public sealed class EditorState
{
    public RegionDocument Document { get; set; } = RegionDocument.Empty;

    /// <summary>The sheet image's size in pixels; a region is kept inside it.</summary>
    public Size ImageSize { get; set; }

    /// <summary>Index into the document's regions, or -1 for none.</summary>
    public int SelectedIndex { get; set; } = -1;

    /// <summary>The rectangle being dragged out for a region not yet named.</summary>
    public PixelRect? NewRect { get; set; }

    /// <summary>True when there are changes not yet saved.</summary>
    public bool Dirty { get; set; }

    public DragState? Drag { get; set; }

    public NamedRegion? Selected =>
        SelectedIndex >= 0 && SelectedIndex < Document.Regions.Count ? Document.Regions[SelectedIndex] : null;
}
