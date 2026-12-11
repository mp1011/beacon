namespace Beacon.AnimationEditor.Tests.Architecture;

/// <summary>
/// <c>agent_docs/03_coding_guidelines.md</c>, enforced on the animation editor. Not run here: the "Service" and
/// interface-extension rules, which have no subject in this tool. The rule against local usings is checked for every
/// project by Beacon.Core.Tests.
/// </summary>
public class AnimationEditorCodingGuidelines
{
    private static readonly Assembly Editor = typeof(AnimationEditorRegistration).Assembly;

    /// <summary>Models that are deliberately not registered, and why.</summary>
    private static readonly Dictionary<Type, string> Unregistered = new()
    {
        [typeof(AnimationDocument)] = "created by OpenAnimationDocument and held by EditorState",
        [typeof(DragState)] = "a data record created by BeginDrag",
        [typeof(FrameView)] = "a data record created by FitFrameView",
        [typeof(EditMode)] = "an enum",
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
            services: new ServiceCollection().AddAnimationEditor(),
            exclusions: Unregistered
        )
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(AnimationEditorCodingGuidelines).Assembly,
            systemUnderTest: Editor,
            exclusions: Unmirrored
        )
    );
}
