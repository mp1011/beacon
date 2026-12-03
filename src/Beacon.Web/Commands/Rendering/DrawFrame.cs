namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world to the virtual screen, then scales that to the window with letterboxing.</summary>
public sealed class DrawFrame(DrawWorld drawWorld, DrawToWindow drawToWindow)
{
    public void Execute()
    {
        drawWorld.Execute();
        drawToWindow.Execute();
    }
}
