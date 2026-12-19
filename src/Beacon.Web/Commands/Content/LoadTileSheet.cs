namespace Beacon.Web.Commands.Content;

/// <summary>
/// Loads embedded tile sheets, which must happen before any level or world is placed. Each is <c>&lt;name&gt;.pixels.json</c>
/// with its <c>&lt;name&gt;.pixels.png</c>. With no names it loads <c>tiles</c>, the one sheet of the levels. Throws
/// <see cref="InvalidOperationException"/> naming a sheet that is not embedded, and <see cref="FormatException"/> naming one
/// that is broken.
/// </summary>
public sealed class LoadTileSheet(ParseTileSheet parseTileSheet, OpenEmbeddedResource openEmbeddedResource)
{
    public void Execute(IEnumerable<string>? names = null)
    {
        foreach (var name in names ?? [TileSheet.DefaultName])
        {
            try
            {
                using var reader = new StreamReader(openEmbeddedResource.Execute($"{name}.pixels.json"));
                parseTileSheet.Execute(name, image: $"{name}.pixels.png", json: reader.ReadToEnd());
            }
            catch (Exception exception) when (exception is InvalidOperationException or FormatException or System.Text.Json.JsonException)
            {
                throw new FormatException(
                    message: $"The tile set '{name}' cannot be loaded. {exception.Message}",
                    innerException: exception
                );
            }
        }
    }
}
