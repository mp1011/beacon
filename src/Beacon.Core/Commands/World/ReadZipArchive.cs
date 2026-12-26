namespace Beacon.Core.Commands.World;

/// <summary>Reads the files of a zip archive, keyed by their path in it.</summary>
public sealed class ReadZipArchive
{
    public Dictionary<string, byte[]> Execute(byte[] archive)
    {
        using var zip = new ZipArchive(stream: new MemoryStream(archive), ZipArchiveMode.Read);
        return zip.Entries.ToDictionary(
            keySelector: entry => entry.FullName,
            elementSelector: entry =>
            {
                using var stream = entry.Open();
                using var bytes = new MemoryStream();
                stream.CopyTo(bytes);
                return bytes.ToArray();
            }
        );
    }
}
