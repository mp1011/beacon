namespace Beacon.Core.Tests.Architecture;

/// <summary>
/// Every project under <c>src/</c> or <c>tools/</c> needs a coding guidelines class (a file ending in
/// <c>CodingGuidelines.cs</c>) in its test project, <c>tests/&lt;Project&gt;.Tests</c>, unless it is exempted with a reason.
/// </summary>
internal static class GuidelinesCoverageRules
{
    private const string Suffix = "CodingGuidelines.cs";

    public static IReadOnlyList<string> Violations(string root, IReadOnlyDictionary<string, string> exemptions)
    {
        if (!File.Exists(Path.Combine(root, "Beacon.slnx")))
        {
            throw new InvalidOperationException($"{root} is not the repository root: it has no Beacon.slnx.");
        }

        var offenders = exemptions
            .Where(entry => string.IsNullOrWhiteSpace(entry.Value))
            .Select(entry => $"the exemption for {entry.Key} has no reason")
            .ToList();

        foreach (var project in Projects(root).Where(project => !exemptions.ContainsKey(project)))
        {
            var tests = Path.Combine(root, "tests", project + ".Tests");
            if (!Directory.Exists(tests) || !GuidelinesFiles(tests).Any())
            {
                offenders.Add($"{project} has no *{Suffix} in tests/{project}.Tests");
            }
        }

        return offenders;
    }

    private static IEnumerable<string> Projects(string root) =>
        new[] { "src", "tools" }
            .Select(folder => Path.Combine(root, path2: folder))
            .Where(Directory.Exists)
            .SelectMany(Directory.GetDirectories)
            .Where(directory => File.Exists(Path.Combine(directory, Path.GetFileName(directory) + ".csproj")))
            .Select(directory => Path.GetFileName(directory))
            .Order(StringComparer.Ordinal);

    private static IEnumerable<string> GuidelinesFiles(string tests) =>
        Directory.EnumerateFiles(path: tests, searchPattern: "*" + Suffix, SearchOption.AllDirectories)
            .Where(file => !file.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"));
}
