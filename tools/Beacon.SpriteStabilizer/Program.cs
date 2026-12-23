namespace Beacon.SpriteStabilizer;

public static class Program
{
    /// <summary>Exit codes: 0 success, 1 a file or the recipe is missing or wrong, 2 bad arguments.</summary>
    public static int Main(string[] args)
    {
        using var provider = new ServiceCollection().AddSpriteStabilizer().BuildServiceProvider();

        var parsed = provider.GetRequiredService<ParseArguments>().Execute(args);
        if (parsed.Options is not null)
        {
            return provider.GetRequiredService<RunStabilizer>()
                .Execute(parsed.Options, output: Console.Out, Console.Error);
        }

        if (parsed.Error is null)
        {
            Console.WriteLine(ParseArguments.Usage);
            return 0;
        }

        Console.Error.WriteLine(parsed.Error);
        Console.Error.WriteLine();
        Console.Error.WriteLine(ParseArguments.Usage);
        return 2;
    }
}
