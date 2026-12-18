namespace Beacon.WorldMapEditor.Models.Editing;

/// <summary>The settings in use, the world generated from them, its regions and what is not saved or applied.</summary>
public sealed class EditorState
{
    /// <summary>Always valid; a rejected edit never reaches it.</summary>
    public WorldGenerationSettings? Settings { get; set; }

    public WorldTiles? World { get; set; }

    /// <summary>The config file the settings were read from and are saved to.</summary>
    public string ConfigPath { get; set; } = "";

    /// <summary>The regions, in file order.</summary>
    public List<WorldRegion> Regions { get; } = [];

    /// <summary>The file the regions were read from and are saved to.</summary>
    public string RegionsPath { get; set; } = "";

    /// <summary>Index into <see cref="Regions"/>, or -1 for none.</summary>
    public int SelectedRegion { get; set; } = -1;

    /// <summary>The Secondary Regions (each with a layer), which may overlap, in file-name order.</summary>
    public List<WorldRegion> SecondaryRegions { get; } = [];

    /// <summary>Index into <see cref="SecondaryRegions"/>, or -1 for none.</summary>
    public int SelectedSecondary { get; set; } = -1;

    /// <summary>
    /// The tiles of each Secondary Region by its name, at world positions, kept so that saving writes back what was read.
    /// </summary>
    public Dictionary<string, Dictionary<TileCoordinate, int>> SecondaryTiles { get; } = [];

    /// <summary>
    /// The masked tiles of each Secondary Region by its name, at world positions. A region with none has no entry.
    /// </summary>
    public Dictionary<string, HashSet<TileCoordinate>> SecondaryMasks { get; } = [];

    /// <summary>Whether Secondary Regions mode edits the selected region's mask instead of moving regions.</summary>
    public bool EditingMask { get; set; }

    /// <summary>The Secondary Region whose mask is being edited, or null.</summary>
    public WorldRegion? MaskRegion =>
        Mode == EditorMode.SecondaryRegions && EditingMask && SelectedSecondary >= 0 && SelectedSecondary < SecondaryRegions.Count
            ? SecondaryRegions[SelectedSecondary]
            : null;

    /// <summary>The name of the Secondary Region Tiles mode draws into, or null for the Main Layer.</summary>
    public string? DrawTarget { get; set; }

    /// <summary>Which layers Tiles mode shows; a view setting, not part of the document.</summary>
    public LayerVisibility LayerVisibility { get; set; } = LayerVisibility.ShowAll;

    /// <summary>The list the region gestures and the region list work on in the current mode.</summary>
    public List<WorldRegion> ActiveRegions => Mode == EditorMode.SecondaryRegions ? SecondaryRegions : Regions;

    /// <summary>The selected index of <see cref="ActiveRegions"/>, or -1 for none.</summary>
    public int ActiveSelected
    {
        get => Mode == EditorMode.SecondaryRegions ? SelectedSecondary : SelectedRegion;
        set
        {
            if (Mode == EditorMode.SecondaryRegions)
            {
                SelectedSecondary = value;
            }
            else
            {
                SelectedRegion = value;
            }
        }
    }

    public RegionDrag? Drag { get; set; }

    public RegionGhost? Ghost { get; set; }

    /// <summary>The tile of each Beacon, in file order; a later one is drawn on top.</summary>
    public List<TileCoordinate> Beacons { get; } = [];

    /// <summary>The file the Beacons were read from and are saved to.</summary>
    public string BeaconsPath { get; set; } = "";

    /// <summary>Index into <see cref="Beacons"/>, or -1 for none.</summary>
    public int SelectedBeacon { get; set; } = -1;

    public BeaconDrag? BeaconDrag { get; set; }

    public EditorMode Mode { get; set; } = EditorMode.Regions;

    /// <summary>The description of the <c>tiles</c> sheet, whose tiles are offered for drawing.</summary>
    public TileSheet? TileSheet { get; set; }

    /// <summary>The tile id Tiles mode draws.</summary>
    public int SelectedTile { get; set; } = WorldTiles.Ground;

    /// <summary>The palette label for the selected tile: its type, such as "Type: Window".</summary>
    public string SelectedTileLabel =>
        TileSheet is { } sheet && sheet.Types.TryGetValue(key: SelectedTile, value: out var type)
            ? $"Type: {type}"
            : "Type: none";

    /// <summary>The tiles that differ from the generated world, each with the id that was generated there.</summary>
    public Dictionary<TileCoordinate, int> Painted { get; } = [];

    /// <summary>True when the settings, regions, tiles or Beacons have changes not yet saved.</summary>
    public bool Dirty { get; set; }

    /// <summary>Edits waiting to become valid, by setting name.</summary>
    public Dictionary<string, RejectedEdit> Rejected { get; } = [];
}
