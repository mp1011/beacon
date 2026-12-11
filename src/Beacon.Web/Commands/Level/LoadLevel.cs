namespace Beacon.Web.Commands.Level;

/// <summary>Loads a numbered level embedded in the web build, then starts it (actors, camera and light).</summary>
public sealed class LoadLevel(
    ParseLevelMap parseLevelMap,
    ParseBitmapLevelMap parseBitmapLevelMap,
    StartLevel startLevel,
    OpenEmbeddedResource openEmbeddedResource)
{
    public void Execute(int number)
    {
        switch (number)
        {
            case 1:
                using (var reader = new StreamReader(openEmbeddedResource.Execute("level01.txt")))
                {
                    parseLevelMap.Execute(reader.ReadToEnd());
                }

                break;
            case 2:
                using (var stream = openEmbeddedResource.Execute("level02.bmp"))
                using (var bytes = new MemoryStream())
                {
                    stream.CopyTo(bytes);
                    parseBitmapLevelMap.Execute(bytes.ToArray());
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(
                    paramName: nameof(number),
                    actualValue: number,
                    message: "There is no level with this number."
                );
        }

        startLevel.Execute();
    }
}
