namespace Beacon.SpriteStabilizer.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the sprite stabilizer.</summary>
public class SpriteStabilizerCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(SpriteStabilizerRegistration).Assembly,
    services: new ServiceCollection().AddSpriteStabilizer(),
    unregistered: ArchitectureRules.DeclaredTypes(typeof(SpriteStabilizerRegistration).Assembly)
        .Where(type => type.Namespace?.Contains(".Models.") == true)
        .ToDictionary(keySelector: type => type, elementSelector: _ => "a data record, not a service"),
    unmirrored: new Dictionary<string, string>()
);
