namespace Beacon.DevServer.Composition;

public static class DevServerRegistration
{
    /// <summary>Registers the tool's Commands as singletons.</summary>
    public static IServiceCollection AddDevServer(this IServiceCollection services) =>
        services
            .AddSingleton<PackWorld>()
            .AddSingleton<BuildDevServer>();
}
