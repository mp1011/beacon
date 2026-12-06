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
        .ToDictionary(type => type, _ => "a data record, not a service");

    /// <summary>Test classes that cover behavior spanning several types, and why.</summary>
    private static readonly Dictionary<string, string> Unmirrored = [];

    [Fact]
    public void CommandsHaveOnlyExecute() => ArchitectureRules.AssertNone(
        "Commands must have a single public method named Execute",
        ArchitectureRules.MisshapenCommands(ArchitectureRules.Commands(PixelSnap)));

    [Fact]
    public void CommandsAreStateless() => ArchitectureRules.AssertNone(
        "Commands are stateless: instance fields are readonly and there are no settable properties",
        ArchitectureRules.StatefulCommands(ArchitectureRules.Commands(PixelSnap)));

    [Fact]
    public void ConstructorsStayWithinTheDependencyLimit() => ArchitectureRules.AssertNone(
        "At most four dependencies (Commands only: a record's parameters are data, not dependencies), unless marked [ExceedsDependencyLimit(\"reason\")]",
        ArchitectureRules.OverLimitConstructors(ArchitectureRules.Commands(PixelSnap)));

    [Fact]
    public void EveryCommandAndModelIsRegistered() => ArchitectureRules.AssertNone(
        "Register every new Command and Model in the composition root",
        ArchitectureRules.UnregisteredTypes(PixelSnap, new ServiceCollection().AddPixelSnap(), Unregistered));

    [Fact]
    public void TestClassesMirrorTheSystemUnderTest() => ArchitectureRules.AssertNone(
        "The test project mirrors the structure of the system under test",
        ArchitectureRules.UnmirroredTestClasses(typeof(PixelSnapCodingGuidelines).Assembly, PixelSnap, Unmirrored));
}
