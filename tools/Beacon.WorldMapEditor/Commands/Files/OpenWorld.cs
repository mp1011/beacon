namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Loads the tile sheet, Beacon and enemy art, the enemy types, the Dark Level bands, and the regions of <c>World/regions.json</c> and Beacons of
/// <c>World/beacons.json</c>, if there are any, and the light spread tuning of <c>Config/light_spread.json</c>, if there is
/// one, generates the world from <c>Config/world_generation.json</c> and lays the
/// regions' saved tile maps over it, with their enemies.
/// </summary>
[ExceedsDependencyLimit("each file the editor opens is read by its own Command")]
public sealed class OpenWorld(
    ParseWorldGenerationSettings parseSettings,
    GenerateWorld generateWorld,
    WorldImages images,
    ParseWorldRegions parseRegions,
    ReadRegionTileMaps readTileMaps,
    ApplyRegionTileMaps applyTileMaps,
    ParseWorldBeacons parseBeacons,
    ParseDarkLevelBands parseBands,
    LoadBeaconArt loadBeaconArt,
    LoadTileSheet loadTileSheet,
    LoadTileImage loadTileImage,
    LoadTileSetCatalog loadCatalog,
    ReadSecondaryRegions readSecondary,
    ParseLightSpreadTuning parseLightSpread,
    ParseEnemyTypes parseEnemyTypes,
    EnemyTypeRegistry enemyTypes,
    LoadEnemyArt loadEnemyArt)
{
    public void Execute(EditorState state, string contentDirectory)
    {
        var configPath = Path.Combine(contentDirectory, path2: "Config", path3: "world_generation.json");
        var settings = parseSettings.Execute(File.ReadAllText(configPath));

        var regionsPath = Path.Combine(contentDirectory, path2: "World", path3: "regions.json");
        var regions = File.Exists(regionsPath) ? Read(regionsPath, parse: parseRegions.Execute) : [];

        var beaconsPath = Path.Combine(contentDirectory, path2: "World", path3: "beacons.json");
        var beacons = File.Exists(beaconsPath) ? Read(beaconsPath, parse: parseBeacons.Execute) : [];

        var bandsPath = Path.Combine(contentDirectory, path2: "Config", path3: "dark_level_bands.json");
        Read(
            path: bandsPath,
            parse: json =>
            {
                parseBands.Execute(json);
                return true;
            }
        );

        Read(
            path: Path.Combine(contentDirectory, path2: "Config", path3: "enemies.json"),
            parse: json =>
            {
                parseEnemyTypes.Execute(json);
                return true;
            }
        );

        // Optional: without it View Light Levels spreads light with the shipped defaults.
        var spreadPath = Path.Combine(contentDirectory, path2: "Config", path3: "light_spread.json");
        if (File.Exists(spreadPath))
        {
            Read(
                path: spreadPath,
                parse: json =>
                {
                    parseLightSpread.Execute(json);
                    return true;
                }
            );
        }

        var tileImage = loadTileImage.Execute(Path.Combine(contentDirectory, path2: "tiles.pixels.png"));
        images.TileSheet?.Dispose();
        images.TileSheet = tileImage;

        loadBeaconArt.Execute(contentDirectory);
        loadEnemyArt.Execute(contentDirectory);
        state.TileSheet = loadTileSheet.Execute(contentDirectory);
        loadCatalog.Execute(state, contentDirectory);

        // A region file listing a set that is not in the catalog, or an enemy of an unknown type, stops the load.
        var tileMapsFolder = Path.Combine(contentDirectory, path2: "World", path3: "Regions");
        var tileMaps = readTileMaps.Execute(
            regions,
            tileMapsFolder,
            catalog: state.TileSetNames,
            enemyTypes: enemyTypes.Types.Select(type => type.Name).ToList()
        );
        var secondary = readSecondary.Execute(tileMapsFolder, catalog: state.TileSetNames);
        regions = WithListedSets(regions, tileMaps);

        generateWorld.Execute(state, settings);
        state.ConfigPath = configPath;
        state.Dirty = false;
        state.Rejected.Clear();
        state.DarkBandsPath = bandsPath;
        state.DarkBandsEdited = false;
        state.RegionsPath = regionsPath;
        state.Regions.Clear();
        state.Regions.AddRange(regions);
        state.SelectedRegion = -1;
        state.Drag = null;
        state.Ghost = null;
        state.BeaconsPath = beaconsPath;
        state.Beacons.Clear();
        state.Beacons.AddRange(beacons);
        state.SelectedBeacon = -1;
        state.BeaconDrag = null;
        // The game starts with only the first Beacon lit.
        state.LitBeacons.Clear();
        if (beacons.Count > 0)
        {
            state.LitBeacons.Add(beacons[0]);
        }

        state.Enemies.Clear();
        state.SelectedEnemy = -1;
        state.EnemyDrag = null;
        state.Enemies.AddRange(tileMaps.SelectMany(map => map.Enemies));

        state.SecondaryRegions.Clear();
        state.SecondaryTiles.Clear();
        state.SecondaryMasks.Clear();
        state.EditingMask = false;
        state.SelectedSecondary = -1;
        foreach (var loaded in secondary)
        {
            state.SecondaryRegions.Add(loaded.Region);
            state.SecondaryTiles[loaded.Region.Name] = SparseTiles(loaded, catalog: state.TileSetNames);
            if (SparseMask(loaded) is { } mask)
            {
                state.SecondaryMasks[loaded.Region.Name] = mask;
            }
        }

        applyTileMaps.Execute(state, tileMaps);
    }

    private static Dictionary<TileCoordinate, int> SparseTiles(SecondaryRegionTiles loaded, List<string> catalog)
    {
        var tiles = new Dictionary<TileCoordinate, int>();
        for (var x = 0; x < loaded.Tiles.GetLength(0); x++)
        {
            for (var y = 0; y < loaded.Tiles.GetLength(1); y++)
            {
                if (loaded.Tiles[x, y] != 0)
                {
                    var tile = new TileCoordinate(X: loaded.Region.Bounds.X + x, Y: loaded.Region.Bounds.Y + y);
                    tiles[tile] = TileSlots.ToCatalog(
                        catalog: catalog,
                        fileSheets: loaded.Sheets,
                        number: loaded.Tiles[x, y]
                    );
                }
            }
        }

        return tiles;
    }

    /// <summary>The regions, each carrying the tile sets its file lists; one without a file lists just <c>tiles</c>.</summary>
    private static List<WorldRegion> WithListedSets(List<WorldRegion> regions, List<TileRegion> maps) =>
    [
        .. regions.Select(region =>
        {
            var map = maps.Find(map => map.Origin.X == region.Bounds.X && map.Origin.Y == region.Bounds.Y
                && map.Width == region.Bounds.Width && map.Height == region.Bounds.Height);
            return map is null ? region : region with { TileSets = map.Sheets };
        }),
    ];

    private static HashSet<TileCoordinate>? SparseMask(SecondaryRegionTiles loaded)
    {
        if (loaded.Mask is not { } mask)
        {
            return null;
        }

        var tiles = new HashSet<TileCoordinate>();
        for (var x = 0; x < mask.GetLength(0); x++)
        {
            for (var y = 0; y < mask.GetLength(1); y++)
            {
                if (mask[x, y])
                {
                    tiles.Add(new TileCoordinate(X: loaded.Region.Bounds.X + x, Y: loaded.Region.Bounds.Y + y));
                }
            }
        }

        return tiles.Count == 0 ? null : tiles;
    }

    /// <summary>Parses a file, naming it in the error if it breaks a rule.</summary>
    private static T Read<T>(string path, Func<string, T> parse)
    {
        try
        {
            return parse(File.ReadAllText(path));
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{path} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }
    }
}
