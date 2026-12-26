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
    public void WriteHome(params Point[] solid) => File.WriteAllBytes(
        path: Path.Combine(Folder, path2: "World", path3: "Regions/home.region"),
        bytes: new WriteRegionTileMap().Execute(
            bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20),
            sheets: [TileSheet.DefaultName],
            tileAt: (x, y) => solid.Contains(new Point(x, y)) ? TileSheet.WallTile : 0
        )
    );

    public void Dispose() => Directory.Delete(path: Folder, recursive: true);
}
