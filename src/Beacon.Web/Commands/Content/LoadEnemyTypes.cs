namespace Beacon.Web.Commands.Content;

/// <summary>
/// Reads the embedded <c>enemies.json</c> into the registry, then builds each registered type's template from its stats
/// file and sprite sheet. Run it once at startup, before the level is parsed. The textures are loaded separately.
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
    public void Execute()
    {
        parseEnemyTypes.Execute(Read("enemies.json"));
        templates.ByType.Clear();
        foreach (var type in registry.Types)
        {
            var sheet = parseSpriteSheet.Execute(json: Read(type.SheetFile), image: type.ImageFile);
            templates.ByType[type.Name] = createEnemyTemplate.Execute(
                kind: type.Kind,
                statsJson: Read(type.StatsFile),
                sheet: sheet
            );
        }
    }

    private string Read(string name)
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute(name));
        return reader.ReadToEnd();
    }
}
