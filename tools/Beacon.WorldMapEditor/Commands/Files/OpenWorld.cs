namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Loads the tile sheet art and the regions of <c>World/regions.json</c>, if there are any, and generates the world from
/// <c>Config/world_generation.json</c>.
/// </summary>
public sealed class OpenWorld(
    ParseWorldGenerationSettings parseSettings,
    GenerateWorld generateWorld,
    WorldImages images,
    ParseWorldRegions parseRegions)
{
    public void Execute(EditorState state, string contentDirectory)
    {
        var configPath = Path.Combine(contentDirectory, path2: "Config", path3: "world_generation.json");
        var settings = parseSettings.Execute(File.ReadAllText(configPath));

        var regionsPath = Path.Combine(contentDirectory, path2: "World", path3: "regions.json");
        var regions = ReadRegions(regionsPath);

        // Copied, so that the file is not held open.
        using (var sheet = Image.FromFile(Path.Combine(contentDirectory, path2: "tiles.pixels.png")))
        {
            images.TileSheet?.Dispose();
            images.TileSheet = new Bitmap(sheet);
        }

        generateWorld.Execute(state, settings);
        state.ConfigPath = configPath;
        state.Dirty = false;
        state.Rejected.Clear();
        state.RegionsPath = regionsPath;
        state.Regions.Clear();
        state.Regions.AddRange(regions);
        state.SelectedRegion = -1;
        state.Drag = null;
        state.Ghost = null;
    }

    private List<WorldRegion> ReadRegions(string path)
    {
        if (!File.Exists(path))
        {
            return [];
        }

        try
        {
            return parseRegions.Execute(File.ReadAllText(path));
        }
        catch (FormatException exception)
        {
            throw new FormatException(
                message: $"{path} cannot be loaded. {exception.Message}",
                innerException: exception
            );
        }
    }
}
