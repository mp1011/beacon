namespace Beacon.TileMaker.Tests.Architecture;

/// <summary>The tool coding guidelines, enforced on the tile maker.</summary>
public class TileMakerCodingGuidelines() : ToolCodingGuidelines(
    tool: typeof(TileMakerRegistration).Assembly,
    services: new ServiceCollection().AddTileMaker(),
    unregistered: new Dictionary<Type, string>
    {
        [typeof(TilesetSheet)] = "created by New and LoadTileset and held by the window",
        [typeof(TileCanvas)] = "created by OpenTile and the window, and held by TileEditor",
        [typeof(TileSource)] = "a data record held by TileCanvas",
        [typeof(GenerateOutcome)] = "a data record returned by the Generate workflow",
        [typeof(ReferenceImage)] = "a data record created from the reference dialog",
    },
    unmirrored: new Dictionary<string, string>
    {
        [typeof(TilesetAutoTileTests).FullName!] = "covers the auto tile Commands together with saving and loading",
        [typeof(TilesetInsertTests).FullName!] = "covers the insert, extract and occupied-cell Commands together",
        [typeof(TilesetLoadTests).FullName!] = "covers LoadTileset and TilesetSheet.TileKey",
        [typeof(TilesetMetadataEditTests).FullName!] = "covers SetTileMetadata through a loaded sheet",
        [typeof(TilesetSaveTests).FullName!] = "covers SaveTileset round trips with insert and metadata edits",
    }
);
