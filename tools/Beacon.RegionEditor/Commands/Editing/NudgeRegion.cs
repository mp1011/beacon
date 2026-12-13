namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>
/// Steps the selected region: moves it, or resizes it from its right and bottom edges, staying inside the image and at
/// least 1 px each way.
/// </summary>
public sealed class NudgeRegion
{
    public void Execute(EditorState state, int dx, int dy, bool resize)
    {
        if (state.Selected is not { } selected || state.Drag is not null)
        {
            return;
        }

        var rect = selected.Rect;
        var image = state.ImageSize;
        var nudged = resize
            ? rect with
            {
                Width = Math.Max(1, Math.Min(rect.Width + dx, image.Width - rect.X)),
                Height = Math.Max(1, Math.Min(rect.Height + dy, image.Height - rect.Y)),
            }
            : rect with
            {
                X = Math.Clamp(value: rect.X + dx, min: 0, max: Math.Max(0, image.Width - rect.Width)),
                Y = Math.Clamp(value: rect.Y + dy, min: 0, max: Math.Max(0, image.Height - rect.Height)),
            };

        if (nudged != rect)
        {
            state.Document.Regions[state.SelectedIndex] = selected with { Rect = nudged };
            state.Dirty = true;
        }
    }
}
