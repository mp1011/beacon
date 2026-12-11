namespace Beacon.Analyzers;

/// <summary>
/// The named argument rule of agent_docs/03_coding_guidelines.md: a call with two or more arguments
/// names each one whose purpose the expression passed does not already show.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NamedArgumentsAnalyzer : DiagnosticAnalyzer
{
    public const string NameArgumentId = "BEA001";
    public const string SplitCallId = "BEA002";
    private const int MaxLineLength = 120;
    private const int MinSearchableLength = 3;

    private static readonly DiagnosticDescriptor NameArgument = new(
        NameArgumentId,
        title: "Name the argument",
        messageFormat: "Name this argument: '{0}:'",
        category: "Readability",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    private static readonly DiagnosticDescriptor SplitCall = new(
        SplitCallId,
        title: "Split the call",
        messageFormat: "Put '(' at a line end, then each argument and the ')' on their own lines",
        category: "Readability",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(NameArgument, SplitCall);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(action: Check, syntaxKinds: SyntaxKind.ArgumentList);
    }

    private static void Check(SyntaxNodeAnalysisContext context)
    {
        var list = (ArgumentListSyntax)context.Node;
        if (list.Arguments.Count < 2)
            return;

        var symbol = context.SemanticModel.GetSymbolInfo(node: list.Parent!, context.CancellationToken);
        if (symbol.Symbol is not IMethodSymbol method || CannotBeNamed(context, list, method))
            return;

        CheckNames(context, list, method);
        CheckSplit(context, list);
    }

    private static void CheckNames(SyntaxNodeAnalysisContext context, ArgumentListSyntax list, IMethodSymbol method)
    {
        for (var i = 0; i < list.Arguments.Count && i < method.Parameters.Length; i++)
        {
            var argument = list.Arguments[i];
            var parameter = method.Parameters[i].Name;
            if (argument.NameColon != null || parameter.Length == 0 || Shows(argument.Expression, parameter))
                continue;

            context.ReportDiagnostic(Diagnostic.Create(
                descriptor: NameArgument,
                argument.GetLocation(),
                properties: ImmutableDictionary<string, string?>.Empty.Add(key: "parameter", value: parameter),
                messageArgs: parameter
            ));
        }
    }

    /// <summary>
    /// Whether the value's own names say which parameter it fills: `EnemyAnimations.Hurt` for `animation`,
    /// `new PixelPoint(...)` for `point`, `tileX` for `x`.
    /// </summary>
    private static bool Shows(ExpressionSyntax expression, string parameter)
    {
        var names = Names(expression).Select(name => name.TrimStart('_')).ToList();
        if (names.Count == 0)
            return false;

        var capitalized = char.ToUpperInvariant(parameter[0]) + parameter.Substring(1);
        // One or two letters turn up by chance (`box.Left` is not an `x`), so only the value's own name counts.
        if (parameter.Length < MinSearchableLength)
            return Is(names.Last(), parameter) || names.Last().EndsWith(value: capitalized, comparisonType: StringComparison.Ordinal);

        // A match has to start a word, so `Stop` does not show `top`.
        return names.Any(name =>
            name.StartsWith(value: parameter, comparisonType: StringComparison.OrdinalIgnoreCase)
            || name.IndexOf(value: capitalized, comparisonType: StringComparison.Ordinal) >= 0);
    }

    private static bool Is(string name, string parameter) =>
        string.Equals(a: name, b: parameter, comparisonType: StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The identifiers that say what a value is, outermost last. Arguments nested inside it describe
    /// something else, and so does the text of a literal.
    /// </summary>
    private static IEnumerable<string> Names(ExpressionSyntax expression) => expression switch
    {
        SimpleNameSyntax simple => new[] { simple.Identifier.ValueText },
        QualifiedNameSyntax qualified => Names(qualified.Left).Concat(Names(qualified.Right)),
        MemberAccessExpressionSyntax member => Names(member.Expression).Concat(Names(member.Name)),
        MemberBindingExpressionSyntax binding => Names(binding.Name),
        ConditionalAccessExpressionSyntax conditional =>
            Names(conditional.Expression).Concat(Names(conditional.WhenNotNull)),
        ElementAccessExpressionSyntax element => Names(element.Expression),
        InvocationExpressionSyntax invocation => Names(invocation.Expression),
        ObjectCreationExpressionSyntax creation => Names(creation.Type),
        ParenthesizedExpressionSyntax parenthesized => Names(parenthesized.Expression),
        PostfixUnaryExpressionSyntax postfix when postfix.IsKind(SyntaxKind.SuppressNullableWarningExpression) =>
            Names(postfix.Operand),
        CastExpressionSyntax cast => Names(cast.Expression),
        DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax variable } =>
            new[] { variable.Identifier.ValueText },
        _ => Enumerable.Empty<string>(),
    };

    private static bool CannotBeNamed(SyntaxNodeAnalysisContext context, ArgumentListSyntax list, IMethodSymbol method) =>
        HasExpandedParams(context, list, method)
        || HasOnlyNumberedParameters(method)
        || IsInExpressionTree(context, list);

    private static bool HasExpandedParams(SyntaxNodeAnalysisContext context, ArgumentListSyntax list, IMethodSymbol method)
    {
        var last = method.Parameters.LastOrDefault();
        if (last is not { IsParams: true } || list.Arguments.Count < method.Parameters.Length)
            return false;

        return list.Arguments.Count > method.Parameters.Length
            || !context.SemanticModel
                .ClassifyConversion(list.Arguments.Last().Expression, destination: last.Type)
                .IsImplicit;
    }

    /// <summary>Library placeholders such as `val1, val2` or `path1, path2` name nothing worth repeating.</summary>
    private static bool HasOnlyNumberedParameters(IMethodSymbol method) =>
        method.DeclaringSyntaxReferences.IsEmpty
        && method.Parameters.All(p => p.Name.Length > 1 && char.IsDigit(p.Name[p.Name.Length - 1]));

    /// <summary>C# forbids named arguments inside an expression tree (CS0853).</summary>
    private static bool IsInExpressionTree(SyntaxNodeAnalysisContext context, SyntaxNode node) =>
        node.Ancestors()
            .OfType<LambdaExpressionSyntax>()
            .Any(lambda => context.SemanticModel.GetTypeInfo(lambda).ConvertedType is
                { Name: "Expression", ContainingNamespace.Name: "Expressions" });

    private static void CheckSplit(SyntaxNodeAnalysisContext context, ArgumentListSyntax list)
    {
        // A call that needs names is judged on its layout once it has them.
        if (list.Arguments.All(a => a.NameColon == null))
            return;

        var lines = list.SyntaxTree.GetText(context.CancellationToken).Lines;
        var open = lines.GetLinePosition(list.OpenParenToken.SpanStart).Line;
        var close = lines.GetLinePosition(list.CloseParenToken.SpanStart).Line;

        var wrong = open == close
            ? lines[open].ToString().TrimEnd().Length > MaxLineLength
            : !EachOnItsOwnLine(lines, list);
        if (wrong)
            context.ReportDiagnostic(Diagnostic.Create(descriptor: SplitCall, list.GetLocation()));
    }

    private static bool EachOnItsOwnLine(TextLineCollection lines, ArgumentListSyntax list)
    {
        var previousEnd = lines.GetLinePosition(list.OpenParenToken.SpanStart).Line;
        foreach (var argument in list.Arguments)
        {
            if (lines.GetLinePosition(argument.SpanStart).Line <= previousEnd)
                return false;
            previousEnd = lines.GetLinePosition(argument.Span.End).Line;
        }

        return lines.GetLinePosition(list.CloseParenToken.SpanStart).Line > previousEnd;
    }
}
