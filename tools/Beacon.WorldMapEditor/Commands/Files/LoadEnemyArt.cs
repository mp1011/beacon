namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Loads the art of each enemy type of the registry: the first frame of the animation it starts in and the image it is cut
/// from. A type whose sheet lacks that animation gets none.
/// </summary>
public sealed class LoadEnemyArt(
    EnemyTypeRegistry registry,
    ParseSpriteSheet parseSpriteSheet,
    LoadTileImage loadImage,
    WorldImages images)
{
    public void Execute(string contentDirectory)
    {
        foreach (var old in images.EnemyArt.Values)
        {
            old.Sheet.Dispose();
        }

        images.EnemyArt.Clear();
        foreach (var type in registry.Types)
        {
            var sheet = parseSpriteSheet.Execute(File.ReadAllText(Path.Combine(contentDirectory, type.SheetFile)));
            var frames = new ActorSprite { Sheets = [sheet] }.FramesOf(EnemyKinds.StartAnimation(type.Kind));
            if (frames.Count > 0)
            {
                images.EnemyArt[type.Name] = new EnemyArt(
                    Sheet: loadImage.Execute(Path.Combine(contentDirectory, type.ImageFile)),
                    Frame: frames[0]
                );
            }
        }
    }
}
