namespace Beacon.Core.Tests.Composition;

public class BeaconCoreRegistrationTests
{
    [Fact]
    public void ResolvedCommandsShareTheRegisteredModels()
    {
        using var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
        provider.GetRequiredService<TileMap>().WithSheet();
        provider.GetRequiredService<PlaceTileRegions>().Execute(TestTileMaps.Open().Regions);
        provider.GetRequiredService<InputState>().RightHeld = true;
        provider.GetRequiredService<Orc>().BoxLeft = 100; // actors cannot share a spot

        var due = provider.GetRequiredService<AccumulateFixedSteps>().Execute(1.0 / 30.0);
        for (var i = 0; i < due; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }

        Assert.True(provider.GetRequiredService<Player>().Position.X > 0);
    }
}
