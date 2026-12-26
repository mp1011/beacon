namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// The lines of help to show while the world is loaded, top to bottom: why the last reload failed, if it did, wrapped to
/// the width, then the reload key or that a reload is under way. None while a level is loaded.
/// </summary>
public sealed class ListWorldHelpLines(WorldReloadState state, TileMap tileMap, WorldStreaming world)
{
    private const string Key = "Alt + M: reload map";
    private const string Busy = "Reloading map...";

    /// <param name="measure">The width of a text.</param>
    public IReadOnlyList<string> Execute(Func<string, int> measure, int maxWidth)
    {
        if (!world.IsPlacedOn(tileMap))
        {
            return [];
        }

        var last = state.Requested || state.Fetching ? Busy : Key;
        return state.Error is { } error ? [.. Wrap(text: error, measure, maxWidth), last] : [last];
    }

    /// <summary>Breaks a text between words, and inside a word only when it is wider than a line by itself.</summary>
    private static List<string> Wrap(string text, Func<string, int> measure, int maxWidth)
    {
        var lines = new List<string>();
        var line = "";
        foreach (var word in text.Split(separator: (char[]?)null, options: StringSplitOptions.RemoveEmptyEntries))
        {
            var longer = line.Length == 0 ? word : $"{line} {word}";
            if (measure(longer) <= maxWidth)
            {
                line = longer;
                continue;
            }

            if (line.Length > 0)
            {
                lines.Add(line);
            }

            line = word;
            while (line.Length > 1 && measure(line) > maxWidth)
            {
                var length = line.Length - 1;
                while (length > 1 && measure(line[..length]) > maxWidth)
                {
                    length--;
                }

                lines.Add(line[..length]);
                line = line[length..];
            }
        }

        if (line.Length > 0)
        {
            lines.Add(line);
        }

        return lines;
    }
}
