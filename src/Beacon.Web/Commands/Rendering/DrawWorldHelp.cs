namespace Beacon.Web.Commands.Rendering;

/// <summary>While the world is loaded, draws its help lines (see <see cref="ListWorldHelpLines"/>) up from the bottom of the screen. Needs no camera.</summary>
public sealed class DrawWorldHelp(ListWorldHelpLines listWorldHelpLines)
{
    private const int FontSize = 10;
    private const int Margin = 4;

    /// <summary>Keeps the text above the page's status line, which lies over the bottom of the window.</summary>
    private const int BottomMargin = 8;

    public void Execute()
    {
        var lines = listWorldHelpLines.Execute(
            measure: text => Raylib.MeasureText(text: text, FontSize),
            maxWidth: Camera.ViewWidth - 2 * Margin
        );
        var top = Camera.ViewHeight - lines.Count * FontSize - BottomMargin;
        foreach (var line in lines)
        {
            var left = (Camera.ViewWidth - Raylib.MeasureText(text: line, FontSize)) / 2;
            Raylib.DrawText(text: line, posX: left + 1, posY: top + 1, FontSize, Color.Black);
            Raylib.DrawText(text: line, posX: left, posY: top, FontSize, Color.White);
            top += FontSize;
        }
    }
}
