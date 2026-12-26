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

    /// <summary>
    /// The name of the selected Secondary Region in Tiles mode, whose layer is the one drawn into; null for the Main Layer.
    /// </summary>
    public string? DrawTarget =>
        Mode == EditorMode.Tiles && SelectedSecondary >= 0 && SelectedSecondary < SecondaryRegions.Count
            ? SecondaryRegions[SelectedSecondary].Name
            : null;

    /// <summary>Which layers Tiles mode shows; a view setting, not part of the document.</summary>
    public LayerVisibility LayerVisibility { get; set; } = LayerVisibility.ShowAll;

    /// <summary>
    /// True when the selection works on <see cref="SecondaryRegions"/>: always in Secondary Regions mode, and in Tiles mode
    /// (whose list holds both kinds) while a Secondary Region is the selected one.
    /// </summary>
    public bool ActiveIsSecondary =>
        Mode == EditorMode.SecondaryRegions
        || (Mode == EditorMode.Tiles && SelectedSecondary >= 0 && SelectedSecondary < SecondaryRegions.Count);

    /// <summary>The list the region gestures and the selection work on in the current mode.</summary>
    public List<WorldRegion> ActiveRegions => ActiveIsSecondary ? SecondaryRegions : Regions;

    /// <summary>The selected index of <see cref="ActiveRegions"/>, or -1 for none.</summary>
    public int ActiveSelected
    {
        get => ActiveIsSecondary ? SelectedSecondary : SelectedRegion;
        set
        {
            if (ActiveIsSecondary)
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

    /// <summary>
    /// The tiles of the Beacons that View Light Levels mode lights (the checked ones); a view setting, never saved.
    /// </summary>
    public HashSet<TileCoordinate> LitBeacons { get; } = [];

    /// <summary>
    /// The placed enemies, by world tile, in the order they are saved. They are split among the main regions only when saving.
    /// </summary>
    public List<EnemySpawn> Enemies { get; } = [];

    /// <summary>Index into <see cref="Enemies"/>, or -1 for none.</summary>
    public int SelectedEnemy { get; set; } = -1;

    public EnemyDrag? EnemyDrag { get; set; }

    /// <summary>
    /// Whether an enemy falls to the floor below when it is added or dropped; a setting of the editor, never saved.
    /// </summary>
    public bool SnapToFloor { get; set; }

    /// <summary>The file the Dark Level bands were read from and are saved to.</summary>
    public string DarkBandsPath { get; set; } = "";

    /// <summary>True when a Dark Level's bound was changed since the bands were last read or saved.</summary>
    public bool DarkBandsEdited { get; set; }

    public EditorMode Mode { get; set; } = EditorMode.Regions;

    /// <summary>The description of the <c>tiles</c> sheet, whose tiles are offered for drawing.</summary>
    public TileSheet? TileSheet { get; set; }

    /// <summary>
    /// The names of every tile set in the content folder, <c>tiles</c> first; a tile number of the world and of
    /// <see cref="SecondaryTiles"/> picks its set by its slot in this list (see <see cref="TileId"/>), whatever a region lists.
    /// </summary>
    public List<string> TileSetNames { get; } = [TileSheet.DefaultName];

    /// <summary>The description of each set of <see cref="TileSetNames"/> that is loaded, by name.</summary>
    public Dictionary<string, TileSheet> TileSets { get; } = [];

    /// <summary>The description of a tile set by name, or null if it is not loaded.</summary>
    public TileSheet? TileSheetOf(string name) =>
        name == Beacon.Core.Models.Level.TileSheet.DefaultName ? TileSheet : TileSets.GetValueOrDefault(name);

    /// <summary>The region the selection works on, or null for none.</summary>
    public WorldRegion? ActiveRegion =>
        ActiveSelected >= 0 && ActiveSelected < ActiveRegions.Count ? ActiveRegions[ActiveSelected] : null;

    /// <summary>The tile number Tiles mode draws: a slot of <see cref="TileSetNames"/> and a cell (see <see cref="TileId"/>).</summary>
    public int SelectedTile { get; set; } = WorldTiles.Ground;

    /// <summary>Whether drawing repeats the pattern of the selected tile's auto region; not part of the document.</summary>
    public bool AutoTiles { get; set; }

    /// <summary>The palette label for the selected tile: its type, such as "Type: Window".</summary>
    public string SelectedTileLabel =>
        SelectedTile >= 0 && TileId.Slot(SelectedTile) < TileSetNames.Count
        && TileSheetOf(TileSetNames[TileId.Slot(SelectedTile)]) is { } sheet
        && sheet.Types.TryGetValue(key: TileId.Cell(SelectedTile), value: out var type)
            ? $"Type: {type}"
            : "Type: none";

    /// <summary>The tiles that differ from the generated world, each with the id that was generated there.</summary>
    public Dictionary<TileCoordinate, int> Painted { get; } = [];

    /// <summary>True when the settings, regions, tiles, Beacons, enemies or Dark Level bounds have changes not yet saved.</summary>
    public bool Dirty { get; set; }

    /// <summary>Edits waiting to become valid, by setting name.</summary>
    public Dictionary<string, RejectedEdit> Rejected { get; } = [];

    /// <summary>The slanted tiles whose line breaks off, which stop the world being saved; found again after each change.</summary>
    public IReadOnlyList<TileCoordinate> BrokenSlants { get; set; } = [];
}
