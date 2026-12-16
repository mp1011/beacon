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

    public RegionDrag? Drag { get; set; }

    public RegionGhost? Ghost { get; set; }

    /// <summary>True when the settings or the regions have changes not yet saved.</summary>
    public bool Dirty { get; set; }

    /// <summary>Edits waiting to become valid, by setting name.</summary>
    public Dictionary<string, RejectedEdit> Rejected { get; } = [];
}
