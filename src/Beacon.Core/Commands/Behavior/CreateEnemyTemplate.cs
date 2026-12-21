namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Builds the template of one enemy type: the kind's template with the type's stats parsed onto it, its sheet on the
/// Idle (or Flying) animation, and the kind's state machine, which every enemy of the type starts in
/// (<see cref="IEnemy{TSelf}.InitialState"/>). Throws <see cref="FormatException"/> for an unknown kind or bad stats.
/// </summary>
[ExceedsDependencyLimit("A stats parser and a behavior graph for each kind of enemy.")]
public sealed class CreateEnemyTemplate(
    ParseOrcStats parseOrcStats,
    BuildOrcBehavior buildOrcBehavior,
    ParseJawBatStats parseJawBatStats,
    BuildJawBatBehavior buildJawBatBehavior,
    ParseScittertoothStats parseScittertoothStats,
    BuildScittertoothBehavior buildScittertoothBehavior)
{
    public IEnemyTemplate Execute(string kind, string statsJson, SpriteSheet sheet)
    {
        switch (kind)
        {
            case EnemyKinds.Orc:
            {
                var template = new OrcTemplate();
                var orc = template.Prototype;
                orc.Sprite.Sheets = [sheet];
                orc.Sprite.Animation = EnemyAnimations.Idle;
                parseOrcStats.Execute(orc: orc, json: statsJson);
                orc.InitialState = buildOrcBehavior.Execute();
                return template;
            }
            case EnemyKinds.JawBat:
            {
                var template = new JawBatTemplate();
                var jawBat = template.Prototype;
                jawBat.Sprite.Sheets = [sheet];
                jawBat.Sprite.Animation = EnemyAnimations.Flying;
                parseJawBatStats.Execute(jawBat: jawBat, json: statsJson);
                jawBat.InitialState = buildJawBatBehavior.Execute();
                return template;
            }
            case EnemyKinds.Scittertooth:
            {
                var template = new ScittertoothTemplate();
                var scittertooth = template.Prototype;
                scittertooth.Sprite.Sheets = [sheet];
                scittertooth.Sprite.Animation = EnemyAnimations.Idle;
                parseScittertoothStats.Execute(scittertooth: scittertooth, json: statsJson);
                scittertooth.InitialState = buildScittertoothBehavior.Execute();
                return template;
            }
            default:
                throw new FormatException($"Unknown enemy kind '{kind}'.");
        }
    }
}
