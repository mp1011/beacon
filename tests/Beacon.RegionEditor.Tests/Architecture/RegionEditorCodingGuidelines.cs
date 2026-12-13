namespace Beacon.RegionEditor.Tests.Architecture;

/// <summary>
/// <c>agent_docs/03_coding_guidelines.md</c>, enforced on the region editor. Not run here: the "Service" and
/// interface-extension rules, which have no subject in this tool. The rule against local usings is checked for every
/// project by Beacon.Core.Tests.
/// </summary>
public class RegionEditorCodingGuidelines
{
    private static readonly Assembly Editor = typeof(RegionEditorRegistration).Assembly;

    /// <summary>Models that are deliberately not registered, and why.</summary>
    private static readonly Dictionary<Type, string> Unregistered = new()
    {
        [typeof(NamedRegion)] = "a data record held by RegionDocument",
        [typeof(RegionDocument)] = "created by OpenRegionDocument and held by EditorState",
        [typeof(DragState)] = "a data record created by BeginDrag",
        [typeof(SheetView)] = "a data record created by FitSheetView",
        [typeof(DragHandle)] = "an enum",
        [typeof(UnsavedChoice)] = "an enum",
    };

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = [];

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        guideline: "Commands must have a single public method named Execute",
        offenders: ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(Editor))
    );

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        guideline: "Commands are stateless: instance fields are readonly and there are no settable properties",
        offenders: ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(Editor))
    );

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        guideline: "At most four dependencies (not Models: a record's parameters are data, not dependencies), unless marked [ExceedsDependencyLimit(\"reason\")]",
        offenders: ArchitectureRules.OverLimitConstructors(
            ArchitectureRules.DeclaredTypes(Editor).Where(type => type.Namespace?.Contains(".Models.") != true))
    );

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        guideline: "Register every new Command and Model in the composition root",
        offenders: ArchitectureRules.UnregisteredTypes(
            assembly: Editor,
            services: new ServiceCollection().AddRegionEditor(),
            exclusions: Unregistered
        )
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(RegionEditorCodingGuidelines).Assembly,
            systemUnderTest: Editor,
            exclusions: Unmirrored
        )
    );
}
