namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>hero.pixels.json</c> into the player's sprite sheet, starting on Idle, then fits the player's box to it. Run it
/// before spawning, so the player is placed with that box. The texture is loaded separately.
/// </summary>
public sealed class LoadPlayerSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    ActorSprite sprite,
    FitPlayerBoxToSprite fitPlayerBoxToSprite)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("hero.pixels.json"));
        sprite.Sheet = parseSpriteSheet.Execute(reader.ReadToEnd());
        sprite.Animation = PlayerAnimations.Idle;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        fitPlayerBoxToSprite.Execute();
    }
}
