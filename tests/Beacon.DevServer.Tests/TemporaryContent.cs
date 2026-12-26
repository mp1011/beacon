namespace Beacon.DevServer.Tests;

/// <summary>A small saved world in a temporary content folder, deleted when disposed.</summary>
public sealed class TemporaryContent : IDisposable
{
    public string Folder { get; } = Directory.CreateTempSubdirectory().FullName;

    public TemporaryContent()
    {
        Directory.CreateDirectory(Path.Combine(Folder, path2: "World", path3: "Regions"));
        Directory.CreateDirectory(Path.Combine(Folder, path2: "Config"));
        Write(
            name: "Config/light_spread.json",
            text: """{ "absorption": 0.01, "distanceScale": 10, "tolerance": 0.0001, "maxIterations": 200 }"""
        );
        Write(
            name: "Config/enemies.json",
            text: """
            { "types": [
              { "name": "orc", "kind": "orc", "stats": "o.json", "sheet": "o.json", "image": "o.png", "marker": "N", "colour": "000080" }
            ] }
            """
        );
        Write(name: "tiles.pixels.json", text: """{ "AH": { "type": "solid" } }""");
        Write(name: "World/regions.json", text: """{ "regions": { "home": "0,0,20,20" } }""");
        Write(name: "World/beacons.json", text: """{ "beacons": [ "5,5" ] }""");
        WriteHome();
    }

    public void Write(string name, string text) => File.WriteAllText(Path.Combine(Folder, name), contents: text);

    /// <summary>The 20x20 home region, empty but for the given world tiles.</summary>
    public void WriteHome(params Point[] solid) => WriteRegion(name: "home", x: 0, solid);

    /// <summary>A 20x20 region file at the given column, empty but for the given world tiles.</summary>
    public void WriteRegion(string name, int x, params Point[] solid) => File.WriteAllBytes(
        path: Path.Combine(Folder, path2: "World", path3: $"Regions/{name}.region"),
        bytes: new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: x, y: 0, width: 20, height: 20),
            sheets: [TileSheet.DefaultName],
            tileAt: (tileX, tileY) => solid.Contains(new Point(tileX, tileY)) ? TileSheet.WallTile : 0
        )
    );

    public void Dispose() => Directory.Delete(path: Folder, recursive: true);
}
