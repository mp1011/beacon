namespace Beacon.PixelSnap.Composition;

public static class PixelSnapRegistration
{
    /// <summary>Registers the Commands. All are stateless singletons.</summary>
    public static IServiceCollection AddPixelSnap(this IServiceCollection services) =>
        services
            .AddSingleton<ParseArguments>()
            .AddSingleton<LoadRgbaImage>()
            .AddSingleton<SaveRgbaImage>()
            .AddSingleton<NameOutputPath>()
            .AddSingleton<MeasureEdgeProfile>()
            .AddSingleton<ScoreGridAxis>()
            .AddSingleton<DetectPixelGrid>()
            .AddSingleton<DrawGridOverlay>()
            .AddSingleton<SampleCells>()
            .AddSingleton<SampleArtPixels>()
            .AddSingleton<QuantizePalette>()
            .AddSingleton<ChoosePalette>()
            .AddSingleton<ApplyPalette>()
            .AddSingleton<MeasureSeparatorLines>()
            .AddSingleton<FindTileInteriors>()
            .AddSingleton<SnapTileSheet>()
            .AddSingleton<ConvertImage>()
            .AddSingleton<FindFirstSprite>()
            .AddSingleton<ConvertMatchedImage>()
            .AddSingleton<ConvertTileSheet>()
            .AddSingleton<FormatTileReport>()
            .AddSingleton<DrawTileOverlay>()
            .AddSingleton<SnapToArtPixels>()
            .AddSingleton<WritePixelSnapOutputs>()
            .AddSingleton<FormatReport>()
            .AddSingleton<RunPixelSnap>();
}
