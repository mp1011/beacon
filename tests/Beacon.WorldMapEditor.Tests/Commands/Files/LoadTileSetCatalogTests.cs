namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class LoadTileSetCatalogTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(path: _content, recursive: true);

    private void Write(string name, string json, bool picture = true)
    {
        File.WriteAllText(path: Path.Combine(_content, name + ".pixels.json"), contents: json);
        if (picture)
        {
            using var sheet = new Bitmap(width: 32, height: 16);
            sheet.Save(filename: Path.Combine(_content, name + ".pixels.png"), format: ImageFormat.Png);
        }
    }

    [Fact]
    public void OffersOnlyValidTileSetsWithTilesFirst()
    {
        const string cells = """{ "AA": { "type": "solid" }, "AB": { "type": "water" } }""";
        Write(name: "tiles", json: cells);
        Write(name: "temple", json: cells);
        Write(name: "rock", json: cells);
        // A sprite sheet, a HUD-style sheet, a set without its picture, an empty one and a broken one.
        Write(name: "orc", json: """{ "animations": { "idle": { "cells": [] } } }""");
        Write(name: "hud", json: """{ "health": { "region": "0,0,8,8" } }""");
        Write(name: "nopicture", json: cells, picture: false);
        Write(name: "empty", json: "{}");
        Write(name: "broken", json: "{ not json");
        var tileMap = new TileMap();
        var parse = new ParseTileSheet(tileMap);
        parse.Execute(name: "tiles", image: "tiles.pixels.png", json: cells);
        var state = new EditorState();
        using var images = new WorldImages();

        new LoadTileSetCatalog(
            tileMap,
            parseTileSheet: parse,
            images,
            loadImage: new LoadTileImage()
        ).Execute(state, contentDirectory: _content);

        Assert.Equal(expected: ["tiles", "rock", "temple"], actual: state.TileSetNames);
        Assert.Equal(expected: ["rock", "temple", "tiles"], actual: state.TileSets.Keys.Order());
        Assert.Equal(expected: ["rock", "temple"], actual: images.TileSetImages.Keys.Order());
        Assert.Equal(expected: ["rock", "temple", "tiles"], actual: tileMap.Sheets.Keys.Order());
    }
}
