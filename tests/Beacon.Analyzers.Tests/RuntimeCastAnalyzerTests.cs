namespace Beacon.Analyzers.Tests;

public class RuntimeCastAnalyzerTests
{
    private const string Declarations = """
        namespace Game;

        public interface IEnemy { }
        public interface ISeeker { }
        public class Enemy : IEnemy { }
        public class Orc : Enemy, ISeeker { }
        public enum Mood { Calm }
        public struct Meters
        {
            public static explicit operator Meters(int value) => new Meters();
        }

        public class Arena
        {
        """;

    [Theory]
    [InlineData("var orc = (Orc)enemy;")]
    [InlineData("var orc = enemy as Orc;")]
    [InlineData("var seeker = (ISeeker)enemy;")]
    [InlineData("var seeker = enemy as ISeeker;")]
    [InlineData("var count = (int)boxed;")]
    [InlineData("var count = boxed as int?;")]
    [InlineData("var orc = (Orc)(object)enemy;")]
    public async Task ReportsCastsThatCanFailAtRuntime(string statement)
    {
        var diagnostics = await Analyze(Method(statement));

        Assert.Equal(expected: [RuntimeCastAnalyzer.RuntimeCastId], actual: diagnostics.Select(d => d.Id));
    }

    [Theory]
    [InlineData("var whole = (int)3.5;")]
    [InlineData("var mood = (Mood)0;")]
    [InlineData("var same = (IEnemy)enemy;")]
    [InlineData("var orc = new Orc(); var seeker = (ISeeker)orc;")]
    [InlineData("var orc = new Orc(); var seeker = orc as ISeeker;")]
    [InlineData("var meters = (Meters)3;")]
    [InlineData("var any = (object)enemy;")]
    public async Task AllowsCastsTheCompilerGuarantees(string statement)
    {
        Assert.Empty(await Analyze(Method(statement)));
    }

    [Theory]
    [InlineData("""{ "type": "Game.Arena", "reason": "why" }""")]
    [InlineData("""{ "type": "Game.Arena", "member": "Run", "reason": "why" }""")]
    public async Task AllowsCastsInAListedTypeOrMember(string entry)
    {
        var diagnostics = await Analyze(Method("var orc = (Orc)enemy;"), Exceptions(entry));

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task AllowsACastInsideALambdaOfAListedMember()
    {
        var statement = "System.Func<Orc> orc = () => (Orc)enemy;";

        var diagnostics = await Analyze(
            Method(statement),
            Exceptions("""{ "type": "Game.Arena", "member": "Run", "reason": "why" }""")
        );

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("""{ "type": "Game.Arena", "member": "Other", "reason": "why" }""")]
    [InlineData("""{ "type": "Game.Orc", "reason": "why" }""")]
    [InlineData("""{ "type": "Game.Arena", "reason": " " }""")]
    [InlineData("""{ "type": "Game.Arena" }""")]
    public async Task ReportsCastsThatNoExceptionCovers(string entry)
    {
        var diagnostics = await Analyze(Method("var orc = (Orc)enemy;"), Exceptions(entry));

        Assert.Equal(expected: [RuntimeCastAnalyzer.RuntimeCastId], actual: diagnostics.Select(d => d.Id));
    }

    [Fact]
    public async Task ReportsAnUnreadableExceptionFile()
    {
        var diagnostics = await Analyze(Method("var whole = (int)3.5;"), exceptions: "{ not json");

        Assert.Equal(expected: [RuntimeCastAnalyzer.UnreadableExceptionsId], actual: diagnostics.Select(d => d.Id));
    }

    private static string Method(string statement) =>
        $"public void Run(IEnemy enemy, object boxed) {{\n{statement}\n}}\npublic void Other() {{ }} }}";

    private static string Exceptions(string entry) => $$"""{ "exceptions": [ {{entry}} ] }""";

    private static async Task<ImmutableArray<Diagnostic>> Analyze(string method, string? exceptions = null)
    {
        var platform = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!.ToString()!;
        var compilation = CSharpCompilation.Create(
            assemblyName: "Snippet",
            syntaxTrees: [CSharpSyntaxTree.ParseText(Declarations + method)],
            references: platform.Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));

        ImmutableArray<AdditionalText> files = exceptions == null
            ? []
            : [new InMemoryText(path: "agent_docs/cast_exceptions.json", content: exceptions)];
        var diagnostics = await compilation
            .WithAnalyzers(analyzers: [new RuntimeCastAnalyzer()], options: new AnalyzerOptions(files))
            .GetAnalyzerDiagnosticsAsync();

        Assert.DoesNotContain(collection: diagnostics, filter: d => d.Id == "AD0001");
        return [.. diagnostics.OrderBy(d => d.Location.SourceSpan.Start)];
    }

    private sealed class InMemoryText(string path, string content) : AdditionalText
    {
        public override string Path => path;

        public override SourceText GetText(CancellationToken cancellationToken = default) =>
            SourceText.From(content);
    }
}
