namespace Beacon.PixelSnap;

public static class Program
{
    /// <summary>Exit codes: 0 success, 1 the image could not be read or written, 2 bad arguments.</summary>
    public static int Main(string[] args)
    {
        using var provider = new ServiceCollection().AddPixelSnap().BuildServiceProvider();

        var parsed = provider.GetRequiredService<ParseArguments>().Execute(args);
        if (parsed.Options is null)
        {
            if (parsed.Error is not null)
            {
                Console.Error.WriteLine(parsed.Error);
                Console.Error.WriteLine();
                Console.Error.WriteLine(ParseArguments.Usage);
                return 2;
            }

            Console.WriteLine(ParseArguments.Usage);
            return 0;
        }

        return provider.GetRequiredService<RunPixelSnap>().Execute(parsed.Options, output: Console.Out, Console.Error);
    }
}
