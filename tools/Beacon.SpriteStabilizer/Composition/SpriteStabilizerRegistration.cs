namespace Beacon.SpriteStabilizer.Composition;

public static class SpriteStabilizerRegistration
{
    /// <summary>Registers the Commands, with those borrowed from Core and PixelSnap. All are stateless singletons.</summary>
    public static IServiceCollection AddSpriteStabilizer(this IServiceCollection services) =>
        services
            .AddSingleton<ParseSpriteSheet>()
            .AddSingleton<LoadRgbaImage>()
            .AddSingleton<SaveRgbaImage>()
            .AddSingleton<ApplyRecipe>()
            .AddSingleton<CheckAnimation>()
            .AddSingleton<FormatApplyReport>()
            .AddSingleton<InspectAnimation>()
            .AddSingleton<ParseArguments>()
            .AddSingleton<ReportOffsets>()
            .AddSingleton<RunStabilizer>()
            .AddSingleton<WriteStabilizedOutputs>()
            .AddSingleton<CutFrames>()
            .AddSingleton<LoadAnimation>()
            .AddSingleton<NameSheetFiles>()
            .AddSingleton<PasteFrames>()
            .AddSingleton<SaveStabilizedSheet>()
            .AddSingleton<LoadRecipe>()
            .AddSingleton<ParseMask>()
            .AddSingleton<ParseParts>()
            .AddSingleton<ParseRecipe>()
            .AddSingleton<ReadRecipeFields>()
            .AddSingleton<FindGapFill>()
            .AddSingleton<FindHoles>()
            .AddSingleton<RebuildFrame>()
            .AddSingleton<RebuildFromRecipe>()
            .AddSingleton<ScoreOffsets>()
            .AddSingleton<CompareParts>()
            .AddSingleton<FindShiftedOutlines>()
            .AddSingleton<FormatOutlineReport>()
            .AddSingleton<FormatPartReport>()
            .AddSingleton<FormatPoints>()
            .AddSingleton<AlignFrames>()
            .AddSingleton<DrawEnlarged>()
            .AddSingleton<EncodeGif>()
            .AddSingleton<FormatPixelMap>()
            .AddSingleton<WriteComparison>();
}
