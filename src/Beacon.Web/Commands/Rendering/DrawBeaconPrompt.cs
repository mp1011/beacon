namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// While the player can light a Beacon (see <see cref="BeaconLighting.Target"/>), draws "Hold A to light" above it with a
/// progress bar for the hold. Drawn after the actors so it stays readable. Needs an active camera.
/// </summary>
public sealed class DrawBeaconPrompt(BeaconLighting lighting)
{
    /// <summary>raylib's default font is 10 px tall at its smallest size.</summary>
    private const int FontSize = 10;

    private const string Text = "Hold A to light";
    private const int BarWidth = 40;
    private const int BarHeight = 4;
    private const int Gap = 3;

    public void Execute()
    {
        if (lighting.Target is not { } beacon)
        {
            return;
        }

        var centreX = beacon.BoxCentreX;
        var barTop = beacon.BoxTop - Gap - BarHeight;
        var left = centreX - Raylib.MeasureText(Text, FontSize) / 2;
        var top = barTop - Gap - FontSize;
        Raylib.DrawText(Text, posX: left + 1, posY: top + 1, FontSize, Color.Black);
        Raylib.DrawText(Text, posX: left, posY: top, FontSize, Color.White);

        var barLeft = centreX - BarWidth / 2;
        Raylib.DrawRectangle(posX: barLeft, posY: barTop, BarWidth, BarHeight, Color.Black);
        Raylib.DrawRectangle(
            posX: barLeft,
            posY: barTop,
            width: (int)(BarWidth * lighting.Progress),
            BarHeight,
            Color.SkyBlue
        );
        Raylib.DrawRectangleLines(posX: barLeft, posY: barTop, BarWidth, BarHeight, Color.White);
    }
}
