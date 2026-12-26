namespace Beacon.DevServer.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the dev server.</summary>
public class DevServerCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(DevServerRegistration).Assembly,
    services: new ServiceCollection().AddDevServer(),
    unregistered: new Dictionary<Type, string>(),
    unmirrored: new Dictionary<string, string>()
);
