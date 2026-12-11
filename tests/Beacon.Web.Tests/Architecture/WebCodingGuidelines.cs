namespace Beacon.Web.Tests.Architecture;

/// <summary>
/// <c>agent_docs/03_coding_guidelines.md</c>, enforced on Beacon.Web. The rule against local usings is checked for every
/// project by Beacon.Core.Tests.
/// </summary>
public class WebCodingGuidelines
{
    private static readonly Assembly Web = typeof(BeaconWebRegistration).Assembly;

    /// <summary>Models and Commands that are deliberately not registered, and why.</summary>
    private static readonly Dictionary<Type, string> Unregistered = [];

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = [];

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        guideline: "Commands must have a single public method named Execute",
        offenders: ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(Web))
    );

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        guideline: "Commands are stateless: instance fields are readonly and there are no settable properties",
        offenders: ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(Web))
    );

    [Fact]
    public void ThereAreNoServiceClasses() => ArchitectureRules.AssertNone(
        guideline: "No \"Service\" classes; group related Commands using folder structure",
        offenders: ArchitectureRules.ServiceTypes(ArchitectureRules.DeclaredTypes(Web))
    );

    [Fact]
    public void InterfaceExtensionsAreNamedAndPlacedAfterTheirInterface() => ArchitectureRules.AssertNone(
        guideline: "Extensions of IFoo are in a static class FooExtensions, in the same namespace and file as IFoo",
        offenders: ArchitectureRules.MisplacedExtensionClasses(ArchitectureRules.DeclaredTypes(Web))
    );

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        guideline: "At most four dependencies, unless marked [ExceedsDependencyLimit(\"reason\")]",
        offenders: ArchitectureRules.OverLimitConstructors(ArchitectureRules.DeclaredTypes(Web))
    );

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        guideline: "Register every new Command and Model in the composition root",
        offenders: ArchitectureRules.UnregisteredTypes(
            assembly: Web,
            services: new ServiceCollection().AddBeaconCore().AddBeaconWeb(),
            exclusions: Unregistered
        )
    );

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        guideline: "The test project mirrors the structure of the system under test",
        offenders: ArchitectureRules.UnmirroredTestClasses(
            tests: typeof(WebCodingGuidelines).Assembly,
            systemUnderTest: Web,
            exclusions: Unmirrored
        )
    );
}
