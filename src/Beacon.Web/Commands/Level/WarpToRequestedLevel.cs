namespace Beacon.Web.Commands.Level;

/// <summary>
/// Loads the world, the level or the enemy test map the player asked for, if any, and consumes the request. The world is
/// the last one reloaded, if any was.
/// </summary>
[ExceedsDependencyLimit("Each kind of request has its own loader, and the enemy test map is remembered for a restart.")]
public sealed class WarpToRequestedLevel(
    InputState input,
    LoadLevel loadLevel,
    LoadWorld loadWorld,
    LoadEnemyTestMap loadEnemyTestMap,
    EnemyTestState enemyTest,
    WorldReloadState reload)
{
    public void Execute()
    {
        if (input.WorldRequested)
        {
            input.WorldRequested = false;
            enemyTest.Name = null;
            loadWorld.Execute(reload.Files);
        }
        else if (input.RequestedLevel is { } number)
        {
            input.RequestedLevel = null;
            enemyTest.Name = null;
            loadLevel.Execute(number);
        }
        else if (input.RequestedEnemyTest is { } name)
        {
            input.RequestedEnemyTest = null;
            enemyTest.Name = loadEnemyTestMap.Execute(name) ? name : null;
        }
    }
}
