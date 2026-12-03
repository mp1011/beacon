namespace Beacon.Web.Commands.Level;

/// <summary>Loads a numbered level embedded in the web build, then spawns the actors and centres the camera.</summary>
public sealed class LoadLevel(
    ParseLevelMap parseLevelMap,
    ParseBitmapLevelMap parseBitmapLevelMap,
    SpawnActors spawnActors,
    CenterCameraOnPlayer centerCameraOnPlayer)
{
    public void Execute(int number)
    {
        switch (number)
        {
            case 1:
                using (var reader = new StreamReader(OpenEmbeddedLevel("level01.txt")))
                {
                    parseLevelMap.Execute(reader.ReadToEnd());
                }

                break;
            case 2:
                using (var stream = OpenEmbeddedLevel("level02.bmp"))
                using (var bytes = new MemoryStream())
                {
                    stream.CopyTo(bytes);
                    parseBitmapLevelMap.Execute(bytes.ToArray());
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(number), number, "There is no level with this number.");
        }

        spawnActors.Execute();
        centerCameraOnPlayer.Execute();
    }

    private static Stream OpenEmbeddedLevel(string name) =>
        typeof(LoadLevel).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Level '{name}' is not embedded in the web build.");
}
