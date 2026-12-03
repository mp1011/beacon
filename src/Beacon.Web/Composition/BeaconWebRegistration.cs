namespace Beacon.Web.Composition;

public static class BeaconWebRegistration
{
    /// <summary>Registers the web host's Models and Commands as singletons. Core's come from <c>AddBeaconCore</c>.</summary>
    public static IServiceCollection AddBeaconWeb(this IServiceCollection services) =>
        services
            .AddSingleton<ReadKeyboardInput>()
            .AddSingleton<VirtualScreen>()
            .AddSingleton<CreateVirtualScreen>()
            .AddSingleton<DrawTiles>()
            .AddSingleton<DrawActors>()
            .AddSingleton<DrawWorld>()
            .AddSingleton<DrawToWindow>()
            .AddSingleton<DrawFrame>()
            .AddSingleton<RunFrame>();
}
