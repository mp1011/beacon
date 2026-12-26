namespace Beacon.WorldMapEditor.Tests;

/// <summary>Editor states and Commands built for the editing tests.</summary>
internal static class TestEditing
{
    public static GenerateWorld GenerateWorld(WorldImages images) => new(
        generateSurface: new GenerateWorldSurface(new DrawMountains()),
        generateTiles: new GenerateWorldTiles(),
        renderOverview: new RenderWorldOverview(),
        images,
        addUsedTileSets: new AddUsedTileSets()
    );

    /// <summary>A clean state showing the test settings' world.</summary>
    public static EditorState State(WorldImages images)
    {
        var state = new EditorState();
        GenerateWorld(images).Execute(state, TestWorlds.Settings());
        return state;
    }

    /// <summary>One screen pixel a tile (by default) with tile (0,0) at the screen's, so both read the same.</summary>
    public static WorldView View(double scale = 1) => new() { Scale = scale, Fitted = false };

    public static WorldRegion Region(string name, int x, int y, int width = 20, int height = 20) =>
        new(Name: name, Bounds: new Rectangle(x, y, width, height));

    /// <summary>A clean state showing the test settings' world, holding these regions.</summary>
    public static EditorState Regions(WorldImages images, params WorldRegion[] regions)
    {
        var state = State(images);
        state.Regions.AddRange(regions);
        return state;
    }

    /// <summary>A clean state in Secondary Regions mode holding one main region, <c>main</c>.</summary>
    public static EditorState Secondary(WorldImages images)
    {
        var state = Regions(images, Region(name: "main", x: 0, y: 0));
        state.Mode = EditorMode.SecondaryRegions;
        return state;
    }

