namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>hero</c>, <c>hero2</c>, <c>hero-slash</c> and <c>hero-crouch-slash</c> JSON into the player's
/// sprite sheets, starting on Idle. Run it before spawning, so the player is placed with that frame's box. The textures are loaded separately.
/// </summary>
public sealed class LoadPlayerSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    ActorSprite sprite)
{
    public void Execute()
    {
        sprite.Sheets =
        [
            Load("hero.pixels"),
            Load("hero2.pixels"),
            Load("hero-slash.pixels"),
            Load("hero-crouch-slash.pixels"),
        ];
        sprite.Animation = PlayerAnimations.Idle;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
    }

    private SpriteSheet Load(string name)
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute($"{name}.json"));
        return parseSpriteSheet.Execute(json: reader.ReadToEnd(), image: $"{name}.png");
    }
}
