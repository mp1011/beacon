namespace Beacon.WorldMapEditor.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the world map editor.</summary>
public class WorldMapEditorCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(WorldMapEditorRegistration).Assembly,
    services: new ServiceCollection().AddWorldMapEditor(),
    unregistered: new Dictionary<Type, string>
    {
        [typeof(WorldGenerationSettings)] = "a data record created by ParseWorldGenerationSettings",
        [typeof(Mountain)] = "a data record created by DrawMountains",
        [typeof(SettingField)] = "a data record listed by SettingFields",
        [typeof(SettingFields)] = "the constant list of settings",
        [typeof(UnsavedChoice)] = "a value, not a Model",
        [typeof(EditorMode)] = "a value, not a Model",
        [typeof(LayerVisibility)] = "a value, not a Model",
        [typeof(RejectedEdit)] = "a data record created by ApplySettingEdit",
        [typeof(WorldTiles)] = "a data record created by GenerateWorldTiles",
        [typeof(RegionDrag)] = "a data record created by BeginRegionDrag",
        [typeof(RegionDragHandle)] = "a value, not a Model",
        [typeof(EnemyArt)] = "a data record created by LoadEnemyArt",
        [typeof(BeaconArtPart)] = "a data record created by LoadBeaconArt",
        [typeof(BeaconDrag)] = "a data record created by BeginBeaconDrag",
        [typeof(EnemyDrag)] = "a data record created by BeginEnemyDrag",
        [typeof(DeleteTarget)] = "a value, not a Model",
        [typeof(TracedBeaconLight)] = "a data record created by LightEditorBeacons",
        [typeof(RegionEntry)] = "a data record created by ListRegionEntries",
        [typeof(RegionList)] = "a data record created by ListRegionEntries",
        [typeof(RegionGhost)] = "a data record created by ContinueRegionDrag",
    },
    unmirrored: new Dictionary<string, string>()
);
