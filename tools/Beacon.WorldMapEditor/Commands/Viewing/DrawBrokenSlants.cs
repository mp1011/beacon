namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>Outlines the slanted tiles whose line breaks off (<see cref="EditorState.BrokenSlants"/>), large enough to see at any zoom.</summary>
public sealed class DrawBrokenSlants
{
    public static readonly Color MarkColor = Color.Red;
    private const int SmallestMark = 8;

    public void Execute(Graphics graphics, EditorState state, WorldView view)
    {
        using var pen = new Pen(MarkColor, width: 2);
        foreach (var tile in state.BrokenSlants)
        {
            var size = (float)Math.Max(view.Scale, SmallestMark);
            graphics.DrawRectangle(
                pen,
                x: (float)view.ScreenX(tile.X + 0.5) - size / 2,
                y: (float)view.ScreenY(tile.Y + 0.5) - size / 2,
                width: size,
                height: size
            );
        }
    }
}
