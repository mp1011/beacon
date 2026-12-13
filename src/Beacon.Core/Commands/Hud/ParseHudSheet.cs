namespace Beacon.Core.Commands.Hud;

/// <summary>
/// Reads the HUD sheet's JSON, <c>regions</c> mapping each name to a <c>"X,Y,Width,Height"</c> rectangle of the image,
/// into <see cref="HudSheet"/>. Throws <see cref="FormatException"/> for a region that is not a positive rectangle.
/// </summary>
public sealed class ParseHudSheet(HudSheet sheet)
{
    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        foreach (var region in document.RootElement.GetProperty("regions").EnumerateObject())
        {
            sheet.Regions[region.Name] = ReadRect(region);
        }
    }

    private static PixelRect ReadRect(JsonProperty region)
    {
        var text = region.Value.GetString() ?? "";
        var numbers = text.Split(separator: ',', StringSplitOptions.TrimEntries).Select(int.Parse).ToArray();

        // Borders and the background are tiled, so a piece without a size would never cover its run.
        if (numbers.Length != 4 || numbers[2] < 1 || numbers[3] < 1)
        {
            throw new FormatException($"HUD region '{region.Name}' needs X,Y,Width,Height with a size, not '{text}'.");
        }

        return new PixelRect(X: numbers[0], Y: numbers[1], Width: numbers[2], Height: numbers[3]);
    }
}
