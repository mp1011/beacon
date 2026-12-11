namespace Beacon.PixelSnap.Tests.Architecture;

/// <summary>
/// <c>agent_docs/03_coding_guidelines.md</c>, enforced on the PixelSnap tool. Not run here: the "Service" and
/// interface-extension rules, which have no subject in a tool of a few Commands and plain records. The rule against local
/// usings is checked for every project by Beacon.Core.Tests.
/// </summary>
public class PixelSnapCodingGuidelines
{
    private static readonly Assembly PixelSnap = typeof(PixelSnapRegistration).Assembly;

    /// <summary>
    /// Models and Commands that are deliberately not registered, and why. PixelSnap's Models are plain records that
    /// Commands create and pass along, not services.
    /// </summary>
    private static readonly Dictionary<Type, string> Unregistered = ArchitectureRules.DeclaredTypes(PixelSnap)
        .Where(type => type.Namespace?.Contains(".Models.") == true)
        .ToDictionary(keySelector: type => type, elementSelector: _ => "a data record, not a service");

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = [];

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        guideline: "Commands must have a single public method named Execute",
        offenders: ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(PixelSnap))
    );

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        guideline: "Commands are stateless: instance fields are readonly and there are no settable properties",
        offenders: ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(PixelSnap))
    );

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        guideline: "At most four dependencies (Commands only: a record's parameters are data, not dependencies), unless marked [ExceedsDependencyLimit(\"reason\")]",
        offenders: ArchitectureRules.OverLimitConstructors(ArchitectureRules.Commands(PixelSnap))
    );

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        guideline: "Register every new Command and Model in the composition root",
        offenders: ArchitectureRules.UnregisteredTypes(
            assembly: PixelSnap,
            services: new ServiceCollection().AddPixelSnap(),
            exclusions: Unregistered
        )
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(PixelSnapCodingGuidelines).Assembly,
            systemUnderTest: PixelSnap,
            exclusions: Unmirrored
        )
    );
}
