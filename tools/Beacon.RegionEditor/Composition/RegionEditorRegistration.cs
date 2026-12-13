namespace Beacon.RegionEditor.Composition;

public static class RegionEditorRegistration
{
    /// <summary>Registers the editor's state, its Commands (stateless singletons) and its window.</summary>
    public static IServiceCollection AddRegionEditor(this IServiceCollection services) =>
        services
            .AddSingleton<EditorState>()
            .AddSingleton<SheetImage>()
            .AddSingleton<LocateHudSheet>()
            .AddSingleton<OpenRegionDocument>()
            .AddSingleton<OpenRegionSheet>()
            .AddSingleton<FormatRegionJson>()
            .AddSingleton<SaveRegionDocument>()
            .AddSingleton<ResolveUnsavedChanges>()
            .AddSingleton<SelectRegion>()
            .AddSingleton<FindDragHandle>()
            .AddSingleton<BeginDrag>()
            .AddSingleton<ContinueDrag>()
            .AddSingleton<EndDrag>()
            .AddSingleton<NudgeRegion>()
            .AddSingleton<CheckRegionName>()
            .AddSingleton<AddRegion>()
            .AddSingleton<RenameRegion>()
            .AddSingleton<FitSheetView>()
            .AddSingleton<DrawSheetView>()
            .AddSingleton<DescribeSelection>()
            .AddTransient<SheetCanvas>()
            .AddTransient<EditorForm>();
}
