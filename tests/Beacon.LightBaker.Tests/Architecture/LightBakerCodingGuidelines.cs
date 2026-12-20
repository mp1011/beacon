namespace Beacon.LightBaker.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the light baker.</summary>
public class LightBakerCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(LightBakerRegistration).Assembly,
    services: new ServiceCollection().AddBeaconCore().AddLightBaker(),
    unregistered: new Dictionary<Type, string>(),
    unmirrored: new Dictionary<string, string>()
);
