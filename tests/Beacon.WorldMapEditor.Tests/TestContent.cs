namespace Beacon.WorldMapEditor.Tests;

/// <summary>Writes content folders of the tests' own choosing for the editor to open.</summary>
internal static class TestContent
{
    /// <summary>Writes a Beacon sheet whose base is 10 by 12 and whose crystal has two frames, the first 4 by 6.</summary>
    public static void WriteBeaconArt(string content)
    {
        const string json = """
            { "animations": {
                "crystal": { "cells": [[
                    { "region": "1,2,4,6", "hitbox": "0,0,4,6", "origin": "2,6" },
                    { "region": "0,0,1,1", "hitbox": "0,0,1,1", "origin": "0,0" }
                ]] },
                "base": { "cells": [[ { "region": "2,3,10,12", "hitbox": "0,0,10,12", "origin": "4,5" } ]] }
            } }
            """;
        File.WriteAllText(path: Path.Combine(content, path2: "beacon.pixels.json"), contents: json);
        using var sheet = new Bitmap(width: 16, height: 16);
        sheet.Save(filename: Path.Combine(content, path2: "beacon.pixels.png"), format: ImageFormat.Png);
    }

    /// <summary>Writes a tile sheet description of one solid tile and one platform.</summary>
    public static void WriteTileSheet(string content) => File.WriteAllText(
        path: Path.Combine(content, path2: "tiles.pixels.json"),
        contents: """{ "AA": { "type": "solid" }, "AB": { "type": "platform" } }"""
    );

    /// <summary>Writes the files the editor opens, with no regions file unless given one.</summary>
    public static void Write(string content, string? regions, string? beacons = null)
    {
        var config = Directory.CreateDirectory(Path.Combine(content, path2: "Config")).FullName;
        File.WriteAllText(path: Path.Combine(config, "dark_level_bands.json"), contents: TestEditing.BandsJson());
        WriteBeaconArt(content);
        WriteTileSheet(content);
        WriteEnemies(content);
        if (beacons is not null)
        {
            var folder = Directory.CreateDirectory(Path.Combine(content, path2: "World")).FullName;
            File.WriteAllText(path: Path.Combine(folder, "beacons.json"), contents: beacons);
        }

        File.WriteAllText(
            path: Path.Combine(config, "world_generation.json"),
            contents: new FormatWorldGenerationSettings().Execute(TestWorlds.Settings())
        );
        using var sheet = new Bitmap(width: 128, height: 32);
        sheet.Save(filename: Path.Combine(content, path2: "tiles.pixels.png"), format: ImageFormat.Png);
        if (regions is not null)
        {
            var world = Directory.CreateDirectory(Path.Combine(content, path2: "World")).FullName;
            File.WriteAllText(path: Path.Combine(world, "regions.json"), contents: regions);
        }
    }

    /// <summary>
    /// Two enemy types of the tests' own choosing, <c>grub</c> (an orc) and <c>moth</c> (a JawBat), whose sheet and picture
    /// are both <c>bugs</c>.
    /// </summary>
    public const string EnemiesJson = """
        { "types": [
          { "name": "grub", "kind": "orc", "stats": "g.json", "sheet": "bugs.pixels.json", "image": "bugs.pixels.png", "marker": "G", "colour": "000001" },
          { "name": "moth", "kind": "jawbat", "stats": "m.json", "sheet": "bugs.pixels.json", "image": "bugs.pixels.png", "marker": "M", "colour": "000002" }
        ] }
        """;

    /// <summary>Writes <see cref="EnemiesJson"/>, and the sheet and picture it names, into a content folder.</summary>
    public static void WriteEnemies(string content)
    {
        var config = Directory.CreateDirectory(Path.Combine(content, path2: "Config")).FullName;
        File.WriteAllText(path: Path.Combine(config, path2: "enemies.json"), contents: EnemiesJson);
        const string sheet = """
            { "animations": {
                "flying": { "cells": [[ { "region": "8,0,6,5", "hitbox": "0,0,6,5", "origin": "3,2" } ]] },
                "idle": { "cells": [[
                    { "region": "0,0,8,9", "hitbox": "1,1,6,8", "origin": "4,9" },
                    { "region": "0,9,8,9", "hitbox": "1,1,6,8", "origin": "4,9" }
                ]] }
            } }
            """;
        File.WriteAllText(path: Path.Combine(content, path2: "bugs.pixels.json"), contents: sheet);
        using var picture = new Bitmap(width: 16, height: 18);
        picture.Save(filename: Path.Combine(content, path2: "bugs.pixels.png"), format: ImageFormat.Png);
    }
}
