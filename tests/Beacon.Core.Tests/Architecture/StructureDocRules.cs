namespace Beacon.Core.Tests.Architecture;

/// <summary>
/// Drift between <c>agent_docs/02_project_structure.md</c> and the repository: files of <c>src/</c> missing from the doc,
/// bullets for deleted files, leftover <c>TODO: summarize</c> placeholders, and solution projects missing from the layout
/// list of <c>00_start_here.md</c>. Each rule returns every offender it finds.
/// </summary>
internal static class StructureDocRules
{
    private const string Placeholder = "TODO: summarize";

    private static readonly Regex Bullet = new(@"^(?<indent> *)- `(?<name>[^`]+)`(?<rest>.*)$");

    private static readonly Regex ProjectPath = new(@"Project Path=""(?<path>[^""]+)""");

    public static IReadOnlyList<string> UndocumentedFiles(string doc, IEnumerable<string> files)
    {
        var documented = DocumentedFiles(doc).Select(entry => entry.Path).ToHashSet();
        return files.Where(file => !documented.Contains(file)).Select(file => $"{file} is not in the doc").ToList();
    }

    public static IReadOnlyList<string> DeletedFiles(string doc, IEnumerable<string> files)
    {
        var existing = files.ToHashSet();
        return DocumentedFiles(doc)
            .Where(entry => !existing.Contains(entry.Path))
            .Select(entry => $"{entry.Path} has a bullet but no file")
            .ToList();
    }

    public static IReadOnlyList<string> LeftoverPlaceholders(string doc) =>
        DocumentedFiles(doc)
            .Where(entry => entry.Summary.Contains(Placeholder))
            .Select(entry => $"{entry.Path} still says {Placeholder}")
            .ToList();

    public static IReadOnlyList<string> UnlistedProjects(string solution, string startHere) =>
        ProjectPath.Matches(solution)
            .Select(match => Path.GetFileNameWithoutExtension(match.Groups["path"].Value))
            .Where(project => !startHere.Contains($"`{project}") && !startHere.Contains($"/{project}/"))
            .Select(project => $"{project} is not in the layout list")
            .ToList();

    /// <summary>
    /// The files git tracks under <c>src/</c>, as relative paths with forward slashes: what
    /// <c>update-project-structure.sh</c> lists, so a file nobody has added yet does not fail the check.
    /// </summary>
    public static IReadOnlyList<string> SourceFilesOnDisk(string root)
    {
        var info = new System.Diagnostics.ProcessStartInfo(fileName: "git", arguments: "ls-files -- src")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
        };
        using var git = System.Diagnostics.Process.Start(info) ?? throw new InvalidOperationException("git did not start.");
        var output = git.StandardOutput.ReadToEnd();
        git.WaitForExit();

        const StringSplitOptions lines = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

        return output.Split(separator: '\n', options: lines)
            .Where(file => !file.EndsWith(value: ".md", comparisonType: StringComparison.Ordinal))
            .Where(file => File.Exists(Path.Combine(root, file)))
            .ToList();
    }

    /// <summary>The generated listing of the doc, folded into one path per file bullet.</summary>
    private static List<(string Path, string Summary)> DocumentedFiles(string doc)
    {
        var entries = new List<(string, string)>();
        var folders = new Stack<(int Indent, string Name)>();

        foreach (var line in doc.Split('\n'))
        {
            var match = Bullet.Match(line.TrimEnd('\r'));
            if (!match.Success)
            {
                continue;
            }

            var indent = match.Groups["indent"].Length;
            var name = match.Groups["name"].Value;
            while (folders.Count > 0 && folders.Peek().Indent >= indent)
            {
                folders.Pop();
            }

            if (name.EndsWith(value: '\\'))
            {
                folders.Push((indent, name.TrimEnd('\\')));
                continue;
            }

            var parents = folders.Reverse().Select(folder => folder.Name);
            var path = string.Join(separator: '/', values: parents.Append(name));
            entries.Add((path, match.Groups["rest"].Value));
        }

        return entries.Where(entry => entry.Item1.StartsWith(value: "src/", comparisonType: StringComparison.Ordinal))
            .ToList();
    }
}
