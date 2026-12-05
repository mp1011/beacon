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
        "Commands must have a single public method named Execute",
        ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(Web)));

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        "Commands are stateless: instance fields are readonly and there are no settable properties",
        ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(Web)));

    [Fact]
    public void ThereAreNoServiceClasses() => ArchitectureRules.AssertNone(
        "No \"Service\" classes; group related Commands using folder structure",
        ArchitectureRules.ServiceTypes(ArchitectureRules.DeclaredTypes(Web)));

    [Fact]
    public void InterfaceExtensionsAreNamedAndPlacedAfterTheirInterface() => ArchitectureRules.AssertNone(
        "Extensions of IFoo are in a static class FooExtensions, in the same namespace and file as IFoo",
        ArchitectureRules.MisplacedExtensionClasses(ArchitectureRules.DeclaredTypes(Web)));

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        "At most four dependencies, unless marked [ExceedsDependencyLimit(\"reason\")]",
        ArchitectureRules.OverLimitConstructors(ArchitectureRules.DeclaredTypes(Web)));

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        "Register every new Command and Model in the composition root",
        ArchitectureRules.UnregisteredTypes(Web, new ServiceCollection().AddBeaconCore().AddBeaconWeb(), Unregistered));

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        "The test project mirrors the structure of the system under test",
        ArchitectureRules.UnmirroredTestClasses(typeof(WebCodingGuidelines).Assembly, Web, Unmirrored));
}
