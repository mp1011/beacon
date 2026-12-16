namespace Beacon.Core.Commands.World;

/// <summary>What the readers of the world's JSON files share.</summary>
internal static class WorldJson
{
    /// <summary>The parsed text; text that is not JSON is a <see cref="FormatException"/>.</summary>
    public static JsonDocument Read(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            throw new FormatException(message: $"The file is not JSON: {exception.Message}", innerException: exception);
        }
    }
}
