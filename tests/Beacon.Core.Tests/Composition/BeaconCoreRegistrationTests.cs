using Beacon.Core.Commands.Simulation;
using Beacon.Core.Composition;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Microsoft.Extensions.DependencyInjection;

namespace Beacon.Core.Tests.Composition;

public class BeaconCoreRegistrationTests
{
    [Fact]
    public void ResolvedCommandsShareTheRegisteredModels()
    {
        using var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
        provider.GetRequiredService<InputState>().RightHeld = true;

        var due = provider.GetRequiredService<AccumulateFixedSteps>().Execute(1.0 / 30.0);
        for (var i = 0; i < due; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }

        Assert.True(provider.GetRequiredService<Player>().Position.X > 0);
    }
}
