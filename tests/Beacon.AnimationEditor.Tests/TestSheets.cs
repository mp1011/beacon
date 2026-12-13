namespace Beacon.AnimationEditor.Tests;

/// <summary>Hand-built editor state for the Command tests.</summary>
internal static class TestSheets
{
    /// <summary>Region (20,10,32,48), hitbox (10,22,12,24), origin (16,48): the hitbox spans sheet x 30..42, y 32..56.</summary>
    public static SpriteFrame Frame { get; } = new(
        Region: new PixelRect(X: 20, Y: 10, Width: 32, Height: 48),
        Hitbox: new PixelRect(X: 10, Y: 22, Width: 12, Height: 24),
        Origin: new PixelPoint(X: 16, Y: 48)
    );

    /// <summary><see cref="Frame"/> with a damage hitbox at sheet x 43..49, y 20..28 (screen 430..490, 200..280).</summary>
    public static SpriteFrame SwordFrame { get; } = Frame with { DamageHitbox = new PixelRect(
        X: 23,
        Y: 10,
        Width: 6,
        Height: 8
    ) };

    /// <summary><see cref="Frame"/> with a weakspot hitbox at sheet x 43..49, y 20..28, as <see cref="SwordFrame"/>.</summary>
    public static SpriteFrame WeakFrame { get; } = Frame with { WeakspotHitbox = SwordFrame.DamageHitbox };

    /// <summary>
    /// 10 screen pixels a sheet pixel, sheet (0,0) at screen (0,0): the region's edges are at screen x 200 and 520, y 100
    /// and 580; the hitbox's at x 300 and 420, y 320 and 560.
    /// </summary>
    public static FrameView View { get; } = new(Scale: 10, OriginX: 0, OriginY: 0);

    /// <summary>One animation "walk" of the given frames (default: three copies of <see cref="Frame"/>) on a 128x192 sheet.</summary>
    public static EditorState State(EditMode mode = EditMode.None, params SpriteFrame[] frames)
    {
        var animations = new OrderedDictionary<string, List<List<SpriteFrame>>>
        {
            ["idle"] = [[Frame]],
            ["walk"] = [frames.Length > 0 ? [.. frames] : [Frame, Frame, Frame]],
        };

        return new EditorState
        {
            Document = new AnimationDocument(path: "unused.json", animations),
            ImageSize = new Size(width: 128, height: 192),
            AnimationName = "walk",
            Mode = mode,
        };
    }

    /// <summary>A sheet JSON with the given animations, each of two 32x48 frames side by side.</summary>
    public static string Json(params string[] animations) =>
        $$"""{ "animations": { {{string.Join(separator: ',', values: animations.Select(Animation))}} } }""";

    private static string Animation(string name) =>
        $$"""
        "{{name}}": { "cells": [[
            { "region": "0,0,32,48", "hitbox": "10,22,12,24", "origin": "16,46" },
            { "region": "32,0,32,48", "hitbox": "10,22,12,24", "origin": "16,46" }
        ]] }
        """;
}
