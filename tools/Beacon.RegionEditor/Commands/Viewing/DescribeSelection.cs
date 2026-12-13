namespace Beacon.RegionEditor.Commands.Viewing;

/// <summary>The status line: the rectangle being created or selected, and whether there are unsaved changes.</summary>
public sealed class DescribeSelection
{
    public string Execute(EditorState state)
    {
        var text = state.NewRect is { } created
            ? $"new region: {Describe(created)}"
            : state.Selected is { } selected
                ? $"{selected.Name}: {Describe(selected.Rect)}"
                : "Drag on empty space to add a region";
        return state.Dirty ? $"{text}   (unsaved)" : text;
    }

    private static string Describe(PixelRect rect) => $"x {rect.X}, y {rect.Y}, {rect.Width} x {rect.Height}";
}
