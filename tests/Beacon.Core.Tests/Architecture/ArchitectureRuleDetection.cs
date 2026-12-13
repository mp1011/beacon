namespace Beacon.Core.Tests.Architecture;

/// <summary>The detection that is easy to get wrong, checked against hand-built offenders.</summary>
public class ArchitectureRuleDetection
{
    [Theory]
    [InlineData("using System.Text;")]
    [InlineData("    using System.Text;")]
    [InlineData("global using System.Text;")]
    [InlineData("using static System.Math;")]
    [InlineData("using Text = System.Text.StringBuilder;")]
    [InlineData("using Pair = (int X, int Y);")]
    [InlineData("using global::System.Text; // why")]
    public void AUsingDirectiveIsFound(string line) =>
        Assert.Equal(expected: [1], actual: ArchitectureRules.UsingDirectiveLines([line]));

    [Theory]
    [InlineData("        using var stream = File.OpenRead(path);")]
    [InlineData("        using Stream stream = File.OpenRead(path);")]
    [InlineData("        using (var reader = new StreamReader(stream))")]
    [InlineData("        using (stream);")]
    [InlineData("        await using var stream = File.OpenRead(path);")]
    [InlineData("/// using the camera;")]
    public void AUsingStatementOrDeclarationIsNot(string line) =>
        Assert.Empty(ArchitectureRules.UsingDirectiveLines([line]));

    [Fact]
    public void ACapturedConstructorParameterIsStateOnlyWhenReassigned()
    {
        var offenders = ArchitectureRules.StatefulCommands(
            [typeof(ReadsItsDependency), typeof(ReassignsItsDependency), typeof(ReassignsInALambda)]);

        Assert.Equal(expected: 2, actual: offenders.Count);
        Assert.Contains(collection: offenders, filter: o => o.Contains(nameof(ReassignsItsDependency)));
        Assert.Contains(collection: offenders, filter: o => o.Contains(nameof(ReassignsInALambda)));
    }

    [Fact]
    public void AMutableFieldAndASettablePropertyAreState()
    {
        var offender = Assert.Single(ArchitectureRules.StatefulCommands([typeof(HoldsState)]));

        Assert.Contains(expectedSubstring: "_calls", actualString: offender);
        Assert.Contains(expectedSubstring: nameof(HoldsState.Total), actualString: offender);
    }

    [Fact]
    public void AFifthDependencyNeedsAReason()
    {
        var offenders = ArchitectureRules.OverLimitConstructors([typeof(Five), typeof(FiveForNoReason), typeof(FiveWithAReason)]);

        Assert.Equal(expected: 2, actual: offenders.Count);
        Assert.DoesNotContain(collection: offenders, filter: o => o.Contains(nameof(FiveWithAReason)));
    }

    [Fact]
    public void EveryOffenderIsListedAfterTheGuideline()
    {
        var failure = Assert.ThrowsAny<Exception>(() => ArchitectureRules.AssertNone(
            guideline: "The rule",
            offenders: ["First", "Second"]
        ));

        Assert.Equal(expected: "The rule (03_coding_guidelines.md): First; Second", actual: failure.Message);
    }

    [Fact]
    public void OnlyTestsInTheIntegrationFolderNeedNoTypeToMirror()
    {
        // A system under test with none of the mirrored types, so every class that is not exempt is reported.
        var offenders = ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(ArchitectureRuleDetection).Assembly,
            systemUnderTest: typeof(object).Assembly,
            exclusions: new Dictionary<string, string>()
        );

        Assert.Contains(collection: offenders, filter: o => o.Contains("Models.Actors.PlayerTests"));
        Assert.DoesNotContain(collection: offenders, filter: o => o.Contains(".Integration."));
    }

    private sealed class ReadsItsDependency(string name)
    {
        public int Execute() => name.Length;
    }

    private sealed class ReassignsItsDependency(string name)
    {
        public string Execute() => name += "!";
    }

    private sealed class ReassignsInALambda(string name)
    {
        public void Execute()
        {
            Action append = () => name += "!";
            append();
        }
    }

    private sealed class HoldsState
    {
        private int _calls;

        public int Total { get; private set; }

        public void Execute() => Total = ++_calls;
    }

    private sealed class Five(int a, int b, int c, int d, int e)
    {
        public int Execute() => a + b + c + d + e;
    }

    [ExceedsDependencyLimit("  ")]
    private sealed class FiveForNoReason(int a, int b, int c, int d, int e)
    {
        public int Execute() => a + b + c + d + e;
    }

    [ExceedsDependencyLimit("Splitting would be artificial.")]
    private sealed class FiveWithAReason(int a, int b, int c, int d, int e)
    {
        public int Execute() => a + b + c + d + e;
    }
}
