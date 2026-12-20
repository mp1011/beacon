namespace Beacon.Core.Tests.Architecture;

/// <summary>The coverage rule, checked against hand-built repositories and then against the real one.</summary>
public class GuidelinesCoverageRuleDetection : IDisposable
{
    private static readonly IReadOnlyDictionary<string, string> NoExemptions = new Dictionary<string, string>();

    private readonly string _root = Path.Combine(Path.GetTempPath(), path2: "guidelines-coverage-" + Guid.NewGuid().ToString("N"));

    public GuidelinesCoverageRuleDetection()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Path.Combine(_root, "Beacon.slnx"), contents: "");
    }

    public void Dispose() => Directory.Delete(path: _root, recursive: true);

    [Fact]
    public void AProjectWithoutAGuidelinesClassIsNamed()
    {
        Project(folder: "tools", name: "Beacon.Covered", guidelines: true);
        Project(folder: "tools", name: "Beacon.Bare", guidelines: false);

        var offenders = GuidelinesCoverageRules.Violations(_root, NoExemptions);

        var offender = Assert.Single(offenders);
        Assert.Contains(expectedSubstring: "Beacon.Bare", actualString: offender);
    }

    [Fact]
    public void AProjectWithoutATestProjectIsNamed()
    {
        Directory.CreateDirectory(Path.Combine(_root, "src", "Beacon.Lonely"));
        File.WriteAllText(Path.Combine(_root, "src", "Beacon.Lonely", "Beacon.Lonely.csproj"), contents: "");

        var offender = Assert.Single(GuidelinesCoverageRules.Violations(_root, NoExemptions));

        Assert.Contains(expectedSubstring: "Beacon.Lonely", actualString: offender);
    }

    [Fact]
    public void AnExemptedProjectIsSkipped()
    {
        Project(folder: "tools", name: "Beacon.Bare", guidelines: false);

        var exemptions = new Dictionary<string, string> { ["Beacon.Bare"] = "a reason" };

        Assert.Empty(GuidelinesCoverageRules.Violations(_root, exemptions));
    }

    [Fact]
    public void AnExemptionWithoutAReasonIsRejected()
    {
        Project(folder: "tools", name: "Beacon.Bare", guidelines: false);

        var exemptions = new Dictionary<string, string> { ["Beacon.Bare"] = " " };

        var offender = Assert.Single(GuidelinesCoverageRules.Violations(_root, exemptions));

        Assert.Contains(expectedSubstring: "Beacon.Bare has no reason", actualString: offender);
    }

    [Fact]
    public void ARootWithoutTheSolutionFailsEarly() =>
        Assert.Throws<InvalidOperationException>(() =>
            GuidelinesCoverageRules.Violations(root: Path.Combine(_root, "src"), exemptions: NoExemptions));

    [Fact]
    public void EveryProjectOfTheRepositoryHasACodingGuidelinesClass() =>
        ArchitectureRules.AssertNone(
            guideline: "Every project under src/ or tools/ has a coding guidelines class in its test project",
            offenders: GuidelinesCoverageRules.Violations(
                root: RepositoryRoot(),
                exemptions: new Dictionary<string, string>
                {
                    ["Beacon.Analyzers"] = "build-time Roslyn analyzers: its tests are analyzer tests, and it has no Commands or Models",
                }
            )
        );

    private void Project(string folder, string name, bool guidelines)
    {
        Directory.CreateDirectory(Path.Combine(_root, folder, name));
        File.WriteAllText(Path.Combine(_root, folder, name, name + ".csproj"), contents: "");
        var tests = Path.Combine(_root, "tests", name + ".Tests", "Architecture");
        Directory.CreateDirectory(tests);
        if (guidelines)
        {
            File.WriteAllText(Path.Combine(tests, "XCodingGuidelines.cs"), contents: "");
        }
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
