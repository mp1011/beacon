namespace Beacon.Core.Tests.Architecture;

/// <summary>The structure doc rules, checked against hand-built docs and file lists, then the real repository.</summary>
public class StructureDocRuleDetection
{
    private const string Doc = """
        - `src\`
          - `Beacon.Core\`
            - `Beacon.Core.csproj` - the library
            - `Commands\`
              - `A.cs` - does a
              - `B.cs` - <!-- TODO: summarize -->
          - `Content\`
            - `c.json` - data
        """;

    private static readonly string[] Matching =
    [
        "src/Beacon.Core/Beacon.Core.csproj",
        "src/Beacon.Core/Commands/A.cs",
        "src/Beacon.Core/Commands/B.cs",
        "src/Content/c.json",
    ];

    [Fact]
    public void AMatchingDocAndFileListHaveNoMissingOrDeletedFiles()
    {
        Assert.Empty(StructureDocRules.UndocumentedFiles(doc: Doc, files: Matching));
        Assert.Empty(StructureDocRules.DeletedFiles(doc: Doc, files: Matching));
    }

    [Fact]
    public void AFileMissingFromTheDocIsReportedByName()
    {
        var offenders = StructureDocRules.UndocumentedFiles(doc: Doc, files: [.. Matching, "src/Content/new.png"]);

        Assert.Equal(expected: ["src/Content/new.png is not in the doc"], actual: offenders);
    }

    [Fact]
    public void ABulletForADeletedFileIsReportedByName()
    {
        var files = Matching.Where(file => !file.EndsWith(value: "c.json", comparisonType: StringComparison.Ordinal));

        Assert.Equal(
            expected: ["src/Content/c.json has a bullet but no file"],
            actual: StructureDocRules.DeletedFiles(doc: Doc, files: files)
        );
    }

    [Fact]
    public void ALeftoverPlaceholderIsReportedByName() =>
        Assert.Equal(
            expected: ["src/Beacon.Core/Commands/B.cs still says TODO: summarize"],
            actual: StructureDocRules.LeftoverPlaceholders(Doc)
        );

    [Fact]
    public void AnUnlistedSolutionProjectIsReportedByName()
    {
        const string solution = """<Project Path="tools/Beacon.One/Beacon.One.csproj" /><Project Path="tools/Beacon.Two/Beacon.Two.csproj" />""";

        const string startHere = "- `tools/`: `Beacon.One` and more";
        var offenders = StructureDocRules.UnlistedProjects(solution: solution, startHere: startHere);

        Assert.Equal(expected: ["Beacon.Two is not in the layout list"], actual: offenders);
    }

    [Fact]
    public void TheRealStructureDocMatchesTheRepository()
    {
        var root = RepositoryRoot();
        var doc = File.ReadAllText(Path.Combine(root, "agent_docs", "02_project_structure.md"));
        var files = StructureDocRules.SourceFilesOnDisk(root);

        ArchitectureRules.AssertNone(
            guideline: "agent_docs/02_project_structure.md matches src/ (run scripts/work_dot_bat/update-project-structure.sh)",
            offenders:
            [
                .. StructureDocRules.UndocumentedFiles(doc: doc, files: files),
                .. StructureDocRules.DeletedFiles(doc: doc, files: files),
                .. StructureDocRules.LeftoverPlaceholders(doc),
            ]
        );
    }

    [Fact]
    public void EverySolutionProjectIsInTheLayoutListOfStartHere()
    {
        var root = RepositoryRoot();
        var solution = File.ReadAllText(Path.Combine(root, "Beacon.slnx"));
        var startHere = File.ReadAllText(Path.Combine(root, "agent_docs", "00_start_here.md"));

        ArchitectureRules.AssertNone(
            guideline: "agent_docs/00_start_here.md lists every project of Beacon.slnx",
            offenders: StructureDocRules.UnlistedProjects(solution: solution, startHere: startHere)
        );
    }

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Beacon.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("Beacon.slnx is not above the test directory.");
    }
}
