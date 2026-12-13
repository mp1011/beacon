namespace Beacon.Core.Commands.View;

/// <summary>Divides the screen's place in the window into the HUD panel on top and the world view below it.</summary>
public sealed class SplitScreen
{
    public ScreenPlacement Execute(ViewPlacement screen)
    {
        var hudHeight = screen.Height * ScreenLayout.HudHeight / ScreenLayout.Height;
        return new ScreenPlacement(
            Hud: new PixelRect(X: screen.OffsetX, Y: screen.OffsetY, screen.Width, Height: hudHeight),
            World: new PixelRect(
                X: screen.OffsetX,
                Y: screen.OffsetY + hudHeight,
                screen.Width,
                Height: screen.Height - hudHeight
            )
        );
    }
}