    /// <summary>A clean state holding one secondary region, 20 tiles square from (10, -50).</summary>
    public static EditorState SecondaryOnly(string name)
    {
        var state = new EditorState();
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: name,
                Bounds: new Rectangle(
                    x: 10,
                    y: -50,
                    width: 20,
                    height: 20
                ),
                Layer: new SecondaryLayer()
            )
        );
        return state;
    }

    /// <summary>A clean state holding two regions side by side, one of them selected.</summary>
    public static EditorState TwoRegions(WorldImages images, int selected)
    {
        var state = Regions(images, Region(name: "a", x: 0, y: 0), Region(name: "b", x: 50, y: 0));
        state.SelectedRegion = selected;
        return state;
    }

    /// <summary>A state in the mode with main regions <c>a</c> and <c>same</c> and a secondary region also named <c>same</c>.</summary>
    public static EditorState MainAndSameNamedSecondary(EditorMode mode)
    {
        var state = new EditorState { Mode = mode };
        state.Regions.Add(Region(name: "a", x: 0, y: 0));
        state.Regions.Add(Region(name: "same", x: 50, y: 0));
        AddSameNamedSecondary(state);
        return state;
    }

    private static void AddSameNamedSecondary(EditorState state) =>
        state.SecondaryRegions.Add(
            new WorldRegion(
                Name: "same",
                Bounds: new Rectangle(x: 0, y: 0, width: 5, height: 5),
                Layer: new SecondaryLayer()
            )
        );

    /// <summary>A Tiles-mode state with a main and a secondary region both named <c>same</c>, the secondary one selected, with a tile and a mask.</summary>
    public static EditorState TilesWithSameName()
    {
        var state = new EditorState { Mode = EditorMode.Tiles };
        state.Regions.Add(Region(name: "same", x: 50, y: 0));
        AddSameNamedSecondary(state);
        state.SecondaryTiles["same"] = new Dictionary<TileCoordinate, int> { [new TileCoordinate(X: 1, Y: 1)] = 7 };
        state.SecondaryMasks["same"] = [new TileCoordinate(X: 1, Y: 1)];
        new PickRegionEntry(new ListRegionEntries(), keepTile: new KeepSelectedTileListed()).Execute(state, row: 1);
        return state;
    }

    /// <summary>An unsaved state with one region, whose files belong in the folder.</summary>
    public static EditorState Unsaved(string folder)
    {
        var state = new EditorState
        {
            ConfigPath = Path.Combine(folder, path2: "world_generation.json"),
            RegionsPath = Path.Combine(folder, path2: "World", path3: "regions.json"),
            BeaconsPath = Path.Combine(folder, path2: "World", path3: "beacons.json"),
            DarkBandsPath = Path.Combine(folder, path2: "dark_level_bands.json"),
            Settings = TestWorlds.Settings(),
            Dirty = true,
        };
        state.Regions.Add(Region(name: "a", x: 0, y: 0));
        return state;
    }

    public static BeginRegionDrag BeginDrag() => new(new FindRegionHandle(), new SelectWorldRegion(new KeepSelectedTileListed()));

    public static ContinueRegionDrag ContinueDrag() => new(new CheckWorldRegionPlacement());

    public static AddWorldRegion Add() => new(
        checkName: new CheckWorldRegionName(),
        checkPlacement: new CheckWorldRegionPlacement(),
        addUsedTileSets: new AddUsedTileSets()
    );

    public static ParseWorldRegions ParseRegions() =>
        new(
        checkName: new CheckWorldRegionName(),
        checkPlacement: new CheckWorldRegionPlacement()
    );

    public static SaveWorld Save(DarkLevelBands? bands = null) => new(
        refuseBrokenSlants: new RefuseBrokenSlants(findBroken: FindBroken(), describe: new DescribeBrokenSlants()),
        saveRegions: new SaveWorldRegions(new FormatWorldRegions()),
        saveBeacons: new SaveWorldBeacons(new FormatWorldBeacons()),
        saveBands: new SaveDarkLevelBands(bands ?? new DarkLevelBands()),
        saveSettings: new SaveWorldGenerationSettings(new FormatWorldGenerationSettings()),
        export: Export(),
        exportSecondary: new ExportSecondaryRegions(new WriteSecondaryRegion())
    );

    public static FindBrokenWorldSlants FindBroken() => new(new IsSlantBroken());

    public static ExportRegionTileMaps Export() => new(new WriteRegionTileMap());

    public static SetWorldTile SetTile(WorldImages images) => new(images);

    public static OpenWorld Open(WorldImages images, DarkLevelBands? bands = null) => Open(images, new TileMap(), bands);

    public static OpenWorld Open(
        WorldImages images,
        TileMap tileMap,
        DarkLevelBands? bands = null,
        LightSpreadTuning? tuning = null
    ) => Open(images, tileMap, enemyTypes: new EnemyTypeRegistry(), bands, tuning);

    private static OpenWorld Open(
        WorldImages images,
        TileMap tileMap,
        EnemyTypeRegistry enemyTypes,
        DarkLevelBands? bands,
        LightSpreadTuning? tuning
    ) => new(
        parseSettings: new ParseWorldGenerationSettings(new ValidateWorldGenerationSettings()),
        generateWorld: GenerateWorld(images),
        images,
        ParseRegions(),
        readTileMaps: new ReadRegionTileMaps(new ReadRegionTileMap()),
        applyTileMaps: new ApplyRegionTileMaps(SetTile(images)),
        parseBeacons: new ParseWorldBeacons(),
        parseBands: new ParseDarkLevelBands(bands ?? new DarkLevelBands()),
        loadBeaconArt: new LoadBeaconArt(new ParseSpriteSheet(), loadImage: new LoadTileImage(), images),
        loadTileSheet: new LoadTileSheet(tileMap, new ParseTileSheet(tileMap)),
        loadTileImage: new LoadTileImage(),
        loadCatalog: new LoadTileSetCatalog(
            tileMap,
            new ParseTileSheet(tileMap),
            images,
            loadImage: new LoadTileImage()
        ),
        readSecondary: new ReadSecondaryRegions(new ReadSecondaryRegion()),
        parseLightSpread: new ParseLightSpreadTuning(tuning ?? new LightSpreadTuning()),
        parseEnemyTypes: new ParseEnemyTypes(enemyTypes),
        enemyTypes: enemyTypes,
        loadEnemyArt: new LoadEnemyArt(
            registry: enemyTypes,
            new ParseSpriteSheet(),
            loadImage: new LoadTileImage(),
            images
        )
    );

    public static EnemySpawn Enemy(string type, int x, int y) => new(type, Tile: new TileCoordinate(x, y));

    /// <summary>
    /// Red art for the type <c>grub</c>, 48 by 40 pixels, whose hitbox is 20 wide and 30 high from (10, 6), so that nothing
    /// is centred by accident.
    /// </summary>
    public static WorldImages EnemyImages()
    {
        var sheet = new Bitmap(width: 48, height: 40);
        using var graphics = Graphics.FromImage(sheet);
        graphics.Clear(Color.Red);
        return new WorldImages
        {
            EnemyArt =
            {
                ["grub"] = new EnemyArt(
                    sheet,
                    Frame: new SpriteFrame(
                        Region: new PixelRect(X: 0, Y: 0, Width: 48, Height: 40),
                        Hitbox: new PixelRect(X: 10, Y: 6, Width: 20, Height: 30),
                        Origin: new PixelPoint(X: 21, Y: 36)
                    )
                ),
            },
        };
    }

    public static FindFloorTile FindFloor() => new(new FindWorldTileType());

    public static FindWorldEnemy FindEnemy(WorldImages? images = null) =>
        new(images: images ?? new WorldImages(), new LocateEnemyArt());

    public static LoadTileSheet LoadTileSheet()
    {
        var tileMap = new TileMap();
        return new LoadTileSheet(tileMap, new ParseTileSheet(tileMap));
    }

    /// <summary>Dark Level bands of the tests' own choosing: the last one starts 30 tiles out.</summary>
    public static string BandsJson()
    {
        var bounded = new[] { 2, 5, 10, 20, 30 }.Select(bound => $"\"upToDistance\": {bound}, ").Append("");
        var bands = bounded.Select(bound =>
            $"{{ {bound}\"staminaLimit\": 0, \"staminaRecoveryMultiplier\": 1, \"damageTakenMultiplier\": 1, "
            + "\"speedMultiplier\": 1, \"sightMultiplier\": 1, \"respawnHpLimit\": 0 }");
        var joined = string.Join(separator: ",", values: bands);
        return $"{{ \"killDistance\": 1, \"pushSpeed\": 0, \"bands\": [{joined}] }}";
    }

    /// <summary>The bands of <see cref="BandsJson"/>, parsed.</summary>
    public static DarkLevelBands Bands()
    {
        var bands = new DarkLevelBands();
        new ParseDarkLevelBands(bands).Execute(BandsJson());
        return bands;
    }

    /// <summary>
    /// A state holding an empty world, <paramref name="width"/> by <paramref name="height"/> from (0,0), and one main region
    /// covering it, whose <c>tiles</c> sheet describes id 1 as solid, 2 as a window and 3 as a platform.
    /// </summary>
    public static EditorState LightState(int width, int height)
    {
        var state = new EditorState
        {
            World = TestWorlds.Empty(width, height),
            TileSheet = new TileSheet(
                Name: TileSheet.DefaultName,
                Image: "tiles.pixels.png",
                Columns: 16,
                Types: new Dictionary<int, TileType>
                {
                    [1] = TileType.Solid,
                    [2] = TileType.Window,
                    [3] = TileType.Platform,
                }
            ),
        };
        state.Regions.Add(Region(name: "all", x: 0, y: 0, width, height));
        return state;
    }

    public const int SolidTile = 1;

    /// <summary>A slanted floor rising to halfway up its right side, in the sheet of <see cref="SlantState"/>.</summary>
    public const int SlantTile = 2;

    /// <summary>The slanted floor that goes on from <see cref="SlantTile"/> to the tile's top.</summary>
    public const int NextSlantTile = 3;

    /// <summary>An empty world 60 tiles wide with one region over its left part, and a sheet with two slanted tiles.</summary>
    public static EditorState SlantState()
    {
        var state = LightState(width: 60, height: 20);
        state.Regions.Clear();
        state.Regions.Add(Region(name: "all", x: 0, y: 0, width: 20, height: 20));
        state.TileSheet = state.TileSheet! with
        {
            Types = new Dictionary<int, TileType>
            {
                [SolidTile] = TileType.Solid,
                [SlantTile] = TileType.SlantFloor,
                [NextSlantTile] = TileType.SlantFloor,
            },
            Slants = new Dictionary<int, Slant>
            {
                [SlantTile] = new(LeftY: 0, RightY: 0.5),
                [NextSlantTile] = new(LeftY: 0.5, RightY: 1),
            },
        };
        return state;
    }

    /// <summary>Lights Beacons with the spread off, so that tests read the exact traced path lengths.</summary>
    public static LightEditorBeacons LightBeacons(LightMap lightMap, EditorBeaconLight? traced = null) => new(
        buildSolidWindow: new BuildEditorSolidWindow(new FindWorldTileType()),
        traceLightWindow: new TraceLightWindow(),
        spreadLightWindow: new SpreadLightWindow(new LightSpreadTuning { MaxIterations = 0 }),
        lightMap,
        traced: traced ?? new EditorBeaconLight()
    );

    public static RenderLightLevels RenderLight(LightMap lightMap, DarkLevelBands? bands = null) => new(
        findDarkLevel: new FindDarkLevel(
            darkLevelBands: bands ?? Bands(),
            measureLightDistance: new MeasureLightDistance(lightMap)
        ),
        findTileType: new FindWorldTileType()
    );

    public static FindWorldBeacon FindBeacon(WorldImages? images = null) =>
        new(images: images ?? new WorldImages(), new LocateBeaconArt());

    /// <summary>
    /// A red sprite of the tests' own choosing, 4 tiles wide and 6 high, its origin 2 tiles right of and 1 tile below
    /// its top-left corner.
    /// </summary>
    public static WorldImages BeaconImages()
    {
        var sheet = new Bitmap(width: 64, height: 96);
        using var graphics = Graphics.FromImage(sheet);
        graphics.Clear(Color.Red);
        return new WorldImages
        {
            BeaconSheet = sheet,
            BeaconParts =
            [
                new BeaconArtPart(
                    Frame: new SpriteFrame(
                        Region: new PixelRect(X: 0, Y: 0, Width: 64, Height: 96),
                        Hitbox: new PixelRect(X: 0, Y: 0, Width: 64, Height: 96),
                        Origin: new PixelPoint(X: 32, Y: 16)
                    ),
                    FromTileCentre: default
                ),
            ],
        };
    }

    /// <summary>A 3 column sheet of the tests' own choosing, describing ids 1 to 5.</summary>
    public static TileSheet PaletteSheet() => new(
        Name: TileSheet.DefaultName,
        Image: "tiles.pixels.png",
        Columns: 3,
        Types: Enumerable.Range(start: 1, count: 5).ToDictionary(
            keySelector: id => id,
            elementSelector: _ => TileType.Solid
        )
    );

    /// <summary>A sheet of 4 columns and 3 rows of solid tiles (1 to 12) with the given auto regions.</summary>
    public static TileSheet AutoSheet(params AutoTileRegion[] regions)
    {
        const int columns = 4;
        return new TileSheet(
            Name: TileSheet.DefaultName,
            Image: "tiles.pixels.png",
            Columns: columns,
            Types: Enumerable.Range(start: 1, count: columns * 3).ToDictionary(
                keySelector: id => id,
                elementSelector: _ => TileType.Solid
            )
        )
        {
            AutoTiles = regions
                .SelectMany(region =>
                    from row in Enumerable.Range(start: region.Row, count: region.TilesY)
                    from column in Enumerable.Range(start: region.Column, count: region.TilesX)
                    select (Id: row * columns + column + 1, Region: region))
                .ToDictionary(keySelector: entry => entry.Id, elementSelector: entry => entry.Region),
        };
    }

    public static SettingField Field(string name) => SettingFields.All.Single(field => field.Name == name);
}
