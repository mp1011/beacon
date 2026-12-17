namespace Beacon.Web.Commands.Content;

/// <summary>Lists the logical names of the embedded files starting with a prefix, in name order.</summary>
public sealed class ListEmbeddedResources
{
    public IReadOnlyList<string> Execute(string prefix) =>
        [.. typeof(ListEmbeddedResources).Assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(value: prefix, comparisonType: StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)];
}
