namespace Beacon.Analyzers;

/// <summary>
/// The cast rule of agent_docs/03_coding_guidelines.md: no `(Foo)bar` or `bar as Foo` whose conversion can fail at
/// runtime (a downcast, a cast between unrelated interfaces, or unboxing). Deliberate exceptions are listed in
/// agent_docs/cast_exceptions.json.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RuntimeCastAnalyzer : DiagnosticAnalyzer
{
    public const string RuntimeCastId = "BEA003";
    public const string UnreadableExceptionsId = "BEA004";

    private static readonly DiagnosticDescriptor RuntimeCast = new(
        RuntimeCastId,
        title: "Do not cast to a type the compiler cannot guarantee",
        messageFormat: "'{0}' is only known to be '{1}' at runtime: pass a type that already has what is needed, "
            + "or list a deliberate exception in " + CastExceptions.FileName,
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    private static readonly DiagnosticDescriptor UnreadableExceptions = new(
        UnreadableExceptionsId,
        title: "The cast exception file cannot be read",
        messageFormat: CastExceptions.FileName + " cannot be read: {0}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.CompilationEnd
    );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(RuntimeCast, UnreadableExceptions);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var (exceptions, error) = CastExceptions.Read(start.Options.AdditionalFiles, start.CancellationToken);
            if (error != null)
            {
                start.RegisterCompilationEndAction(end =>
                    end.ReportDiagnostic(Diagnostic.Create(descriptor: UnreadableExceptions, Location.None, error)));
            }

            start.RegisterOperationAction(
                action: operation => Check(operation, exceptions),
                operationKinds: OperationKind.Conversion
            );
        });
    }

    private static void Check(OperationAnalysisContext context, CastExceptions exceptions)
    {
        var conversion = (IConversionOperation)context.Operation;
        if (!IsWrittenCast(conversion.Syntax) || !CanFailAtRuntime(conversion.GetConversion()))
            return;

        var member = Member(context.ContainingSymbol);
        if (member.ContainingType is { } type && exceptions.Allows(type: FullName(type), member: member.Name))
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            descriptor: RuntimeCast,
            conversion.Syntax.GetLocation(),
            conversion.Operand.Syntax.ToString(),
            conversion.Type?.ToDisplayString() ?? "?"
        ));
    }

    /// <summary>`(Foo)bar` or `bar as Foo`; conversions the compiler inserts on its own are never casts.</summary>
    private static bool IsWrittenCast(SyntaxNode syntax) =>
        syntax is CastExpressionSyntax || syntax.IsKind(SyntaxKind.AsExpression);

    /// <summary>
    /// A downcast, a cast between unrelated interfaces, or unboxing. Numeric, enum and user-defined conversions, and
    /// upcasts written out, cannot fail on the type of what they convert.
    /// </summary>
    private static bool CanFailAtRuntime(Conversion conversion) =>
        !conversion.IsImplicit && (conversion.IsReference || conversion.IsUnboxing);

    /// <summary>The member an exception names: a property, not its accessor.</summary>
    private static ISymbol Member(ISymbol symbol) =>
        symbol is IMethodSymbol { AssociatedSymbol: { } associated } ? associated : symbol;

    /// <summary>`Namespace.Outer.Inner`, without type arguments.</summary>
    private static string FullName(INamedTypeSymbol type) =>
        type.ToDisplayString(new SymbolDisplayFormat(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces
        ));
}
