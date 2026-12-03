using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.Simulation;
using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.Time;
using Beacon.Core.Models.View;
using Microsoft.Extensions.DependencyInjection;

namespace Beacon.Core.Composition;

public static class BeaconCoreRegistration
{
    /// <summary>Registers the game-state Models and the Commands. Everything is a singleton: there is one game.</summary>
    public static IServiceCollection AddBeaconCore(this IServiceCollection services) =>
        services
            .AddSingleton<InputState>()
            .AddSingleton<Player>()
            .AddSingleton<DummyTestNPC>()
            .AddSingleton<TileMap>()
            .AddSingleton<FixedStepAccumulator>()
            .AddSingleton<ParseLevelMap>()
            .AddSingleton<FindSolidTiles>()
            .AddSingleton<PlaceOnTile>()
            .AddSingleton<SpawnActors>()
            .AddSingleton<StartJump>()
            .AddSingleton<MoveBody>()
            .AddSingleton<MoveActors>()
            .AddSingleton<DriveDummyTestNPC>()
            .AddSingleton<SetPlayerHorizontalVelocity>()
            .AddSingleton<StartPlayerJump>()
            .AddSingleton<ApplyPlayerInput>()
            .AddSingleton<ApplyGravity>()
            .AddSingleton<MoveWithTileCollision>()
            .AddSingleton<StepSimulation>()
            .AddSingleton<AccumulateFixedSteps>()
            .AddSingleton<Camera>()
            .AddSingleton<FollowPlayerWithCamera>()
            .AddSingleton<CenterCameraOnPlayer>()
            .AddSingleton<FitViewToWindow>();
}
