namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes edited Dark Level bounds back to <c>dark_level_bands.json</c>, changing only each band's <c>upToDistance</c> in the
/// file as it is now and keeping its line endings. Does nothing if no bound was edited. Throws <see cref="IOException"/>
/// if the file is no longer one it can update.
/// </summary>
public sealed class SaveDarkLevelBands(DarkLevelBands darkLevelBands)
{
    private static readonly JsonSerializerOptions Format = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public void Execute(EditorState state)
    {
        if (!state.DarkBandsEdited)
        {
            return;
        }

        var before = File.ReadAllText(state.DarkBandsPath);
        string json;
        try
        {
            json = WithBounds(before);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
        {
            throw new IOException(
                message: $"{state.DarkBandsPath} cannot be updated. {exception.Message}",
                innerException: exception
            );
        }

        File.WriteAllText(
            path: state.DarkBandsPath,
            contents: before.Contains("\r\n") ? json.ReplaceLineEndings("\r\n") : json
        );
        state.DarkBandsEdited = false;
    }

    /// <summary>The file's text with each bound replaced; every other value stays as it was written.</summary>
    private string WithBounds(string text)
    {
        var root = JsonNode.Parse(text);
        var bands = root?["bands"]?.AsArray();
        if (bands?.Count != darkLevelBands.Bands.Count)
        {
            throw new FormatException($"It does not hold {darkLevelBands.Bands.Count} bands.");
        }

        foreach (var (node, band) in bands.Zip(darkLevelBands.Bands))
        {
            if (band.UpToDistance is { } bound)
            {
                node!["upToDistance"] = bound;
            }
        }

        return root!.ToJsonString(Format) + (text.EndsWith('\n') ? "\n" : "");
    }
}
