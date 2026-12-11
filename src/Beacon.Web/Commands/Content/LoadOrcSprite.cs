namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>orc</c> JSON into the orc's sprite sheet, starting on Idle, then fits the orc's box to it. Run it before spawning. The texture is loaded separately.</summary>
public sealed class LoadOrcSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    Orc orc,
    FitOrcBoxToSprite fitOrcBoxToSprite)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("orc.pixels.json"));
        orc.Sprite.Sheets = [parseSpriteSheet.Execute(json: reader.ReadToEnd(), image: "orc.pixels.png")];
        orc.Sprite.Animation = EnemyAnimations.Idle;
        orc.Sprite.Frame = 0;
        orc.Sprite.StepsOnFrame = 0;
        fitOrcBoxToSprite.Execute();
    }
}
