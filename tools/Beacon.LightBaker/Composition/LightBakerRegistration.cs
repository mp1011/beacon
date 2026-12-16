namespace Beacon.LightBaker.Composition;

public static class LightBakerRegistration
{
    /// <summary>Registers the tool's Commands as singletons. Core's come from <c>AddBeaconCore</c>.</summary>
    public static IServiceCollection AddLightBaker(this IServiceCollection services) =>
        services.AddSingleton<BakeWorldLight>();
}
