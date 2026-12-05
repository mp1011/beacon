namespace Beacon.Web.Commands.Input;

/// <summary>Feeds raylib key state to the Commands that read movement, level warps and developer overlays.</summary>
public sealed class ReadKeyboardInput(
    ReadMovementKeys readMovementKeys,
    RequestLevelFromKeys requestLevelFromKeys,
    ToggleHitboxViewFromKeys toggleHitboxViewFromKeys)
{
    public void Execute()
    {
        readMovementKeys.Execute(key => Raylib.IsKeyDown(key), key => Raylib.IsKeyPressed(key));
        requestLevelFromKeys.Execute(key => Raylib.IsKeyPressed(key));
        toggleHitboxViewFromKeys.Execute(key => Raylib.IsKeyDown(key), key => Raylib.IsKeyPressed(key));
    }
}
