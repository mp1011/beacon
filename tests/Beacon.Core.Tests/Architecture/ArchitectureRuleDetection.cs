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
        Assert.Equal([1], ArchitectureRules.UsingDirectiveLines([line]));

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

        Assert.Equal(2, offenders.Count);
        Assert.Contains(offenders, o => o.Contains(nameof(ReassignsItsDependency)));
        Assert.Contains(offenders, o => o.Contains(nameof(ReassignsInALambda)));
    }

    [Fact]
    public void AMutableFieldAndASettablePropertyAreState()
    {
        var offender = Assert.Single(ArchitectureRules.StatefulCommands([typeof(HoldsState)]));

        Assert.Contains("_calls", offender);
        Assert.Contains(nameof(HoldsState.Total), offender);
    }

    [Fact]
    public void AFifthDependencyNeedsAReason()
    {
        var offenders = ArchitectureRules.OverLimitConstructors([typeof(Five), typeof(FiveForNoReason), typeof(FiveWithAReason)]);

        Assert.Equal(2, offenders.Count);
        Assert.DoesNotContain(offenders, o => o.Contains(nameof(FiveWithAReason)));
    }

    [Fact]
    public void EveryOffenderIsListedAfterTheGuideline()
    {
        var failure = Assert.ThrowsAny<Exception>(() => ArchitectureRules.AssertNone("The rule", ["First", "Second"]));

        Assert.Equal("The rule (03_coding_guidelines.md): First; Second", failure.Message);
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
