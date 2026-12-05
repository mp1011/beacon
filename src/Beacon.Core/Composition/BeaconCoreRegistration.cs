namespace Beacon.Core.Composition;

public static class BeaconCoreRegistration
{
    /// <summary>Registers the game-state Models and the Commands. Everything is a singleton: there is one game.</summary>
    public static IServiceCollection AddBeaconCore(this IServiceCollection services) =>
        services
            .AddSingleton<InputState>()
            .AddSingleton<Player>()
            .AddSingleton<DummyTestNPC>()
            .AddSingleton<ActorSprite>()
            .AddSingleton<TileMap>()
            .AddSingleton<LightMap>()
            .AddSingleton<FixedStepAccumulator>()
            .AddSingleton<PlaceTileRegions>()
            .AddSingleton<FindTileType>()
            .AddSingleton<SplitIntoTileRegions>()
            .AddSingleton<ParseLevelMap>()
            .AddSingleton<ParseBitmapLevelMap>()
            .AddSingleton<FindSolidTiles>()
            .AddSingleton<PlaceOnTile>()
            .AddSingleton<SpawnActors>()
            .AddSingleton<StartLevel>()
            .AddSingleton<TraceBeaconLight>()
            .AddSingleton<MeasureTileBrightness>()
            .AddSingleton<StartJump>()
            .AddSingleton<MoveBody>()
            .AddSingleton<MoveActors>()
            .AddSingleton<DriveDummyTestNPC>()
            .AddSingleton<SetPlayerHorizontalVelocity>()
            .AddSingleton<StartPlayerJump>()
            .AddSingleton<TurnPlayer>()
            .AddSingleton<ApplyPlayerInput>()
            .AddSingleton<ApplyGravity>()
            .AddSingleton<MoveWithTileCollision>()
            .AddSingleton<StepSimulation>()
            .AddSingleton<AccumulateFixedSteps>()
            .AddSingleton<Camera>()
            .AddSingleton<FollowPlayerWithCamera>()
            .AddSingleton<UpdateView>()
            .AddSingleton<CenterCameraOnPlayer>()
            .AddSingleton<FindVisibleTiles>()
            .AddSingleton<FitViewToWindow>()
            .AddSingleton<ParseSpriteSheet>()
            .AddSingleton<SelectPlayerAnimation>()
            .AddSingleton<AdvanceActorAnimation>()
            .AddSingleton<PlaceSpriteFrame>()
            .AddSingleton<FitPlayerBoxToSprite>();
}
