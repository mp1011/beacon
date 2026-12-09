namespace Beacon.AnimationEditor.Composition;

public static class AnimationEditorRegistration
{
    /// <summary>Registers the editor's state, its Commands (stateless singletons) and its window.</summary>
    public static IServiceCollection AddAnimationEditor(this IServiceCollection services) =>
        services
            .AddSingleton<EditorState>()
            .AddSingleton<SheetImage>()
            .AddSingleton<ParseSpriteSheet>()
            .AddSingleton<LocateHeroSheet>()
            .AddSingleton<OpenAnimationDocument>()
            .AddSingleton<FormatAnimationJson>()
            .AddSingleton<SaveAnimationDocument>()
            .AddSingleton<OpenSpriteSheet>()
            .AddSingleton<ResolveUnsavedChanges>()
            .AddSingleton<SelectAnimation>()
            .AddSingleton<StepFrame>()
            .AddSingleton<SetEditMode>()
            .AddSingleton<ToggleAnimation>()
            .AddSingleton<FindDragHandle>()
            .AddSingleton<BeginDrag>()
            .AddSingleton<ContinueDrag>()
            .AddSingleton<EndDrag>()
            .AddSingleton<RemoveSecondaryHitbox>()
            .AddSingleton<FitFrameView>()
            .AddSingleton<ChooseFrameView>()
            .AddSingleton<DrawFrameView>()
            .AddSingleton<DescribeFrame>()
            .AddTransient<PixelCanvas>()
            .AddTransient<EditorForm>();
}
