namespace Beacon.Analyzers.Tests;

public class NamedArgumentsAnalyzerTests
{
    private const string Declarations = """
        using System;
        using System.Linq.Expressions;

        public class Shop
        {
            public Shop() { }
            public Shop(int units, string label) { }
            public void Foo(int units, string label) { }
            public void One(int units) { }
            public void At(int x, int y) { }
            public void Many(string label, params int[] values) { }
            public bool TryGet(string key, out int value) { value = 0; return true; }
            public void Quote(Expression<Action> action) { }
            public void Play(EnemyMoods mood, int loops) { }
            public void Show(object label, int top) { }
            public Label MakeLabel(string text = "") => new Label();
        }

        public enum EnemyMoods { Hurt }

        public class Label
        {
            public int Width;
        }

        public class Corner : Shop
        {
        """;

    [Theory]
    [InlineData("""shop.Foo(15, "strawberry");""", "units,label")]
    [InlineData("""shop.Foo(units: 15, "strawberry");""", "label")]
    [InlineData("""var other = new Shop(15, "strawberry");""", "units,label")]
    [InlineData("""Shop other = new(15, "strawberry");""", "units,label")]
    [InlineData("""shop.At(Math.Abs(1), (2));""", "x,y")]
    [InlineData("""int count = 1; shop.Foo(count, "a");""", "units,label")]
    [InlineData("""int max = 1; shop.At(max, max);""", "x,y")]
    [InlineData("""shop.TryGet("a", out _);""", "key,value")]
    [InlineData("""var stop = 1; shop.Show("label", stop);""", "label,top")]
    [InlineData("""var a = "a"; shop.Show(shop.MakeLabel(a).ToString(), 1);""", "top")]
    [InlineData("""var box = (Left: 1, Right: 2); shop.At(box.Left, box.Right);""", "x,y")]
    [InlineData("""var label = "a"; shop.Show(string.Concat(label, label), 1);""", "label,top")]
    public async Task ReportsArgumentsWhosePurposeIsNotVisible(string statement, string expected)
    {
        var diagnostics = await Analyze(Method(statement));

        Assert.Equal(expected.Split(','), actual: diagnostics.Select(ParameterName).ToArray());
    }

    [Theory]
    [InlineData("""shop.Foo(units: 15, label: "strawberry");""")]
    [InlineData("""shop.One(15);""")]
    [InlineData("""int units = 1; var label = "a"; shop.Foo(units, label);""")]
    [InlineData("""int tileX = 1; var box = (Y: 2, Z: 0); shop.At(tileX, box.Y);""")]
    [InlineData("""float x = 1; int _y = 2; shop.At((int)x, _y!);""")]
    [InlineData("""var key = "a"; shop.TryGet(key, out var value);""")]
    [InlineData("""shop.Many("a", 1, 2);""")]
    [InlineData("""shop.Many("a", 1);""")]
    [InlineData("""shop.Quote(() => shop.Foo(1, "a"));""")]
    [InlineData("""Math.Max(1, 2);""")]
    [InlineData("""var loops = 1; shop.Play(EnemyMoods.Hurt, loops);""")]
    [InlineData("""var top = 1; shop.Show(new Label(), top);""")]
    [InlineData("""var top = 1; shop.Show(shop.MakeLabel(), top);""")]
    [InlineData("""var top = 1; var labelText = "a"; shop.Show(labelText, top);""")]
    [InlineData("""var topEdge = 1; var oldLabels = "a"; shop.Show(oldLabels, topEdge);""")]
    public async Task AllowsCallsThatAreAlreadyClearOrCannotBeNamed(string statement)
    {
        Assert.Empty(await Analyze(Method(statement)));
    }

    [Fact]
    public async Task ReportsConstructorInitializers()
    {
        var diagnostics = await Analyze("""public Corner() : base(15, "a") { } }""");

        Assert.Equal(expected: 2, actual: diagnostics.Length);
    }

    [Theory]
    [InlineData("shop.Foo(\n    units: 15,\n    label: \"a\"\n);", 0)]
    [InlineData("shop.Foo(units: 15,\n    label: \"a\"\n);", 1)]
    [InlineData("shop.Foo(\n    units: 15, label: \"a\"\n);", 1)]
    [InlineData("shop.Foo(\n    units: 15,\n    label: \"a\");", 1)]
    public async Task RequiresOneArgumentPerLineWhenANamedCallIsSplit(string statement, int expected)
    {
        var diagnostics = await Analyze(Method(statement));

        Assert.Equal(expected, actual: diagnostics.Count(d => d.Id == NamedArgumentsAnalyzer.SplitCallId));
    }

    [Theory]
    [InlineData(80, 0)]
    [InlineData(120, 1)]
    public async Task RequiresALongNamedCallToBeSplit(int labelLength, int expected)
    {
        var label = new string(c: 'a', count: labelLength);

        var diagnostics = await Analyze(Method($"shop.Foo(units: 15, label: \"{label}\");"));

        Assert.Equal(expected, actual: diagnostics.Length);
    }

    private static string Method(string statement) => $"public void Run(Shop shop) {{\n{statement}\n}} }}";

    private static string ParameterName(Diagnostic diagnostic) => diagnostic.Properties["parameter"]!;

    private static async Task<ImmutableArray<Diagnostic>> Analyze(string member)
    {
        var platform = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!.ToString()!;
        var compilation = CSharpCompilation.Create(
            assemblyName: "Snippet",
            syntaxTrees: [CSharpSyntaxTree.ParseText(Declarations + member)],
            references: platform.Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));

        var diagnostics = await compilation
            .WithAnalyzers([new NamedArgumentsAnalyzer()])
            .GetAnalyzerDiagnosticsAsync();

        Assert.DoesNotContain(collection: diagnostics, filter: d => d.Id == "AD0001");
        return [.. diagnostics.OrderBy(d => d.Location.SourceSpan.Start)];
    }
}
