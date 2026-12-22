namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public sealed class LoadEnemyArtTests : IDisposable
{
    private readonly string _content = Directory.CreateTempSubdirectory().FullName;
    private readonly WorldImages _images = new();

    public void Dispose()
    {
        _images.Dispose();
        Directory.Delete(path: _content, recursive: true);
    }

    private void Load()
    {
        var registry = new EnemyTypeRegistry();
        new ParseEnemyTypes(registry).Execute(TestContent.EnemiesJson);
        new LoadEnemyArt(registry, new ParseSpriteSheet(), loadImage: new LoadTileImage(), _images).Execute(_content);
    }

    [Fact]
    public void TakesTheFirstFrameOfTheAnimationEachKindStartsIn()
    {
        TestContent.WriteEnemies(_content);

        Load();

        Assert.Equal(expected: ["grub", "moth"], actual: _images.EnemyArt.Keys.Order());
        Assert.Equal(
            expected: new PixelRect(X: 0, Y: 0, Width: 8, Height: 9),
            actual: _images.EnemyArt["grub"].Frame.Region
        );
        Assert.Equal(
            expected: new PixelRect(X: 8, Y: 0, Width: 6, Height: 5),
            actual: _images.EnemyArt["moth"].Frame.Region
        );
        Assert.Equal(expected: new Size(width: 16, height: 18), actual: _images.EnemyArt["moth"].Sheet.Size);
        // Not held open, so that it can be redrawn while the editor is open.
        File.Delete(Path.Combine(_content, path2: "bugs.pixels.png"));
    }

    [Fact]
    public void GivesNoArtToATypeWhoseSheetLacksTheAnimation()
    {
        TestContent.WriteEnemies(_content);
        File.WriteAllText(
            path: Path.Combine(_content, path2: "bugs.pixels.json"),
            contents: """{ "animations": { "idle": { "cells": [[ { "region": "0,0,8,9", "hitbox": "0,0,8,9", "origin": "4,9" } ]] } } }"""
        );

        Load();

        Assert.Equal(expected: ["grub"], actual: _images.EnemyArt.Keys);
    }
}
