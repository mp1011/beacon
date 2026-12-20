namespace Beacon.Web.Commands.Rendering;

/// <summary>While an enemy test map is loaded, draws its help text along the bottom of the screen. Needs no camera.</summary>
public sealed class DrawEnemyTestHelp(EnemyTestState state)
{
    private const int FontSize = 10;
    private const string Text = "Right Alt + R: restart";

    public void Execute()
    {
        if (state.Name is not { } name)
        {
            return;
        }

        var text = $"{name} test - {Text}";
        var left = (Camera.ViewWidth - Raylib.MeasureText(text, FontSize)) / 2;
        var top = Camera.ViewHeight - FontSize - 2;
        Raylib.DrawText(text, posX: left + 1, posY: top + 1, FontSize, Color.Black);
        Raylib.DrawText(text, posX: left, posY: top, FontSize, Color.White);
    }
}
