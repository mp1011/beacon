namespace Beacon.RegionEditor.Commands.Files;

/// <summary>
/// Reads a region sheet's JSON into the editor with nothing selected, using the game's own reader. Throws
/// <see cref="FormatException"/> for a file holding anything but <c>regions</c>, which a save would lose.
/// </summary>
public sealed class OpenRegionDocument
{
    public void Execute(EditorState state, string jsonPath, Size imageSize)
    {
        var json = File.ReadAllText(jsonPath);
        using var file = JsonDocument.Parse(json);
        var properties = file.RootElement.EnumerateObject().Select(property => property.Name).ToList();
        if (properties is not ["regions"])
        {
            throw new FormatException($"{jsonPath} is not a region sheet: it must hold \"regions\" and nothing else.");
        }

        var sheet = new HudSheet();
        new ParseHudSheet(sheet).Execute(json);

        // The parsed sheet is keyed without order; the file's own order is kept so a save does not reorder it.
        var regions = file.RootElement.GetProperty("regions")
            .EnumerateObject()
            .Select(region => new NamedRegion(region.Name, Rect: sheet.Regions[region.Name]))
            .ToList();

        state.Document = new RegionDocument(jsonPath, regions);
        state.ImageSize = imageSize;
        state.SelectedIndex = -1;
        state.NewRect = null;
        state.Drag = null;
        state.Dirty = false;
    }
}
