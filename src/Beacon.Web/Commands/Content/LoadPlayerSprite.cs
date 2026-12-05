namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>hero.pixels.json</c> into the player's sprite sheet, then fits the player's box to it. Run it
/// before spawning, so the player is placed with that box. The texture is loaded separately.
/// </summary>
public sealed class LoadPlayerSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    PlayerSprite sprite,
    FitPlayerBoxToSprite fitPlayerBoxToSprite)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("hero.pixels.json"));
        sprite.Sheet = parseSpriteSheet.Execute(reader.ReadToEnd());
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        fitPlayerBoxToSprite.Execute();
    }
}
