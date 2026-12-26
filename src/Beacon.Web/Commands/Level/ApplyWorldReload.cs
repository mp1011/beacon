namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the fetched world, if one is waiting and the world is still loaded, and consumes it. A world that cannot be loaded
/// leaves the old one and records why. Returns whether a new world was loaded, which may use tile sheets without textures.
/// </summary>
[ExceedsDependencyLimit("Takes the fetched archive from its state, unpacks it, and loads it over the world it checks for.")]
public sealed class ApplyWorldReload(
    WorldReloadState state,
    ReadZipArchive readZipArchive,
    LoadWorldOrKeepOld loadWorldOrKeepOld,
    TileMap tileMap,
    WorldStreaming world)
{
    public bool Execute()
    {
        if (state.Archive is not { } archive)
        {
            return false;
        }

        state.Archive = null;
        if (!world.IsPlacedOn(tileMap) || state.Keep is not { } keep)
        {
            // The player left for a level while it was on its way.
            return false;
        }

        try
        {
            var files = readZipArchive.Execute(archive);
            loadWorldOrKeepOld.Execute(files, keep);
            state.Files = files;
            state.Error = null;
            return true;
        }
        catch (Exception exception)
        {
            // Whatever a half saved or broken map throws, it must not stop the frame loop.
            state.Error = exception.Message;
            return false;
        }
    }
}
