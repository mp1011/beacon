namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>Loads the Beacon's art: the first frame of each of its parts from <c>beacon.pixels.json</c> and the image they are cut from.</summary>
public sealed class LoadBeaconArt(ParseSpriteSheet parseSpriteSheet, LoadTileImage loadImage, WorldImages images)
{
    public void Execute(string contentDirectory)
    {
        var json = File.ReadAllText(Path.Combine(contentDirectory, path2: "beacon.pixels.json"));
        var sheet = parseSpriteSheet.Execute(json);

        // The parts and their places are the game's own.
        var beacon = new LevelBeacon(tile: default, active: false);
        var foot = LevelBeacon.FootFromTileCentre;
        images.BeaconSheet?.Dispose();
        images.BeaconSheet = loadImage.Execute(Path.Combine(contentDirectory, path2: "beacon.pixels.png"));
        images.BeaconParts =
        [
            .. beacon.Parts.Select(part => new BeaconArtPart(
                Frame: sheet.Animations[part.Sprite.Animation][0][0],
                FromTileCentre: new PixelPoint(X: foot.X + part.Offset.X, Y: foot.Y + part.Offset.Y)
            )),
        ];
    }
}
