namespace Beacon.Core.Tests.Architecture;

/// <summary>
/// <c>agent_docs/03_coding_guidelines.md</c>, enforced on a developer tool; the tool's test project derives from this
/// with its exclusions. Not run here: the "Service" and interface-extension rules, which have no subject in these tools.
/// The rule against local usings is checked for every project by Beacon.Core.Tests. Link-compiled into the editors'
/// test projects.
/// </summary>
/// <param name="tool">The assembly under test.</param>
/// <param name="services">The tool's composition root.</param>
/// <param name="unregistered">Models that are deliberately not registered, and why.</param>
/// <param name="unmirrored">Test classes that cover behavior spanning several types, and why.</param>
public abstract class ToolCodingGuidelines(
    Assembly tool,
    IServiceCollection services,
    IReadOnlyDictionary<Type, string> unregistered,
    IReadOnlyDictionary<string, string> unmirrored)
{
    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        guideline: "Commands must have a single public method named Execute",
        offenders: ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(tool))
    );

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        guideline: "Commands are stateless: instance fields are readonly and there are no settable properties",
        offenders: ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(tool))
    );

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        guideline: "At most four dependencies (not Models: a record's parameters are data, not dependencies), unless marked [ExceedsDependencyLimit(\"reason\")]",
        offenders: ArchitectureRules.OverLimitConstructors(
            ArchitectureRules.DeclaredTypes(tool).Where(type => type.Namespace?.Contains(".Models.") != true))
    );

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        guideline: "Register every new Command and Model in the composition root",
        offenders: ArchitectureRules.UnregisteredTypes(
            assembly: tool,
            services: services,
            exclusions: unregistered
        )
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: GetType().Assembly,
            systemUnderTest: tool,
            exclusions: unmirrored
        )
    );
}
