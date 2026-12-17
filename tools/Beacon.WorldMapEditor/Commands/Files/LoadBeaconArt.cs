namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>Loads the Beacon's art: the first idle frame of <c>beacon.pixels.json</c> and the image it is cut from.</summary>
public sealed class LoadBeaconArt(ParseSpriteSheet parseSpriteSheet, WorldImages images)
{
    public void Execute(string contentDirectory)
    {
        var json = File.ReadAllText(Path.Combine(contentDirectory, path2: "beacon.pixels.json"));
        var frame = parseSpriteSheet.Execute(json).Animations[BeaconAnimations.Idle][0][0];

        // Copied, so that the file is not held open.
        using var sheet = Image.FromFile(Path.Combine(contentDirectory, path2: "beacon.pixels.png"));
        images.BeaconSheet?.Dispose();
        images.BeaconSheet = new Bitmap(sheet);
        images.BeaconFrame = frame;
    }
}
