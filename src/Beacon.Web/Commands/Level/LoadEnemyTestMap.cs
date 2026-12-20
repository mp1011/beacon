namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the enemy test map of the named enemy type (see <see cref="BuildEnemyTestMap"/>), then starts it. An unknown
/// name loads nothing and returns false.
/// </summary>
public sealed class LoadEnemyTestMap(
    BuildEnemyTestMap buildEnemyTestMap,
    ParseLevelMap parseLevelMap,
    LoadTileSheet loadTileSheet,
    StartLevel startLevel)
{
    public bool Execute(string name)
    {
        if (buildEnemyTestMap.Execute(name) is not { } text)
        {
            return false;
        }

        loadTileSheet.Execute();
        parseLevelMap.Execute(text);
        startLevel.Execute();
        return true;
    }
}
