namespace Beacon.RegionEditor.Tests;

/// <summary>Hand-built editor state for the Command tests.</summary>
internal static class TestSheets
{
    /// <summary>Sheet x 10..20, y 10..18: screen x 100..200, y 100..180 in <see cref="View"/>.</summary>
    public static PixelRect First { get; } = new(X: 10, Y: 10, Width: 10, Height: 8);

    /// <summary>Sheet x 30..36, y 10..16: screen x 300..360, y 100..160 in <see cref="View"/>.</summary>
    public static PixelRect Second { get; } = new(X: 30, Y: 10, Width: 6, Height: 6);

    /// <summary>10 screen pixels a sheet pixel, sheet (0,0) at screen (0,0).</summary>
    public static SheetView View { get; } = new(Scale: 10, OriginX: 0, OriginY: 0);

    /// <summary>Regions "first" and "second" on a 64x48 sheet.</summary>
    public static EditorState State(int selected = -1) => new()
    {
        Document = new RegionDocument(
            path: "unused.json",
            regions: [new NamedRegion(Name: "first", Rect: First), new NamedRegion(Name: "second", Rect: Second)]
        ),
        ImageSize = new Size(width: 64, height: 48),
        SelectedIndex = selected,
    };

    /// <summary>A directory of its own under the temp folder, deleted on dispose.</summary>
    public sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory("region-editor-").FullName;

        public string File(string name, string? text = null)
        {
            var path = System.IO.Path.Combine(Path, name);
            if (text is not null)
            {
                System.IO.File.WriteAllText(path, contents: text);
            }

            return path;
        }

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
