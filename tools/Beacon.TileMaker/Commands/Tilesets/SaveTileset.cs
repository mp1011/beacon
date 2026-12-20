namespace Beacon.TileMaker.Commands.Tilesets;

public sealed class SaveTileset
{
    /// <summary>
    /// Writes the PNG and sibling .json as a pair. Both are staged first, so a failure leaves any existing pair
    /// untouched and the in-memory sheet unchanged, allowing a retry. Throws on failure.
    /// </summary>
    public void Execute(TilesetSheet sheet, string pngPath)
    {
        var jsonPath = Path.ChangeExtension(pngPath, extension: ".json");
        var stamp = Guid.NewGuid().ToString("N");
        string[] staged = [pngPath + ".new" + stamp, jsonPath + ".new" + stamp];
        string[] backups = [pngPath + ".old" + stamp, jsonPath + ".old" + stamp];
        string[] targets = [pngPath, jsonPath];
        var moved = new List<int>();
        try
        {
            sheet.Image.Save(filename: staged[0], format: ImageFormat.Png);
            var root = new JsonObject();
            foreach (var (key, value) in sheet.Metadata) root[key] = value.DeepClone();
            foreach (var (key, value) in sheet.Unrelated) root[key] = value.DeepClone();
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path: staged[1], contents: root.ToJsonString(options));
            for (var i = 0; i < 2; i++)
            {
                if (File.Exists(targets[i])) File.Move(sourceFileName: targets[i], destFileName: backups[i]);
                moved.Add(i);
                File.Move(sourceFileName: staged[i], destFileName: targets[i]);
            }
        }
        catch
        {
            // Restore whatever was displaced so the old pair stays consistent.
            foreach (var i in moved)
            {
                if (File.Exists(targets[i])) File.Delete(path: targets[i]);
                if (File.Exists(backups[i])) File.Move(sourceFileName: backups[i], destFileName: targets[i]);
            }
            throw;
        }
        finally
        {
            foreach (var leftover in staged.Concat(backups)) if (File.Exists(leftover)) File.Delete(path: leftover);
        }
        sheet.PngPath = pngPath;
    }
}
