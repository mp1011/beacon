namespace Beacon.Core.Tests;

internal static class TestRosters
{
    /// <summary>A roster holding exactly these orcs.</summary>
    public static EnemyRoster Of(params Orc[] orcs)
    {
        var roster = new EnemyRoster();
        roster.Orcs.AddRange(orcs);
        return roster;
    }

    /// <summary>A roster holding exactly these JawBats.</summary>
    public static EnemyRoster OfJawBats(params JawBat[] jawBats)
    {
        var roster = new EnemyRoster();
        roster.JawBats.AddRange(jawBats);
        return roster;
    }
}

internal static class TestRosterExtensions
{
    /// <summary>Adds a default orc, running the provider's orc machine, to its roster and returns it.</summary>
    public static Orc AddOrc(this IServiceProvider provider)
    {
        var orc = new OrcTemplate().Create();
        orc.InitialState = provider.GetRequiredService<BuildOrcBehavior>().Execute();
        provider.GetRequiredService<EnemyRoster>().Orcs.Add(orc);
        return orc;
    }

    /// <summary>Adds a default Scittertooth, running the provider's Scittertooth machine, to its roster and returns it.</summary>
    public static Scittertooth AddScittertooth(this IServiceProvider provider)
    {
        var scittertooth = new ScittertoothTemplate().Create();
        scittertooth.InitialState = provider.GetRequiredService<BuildScittertoothBehavior>().Execute();
        provider.GetRequiredService<EnemyRoster>().Scittertooths.Add(scittertooth);
        return scittertooth;
    }

    /// <summary>Adds a default JawBat, running the provider's JawBat machine, to its roster and returns it.</summary>
    public static JawBat AddJawBat(this IServiceProvider provider)
    {
        var jawBat = new JawBatTemplate().Create();
        jawBat.InitialState = provider.GetRequiredService<BuildJawBatBehavior>().Execute();
        provider.GetRequiredService<EnemyRoster>().JawBats.Add(jawBat);
        return jawBat;
    }
}
