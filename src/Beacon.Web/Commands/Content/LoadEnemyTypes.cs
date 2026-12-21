namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>enemies.json</c> into the registry, then builds each registered type's template from its stats
/// file and sprite sheet (a Scittertooth's also gets the fireball sheet it shoots). Run it once at startup, before the level is parsed. The textures are loaded separately.
/// </summary>
[ExceedsDependencyLimit("Reads the registry and every type's files, then builds and stores each template.")]
public sealed class LoadEnemyTypes(
    OpenEmbeddedResource openEmbeddedResource,
    ParseEnemyTypes parseEnemyTypes,
    ParseSpriteSheet parseSpriteSheet,
    CreateEnemyTemplate createEnemyTemplate,
    EnemyTypeRegistry registry,
    EnemyTemplates templates)
{
    private const string FireballSheetFile = "fireball.pixels.json";
    private const string FireballImageFile = "fireball.pixels.png";

    public void Execute()
    {
        parseEnemyTypes.Execute(Read("enemies.json"));
        templates.ByType.Clear();
        foreach (var type in registry.Types)
        {
            var sheet = parseSpriteSheet.Execute(json: Read(type.SheetFile), image: type.ImageFile);
            var template = createEnemyTemplate.Execute(kind: type.Kind, statsJson: Read(type.StatsFile), sheet: sheet);
            if (template is ScittertoothTemplate scittertooth)
            {
                scittertooth.Prototype.FireballSheets =
                [
                    parseSpriteSheet.Execute(json: Read(FireballSheetFile), image: FireballImageFile),
                ];
            }

            templates.ByType[type.Name] = template;
        }
    }

    private string Read(string name)
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute(name));
        return reader.ReadToEnd();
    }
}
