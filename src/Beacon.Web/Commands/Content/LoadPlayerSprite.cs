namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>hero</c> and <c>hero2</c> JSON into the player's sprite sheets, starting on Idle, then fits the
/// player's box to them. Run it before spawning, so the player is placed with that box. The textures are loaded separately.
/// </summary>
public sealed class LoadPlayerSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    ActorSprite sprite,
    FitPlayerBoxToSprite fitPlayerBoxToSprite)
{
    public void Execute()
    {
        sprite.Sheets = [Load("hero.pixels"), Load("hero2.pixels")];
        sprite.Animation = PlayerAnimations.Idle;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        fitPlayerBoxToSprite.Execute();
    }

    private SpriteSheet Load(string name)
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute($"{name}.json"));
        return parseSpriteSheet.Execute(json: reader.ReadToEnd(), image: $"{name}.png");
    }
}
