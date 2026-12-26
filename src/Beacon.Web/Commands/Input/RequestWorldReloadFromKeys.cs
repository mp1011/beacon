namespace Beacon.Web.Commands.Input;

/// <summary>
/// While the world is loaded, turns alt with M into a request to reload it from the dev server, unless one is being
/// fetched, and notes what the player has at that moment, as play goes on until the world arrives. The key queries are passed
/// in so this runs without raylib.
/// </summary>
/// <remarks>Either Alt counts, as for the hitbox view: the browser reports Right Alt as LeftAlt.</remarks>
[ExceedsDependencyLimit("Checks the world is loaded, and notes what the player has, which lives in separate models.")]
public sealed class RequestWorldReloadFromKeys(
    WorldReloadState state,
    TileMap tileMap,
    WorldStreaming world,
    Player player,
    PlayerVitals vitals)
{
    public void Execute(Func<KeyboardKey, bool> isDown, Func<KeyboardKey, bool> isPressed)
    {
        if (world.IsPlacedOn(tileMap)
            && !state.Fetching
            && (isDown(KeyboardKey.RightAlt) || isDown(KeyboardKey.LeftAlt))
            && isPressed(KeyboardKey.M))
        {
            state.Requested = true;
            state.Error = null;
            state.Keep = KeptProgress.Of(player, tileMap, vitals);
        }
    }
}
