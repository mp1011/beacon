namespace Beacon.Web.Commands.Rendering;

/// <summary>Scales the virtual screen to the window, letterboxed.</summary>
public sealed class DrawToWindow(VirtualScreen virtualScreen, FitViewToWindow fitViewToWindow)
{
    public void Execute()
    {
        var placement = fitViewToWindow.Execute(
            windowWidth: Raylib.GetScreenWidth(),
            windowHeight: Raylib.GetScreenHeight()
        );

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        // Render textures are stored bottom-up, hence the negative source height.
        Raylib.DrawTexturePro(
            virtualScreen.Target.Texture,
            source: new Rectangle(x: 0, y: 0, Camera.ViewWidth, height: -Camera.ViewHeight),
            dest: new Rectangle(placement.OffsetX, placement.OffsetY, placement.Width, placement.Height),
            origin: Vector2.Zero,
            rotation: 0f,
            tint: Color.White
        );
        Raylib.EndDrawing();
    }
}
