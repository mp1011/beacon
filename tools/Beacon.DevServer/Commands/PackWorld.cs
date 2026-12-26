namespace Beacon.DevServer.Commands;

/// <summary>
/// Brings the world's light cache up to date (see <see cref="BakeWorldLight"/>) and returns a zip of the world's files by
/// their path in <c>World/</c>: regions, Beacons, region and Secondary Region files, and the light. Throws as
/// <see cref="BakeWorldLight"/> does for a world that cannot be loaded.
/// </summary>
public sealed class PackWorld
{
    /// <summary>Two requests at once would write the cache over each other.</summary>
    private readonly Lock _gate = new();

    public byte[] Execute(string contentFolder)
    {
        lock (_gate)
        {
            // A fresh set of Models each time, so nothing of an earlier world is left over.
            using var provider = new ServiceCollection().AddBeaconCore().AddLightBaker().BuildServiceProvider();
            provider.GetRequiredService<BakeWorldLight>().Execute(contentFolder);
            return Zip(Path.Combine(contentFolder, path2: "World"));
        }
    }

    private static byte[] Zip(string folder)
    {
        var regions = Path.Combine(folder, path2: "Regions");
        var files = Directory.GetFiles(path: folder, searchPattern: "*.json")
            .Append(Path.Combine(folder, path2: "beacons.light"))
            .Concat(Directory.GetFiles(path: regions, searchPattern: "*.region"))
            .Concat(Directory.GetFiles(path: regions, searchPattern: "*.secondary"));

        using var bytes = new MemoryStream();
        using (var zip = new ZipArchive(stream: bytes, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var file in files)
            {
                // Stored as it is: it only crosses the local machine.
                var name = Path.GetRelativePath(relativeTo: folder, path: file).Replace(oldChar: '\\', newChar: '/');
                using var stream = zip.CreateEntry(entryName: name, CompressionLevel.NoCompression).Open();
                stream.Write(File.ReadAllBytes(file));
            }
        }

        return bytes.ToArray();
    }
}
