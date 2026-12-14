namespace Beacon.Web.Composition;

public static class BeaconWebRegistration
{
    /// <summary>Registers the web host's Models and Commands as singletons. Core's come from <c>AddBeaconCore</c>.</summary>
    public static IServiceCollection AddBeaconWeb(this IServiceCollection services) =>
        services
            .AddSingleton<DiagnosticsState>()
            .AddSingleton<SpriteTextures>()
            .AddSingleton<OpenEmbeddedResource>()
            .AddSingleton<LoadPlayerSprite>()
            .AddSingleton<LoadOrcSprite>()
            .AddSingleton<LoadBeaconSprite>()
            .AddSingleton<LoadStaminaBands>()
            .AddSingleton<LoadOrcStamina>()
            .AddSingleton<LoadSpriteTextures>()
            .AddSingleton<ToggleHitboxViewFromKeys>()
            .AddSingleton<ReadMovementKeys>()
            .AddSingleton<ReadKeyboardInput>()
            .AddSingleton<AdjustVitalsFromKeys>()
            .AddSingleton<LoadHudSheet>()
            .AddSingleton<RequestLevelFromKeys>()
            .AddSingleton<LoadLevel>()
            .AddSingleton<WarpToRequestedLevel>()
            .AddSingleton<VirtualScreen>()
            .AddSingleton<CreateVirtualScreen>()
            .AddSingleton<ShadeColor>()
            .AddSingleton<FadeHeartRed>()
            .AddSingleton<MapHeatColor>()
            .AddSingleton<RotateHue>()
            .AddSingleton<DrawTileLayers>()
            .AddSingleton<DrawTiles>()
            .AddSingleton<DrawBeacon>()
            .AddSingleton<DrawLevel>()
            .AddSingleton<DrawSpriteFrame>()
            .AddSingleton<DrawPlayerSprite>()
            .AddSingleton<DrawOrcSprite>()
            .AddSingleton<ListHitboxViewBoxes>()
            .AddSingleton<ListHitboxViewLabels>()
            .AddSingleton<DrawHitboxView>()
            .AddSingleton<DrawActors>()
            .AddSingleton<DrawBeaconPrompt>()
            .AddSingleton<DrawWorld>()
            .AddSingleton<DrawHud>()
            .AddSingleton<DrawToWindow>()
            .AddSingleton<DrawFrame>()
            .AddSingleton<RunDueSteps>()
            .AddSingleton<RunFrame>();
}
