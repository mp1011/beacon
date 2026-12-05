namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>hero.json</c> into the player's sprite sheet. The texture is loaded separately.</summary>
public sealed class LoadPlayerSprite(OpenEmbeddedResource openEmbeddedResource, ParseSpriteSheet parseSpriteSheet, PlayerSprite sprite)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("hero.json"));
        sprite.Sheet = parseSpriteSheet.Execute(reader.ReadToEnd());
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
    }
}
