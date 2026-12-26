namespace Beacon.Web.Commands.Input;

/// <summary>Feeds raylib key state to the Commands that read movement, level warps, developer overlays and the HUD values.</summary>
[ExceedsDependencyLimit("Each key group has its own command.")]
public sealed class ReadKeyboardInput(
    ReadMovementKeys readMovementKeys,
    RequestLevelFromKeys requestLevelFromKeys,
    ToggleHitboxViewFromKeys toggleHitboxViewFromKeys,
    AdjustVitalsFromKeys adjustVitalsFromKeys,
    RestartEnemyTestFromKeys restartEnemyTestFromKeys,
    RequestWorldReloadFromKeys requestWorldReloadFromKeys)
{
    public void Execute()
    {
        readMovementKeys.Execute(isDown: key => Raylib.IsKeyDown(key), isPressed: key => Raylib.IsKeyPressed(key));
        requestLevelFromKeys.Execute(key => Raylib.IsKeyPressed(key));
        toggleHitboxViewFromKeys.Execute(
            isDown: key => Raylib.IsKeyDown(key),
            isPressed: key => Raylib.IsKeyPressed(key)
        );
        restartEnemyTestFromKeys.Execute(
            isDown: key => Raylib.IsKeyDown(key),
            isPressed: key => Raylib.IsKeyPressed(key)
        );
        requestWorldReloadFromKeys.Execute(
            isDown: key => Raylib.IsKeyDown(key),
            isPressed: key => Raylib.IsKeyPressed(key)
        );
        adjustVitalsFromKeys.Execute(
            isDown: key => Raylib.IsKeyDown(key),
            isPressed: key => Raylib.IsKeyPressed(key)
        );
    }
}
