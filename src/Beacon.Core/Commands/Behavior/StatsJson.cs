namespace Beacon.Core.Commands.Behavior;

/// <summary>Reads whole-number tuning values out of a stats JSON object, rejecting any below its minimum.</summary>
internal static class StatsJson
{
    public static int ReadInt(JsonElement root, string owner, string name, int min)
    {
        var value = root.GetProperty(name).GetInt32();
        if (value < min)
        {
            throw new FormatException($"{owner} '{name}' must be at least {min} ({value}).");
        }

        return value;
    }
}
