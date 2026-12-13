namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world and the HUD to their render targets, then scales both to the window with letterboxing.</summary>
public sealed class DrawFrame(DrawWorld drawWorld, DrawHud drawHud, DrawToWindow drawToWindow)
{
    public void Execute()
    {
        drawWorld.Execute();
        drawHud.Execute();
        drawToWindow.Execute();
    }
}
