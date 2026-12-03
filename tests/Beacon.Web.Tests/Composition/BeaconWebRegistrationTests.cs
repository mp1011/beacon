namespace Beacon.Web.Tests.Composition;

public class BeaconWebRegistrationTests
{
    [Fact]
    public void ValidatedProviderResolvesEverythingTheHostStartsWith()
    {
        // Resolving only runs constructors, so no raylib call happens and no browser is needed.
        using var provider = new ServiceCollection()
            .AddBeaconCore()
            .AddBeaconWeb()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        // ValidateOnBuild checks what registered services depend on; these are what Program.Main asks for itself.
        Assert.NotNull(provider.GetRequiredService<ParseLevelMap>());
        Assert.NotNull(provider.GetRequiredService<SpawnActors>());
        Assert.NotNull(provider.GetRequiredService<CenterCameraOnPlayer>());
        Assert.NotNull(provider.GetRequiredService<CreateVirtualScreen>());
        Assert.NotNull(provider.GetRequiredService<RunFrame>());
    }
}
