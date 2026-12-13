namespace Beacon.RegionEditor.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the region editor.</summary>
public class RegionEditorCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(RegionEditorRegistration).Assembly,
    services: new ServiceCollection().AddRegionEditor(),
    unregistered: new Dictionary<Type, string>
    {
        [typeof(NamedRegion)] = "a data record held by RegionDocument",
        [typeof(RegionDocument)] = "created by OpenRegionDocument and held by EditorState",
        [typeof(DragState)] = "a data record created by BeginDrag",
        [typeof(SheetView)] = "a data record created by FitSheetView",
        [typeof(DragHandle)] = "an enum",
        [typeof(UnsavedChoice)] = "an enum",
    },
    unmirrored: new Dictionary<string, string>()
);
