namespace Beacon.Core.Composition;

/// <summary>
/// Allows a constructor with more than four dependencies. The reason says why grouping them into a composing Command
/// would be artificial; the architecture tests reject a blank one.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public sealed class ExceedsDependencyLimitAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
