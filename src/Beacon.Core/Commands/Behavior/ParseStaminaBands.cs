namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the stamina bands JSON (<c>{ "bands": [ { "upToDistance": 20, "limit": 40 }, ..., { "limit": 200 } ] }</c>)
/// into <see cref="StaminaBands"/>. Throws <see cref="FormatException"/> when the bounds do not ascend or a band other
/// than the last has no bound.
/// </summary>
public sealed class ParseStaminaBands(StaminaBands staminaBands)
{
    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var bands = new List<StaminaBand>();
        foreach (var band in document.RootElement.GetProperty("bands").EnumerateArray())
        {
            var hasBound = band.TryGetProperty(propertyName: "upToDistance", value: out var upTo);
            float? bound = hasBound ? upTo.GetSingle() : null;
            if (bands.Count > 0 && (bands[^1].UpToDistance is not { } previous || bound <= previous))
            {
                throw new FormatException(
                    "Stamina band bounds must ascend, and only the last band may leave out upToDistance."
                );
            }

            bands.Add(new StaminaBand(UpToDistance: bound, Limit: band.GetProperty("limit").GetInt32()));
        }

        staminaBands.Bands = bands;
    }
}
