namespace Beacon.Web.Tests;

/// <summary>Builds the files of a small world, as the dev server sends them.</summary>
public static class TestWorld
{
    private static readonly Rectangle Bounds = new(x: 0, y: 0, width: 20, height: 20);

    /// <summary>A second region, too far from the first for both to be loaded.</summary>
    public static readonly Rectangle FarBounds = new(x: 100, y: 0, width: 20, height: 20);

    public static Dictionary<string, byte[]> Files(
        TileCoordinate[] beacons,
        TileCoordinate? solid = null,
        bool secondary = false,
        bool far = false)
    {
        var list = string.Join(separator: ", ", values: beacons.Select(tile => $"\"{tile.X},{tile.Y}\""));
        var farEntry = far ? $", \"far\": \"{FarBounds.X},{FarBounds.Y},{FarBounds.Width},{FarBounds.Height}\"" : "";
        var files = new Dictionary<string, byte[]>
        {
            ["regions.json"] = Encoding.UTF8.GetBytes($$"""{ "regions": { "home": "0,0,20,20"{{farEntry}} } }"""),
            ["beacons.json"] = Encoding.UTF8.GetBytes($$"""{ "beacons": [ {{list}} ] }"""),
            ["Regions/home.region"] = new WriteRegionTileMap().Execute(
                bounds: Bounds,
                sheets: [TileSheet.DefaultName],
                tileAt: (x, y) => new TileCoordinate(x, y) == solid ? TileSheet.WallTile : 0
            ),
        };
        if (far)
        {
            files["Regions/far.region"] = new WriteRegionTileMap().Execute(
                bounds: FarBounds,
                sheets: [TileSheet.DefaultName],
                tileAt: (_, _) => 0
            );
        }

        if (secondary)
        {
            files["Regions/back.secondary"] = new WriteSecondaryRegion().Execute(
                new WorldRegion(Name: "back", Bounds: Bounds, Layer: new SecondaryLayer()),
                sheets: [TileSheet.DefaultName],
                tiles: new Dictionary<TileCoordinate, int> { [new TileCoordinate(X: 1, Y: 1)] = TileSheet.WallTile }
            );
        }

        files["beacons.light"] = Bake(files, beacons);
        return files;
    }

    public static byte[] Zip(Dictionary<string, byte[]> files)
    {
        using var bytes = new MemoryStream();
        using (var zip = new ZipArchive(stream: bytes, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in files)
            {
                using var stream = zip.CreateEntry(name).Open();
                stream.Write(content);
            }
        }

        return bytes.ToArray();
    }

    /// <summary>The light of the world's Beacons, traced with the build's tile sheet.</summary>
    private static byte[] Bake(Dictionary<string, byte[]> files, TileCoordinate[] beacons)
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        provider.GetRequiredService<LoadLightSpreadTuning>().Execute();
        provider.GetRequiredService<LoadTileSheet>().Execute();
        var regions = provider.GetRequiredService<ParseWorldRegions>()
            .Execute(Encoding.UTF8.GetString(files["regions.json"]));
        provider.GetRequiredService<ParseWorld>().Execute(
            regions,
            regionFiles: regions.ToDictionary(
                keySelector: region => region.Name,
                elementSelector: region => files[$"Regions/{region.Name}.region"]
            ),
            beacons
        );
        var (lights, _, _, _) = provider.GetRequiredService<BakeLightCache>().Execute(beacons, previous: []);
        return provider.GetRequiredService<WriteLightCache>().Execute(lights);
    }
}
