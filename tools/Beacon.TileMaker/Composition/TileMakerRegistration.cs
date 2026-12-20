namespace Beacon.TileMaker.Composition;

public static class TileMakerRegistration
{
    /// <summary>Registers PixelSnap, the tile maker's Commands (stateless singletons) and its window.</summary>
    public static IServiceCollection AddTileMaker(this IServiceCollection services) =>
        services
            .AddPixelSnap()
            .AddSingleton<CheckMegatileSize>()
            .AddSingleton<SnapMegatile>()
            .AddSingleton<GenerateCodexImage>()
            .AddSingleton<ICodexGenerator>(provider => provider.GetRequiredService<GenerateCodexImage>())
            .AddSingleton<RunGenerateWorkflow>()
            .AddSingleton<LoadTileset>()
            .AddSingleton<SaveTileset>()
            .AddSingleton<FindInsertArea>()
            .AddSingleton<ExtractTiles>()
            .AddSingleton<FindOccupiedCells>()
            .AddSingleton<InsertArtwork>()
            .AddSingleton<SetTileMetadata>()
            .AddSingleton<SetAutoGroup>()
            .AddSingleton<SetAutoTiles>()
            .AddSingleton<ValidateAutoTileFields>()
            .AddTransient<TileMakerForm>();
}
