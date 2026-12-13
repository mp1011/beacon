namespace Beacon.AnimationEditor.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the animation editor.</summary>
public class AnimationEditorCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(AnimationEditorRegistration).Assembly,
    services: new ServiceCollection().AddAnimationEditor(),
    unregistered: new Dictionary<Type, string>
    {
        [typeof(AnimationDocument)] = "created by OpenAnimationDocument and held by EditorState",
        [typeof(DragState)] = "a data record created by BeginDrag",
        [typeof(FrameView)] = "a data record created by FitFrameView",
        [typeof(EditMode)] = "an enum",
        [typeof(DragHandle)] = "an enum",
        [typeof(UnsavedChoice)] = "an enum",
    },
    unmirrored: new Dictionary<string, string>()
);
