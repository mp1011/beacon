namespace Beacon.Web.Commands.Rendering;

/// <summary>Scales the virtual screen (HUD above world) to the window, letterboxed.</summary>
public sealed class DrawToWindow(VirtualScreen virtualScreen, FitViewToWindow fitViewToWindow, SplitScreen splitScreen)
{
    public void Execute()
    {
        var (hud, world) = splitScreen.Execute(fitViewToWindow.Execute(
            windowWidth: Raylib.GetScreenWidth(),
            windowHeight: Raylib.GetScreenHeight()
        ));

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Draw(virtualScreen.HudTarget.Texture, destination: hud);
        Draw(virtualScreen.Target.Texture, destination: world);
        Raylib.EndDrawing();
    }

    // Render textures are stored bottom-up, hence the negative source height.
    private static void Draw(Texture2D texture, PixelRect destination) =>
        Raylib.DrawTexturePro(
            texture,
            source: new Rectangle(x: 0, y: 0, texture.Width, height: -texture.Height),
            dest: new Rectangle(destination.X, destination.Y, destination.Width, destination.Height),
            origin: Vector2.Zero,
            rotation: 0f,
            tint: Color.White
        );
}
