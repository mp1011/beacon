namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the world, as the camera sees it, to the virtual screen.</summary>
public sealed class DrawWorld(
    DrawLevel drawLevel,
    DrawActors drawActors,
    Camera camera,
    VirtualScreen virtualScreen)
{
    public void Execute()
    {
        Raylib.BeginTextureMode(virtualScreen.Target);
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginMode2D(new Camera2D(
            offset: Vector2.Zero,
            target: new Vector2(camera.Position.X, camera.Position.Y),
            rotation: 0f,
            zoom: 1f
        ));

        drawLevel.Execute();
        drawActors.Execute();
        Raylib.EndMode2D();
        Raylib.EndTextureMode();
    }
}
