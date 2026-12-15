namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>jaw_bat</c> JSON into the JawBat's sprite sheet, starting on Flying, then fits its box to it. Run it before spawning. The texture is loaded separately.</summary>
public sealed class LoadJawBatSprite(
    OpenEmbeddedResource openEmbeddedResource,
    ParseSpriteSheet parseSpriteSheet,
    JawBat jawBat,
    FitJawBatBoxToSprite fitJawBatBoxToSprite)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("jaw_bat.pixels.json"));
        jawBat.Sprite.Sheets = [parseSpriteSheet.Execute(json: reader.ReadToEnd(), image: "jaw_bat.pixels.png")];
        jawBat.Sprite.Animation = EnemyAnimations.Flying;
        jawBat.Sprite.Frame = 0;
        jawBat.Sprite.StepsOnFrame = 0;
        fitJawBatBoxToSprite.Execute();
    }
}
