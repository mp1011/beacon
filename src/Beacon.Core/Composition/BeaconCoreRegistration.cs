using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.Simulation;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Beacon.Core.Models.Time;
using Microsoft.Extensions.DependencyInjection;

namespace Beacon.Core.Composition;

public static class BeaconCoreRegistration
{
    /// <summary>Registers the game-state Models and the Commands. Everything is a singleton: there is one game.</summary>
    public static IServiceCollection AddBeaconCore(this IServiceCollection services) =>
        services
            .AddSingleton<InputState>()
            .AddSingleton<Player>()
            .AddSingleton<FixedStepAccumulator>()
            .AddSingleton<ApplyMotion>()
            .AddSingleton<MovePlayerHorizontally>()
            .AddSingleton<StepSimulation>()
            .AddSingleton<AccumulateFixedSteps>();
}
