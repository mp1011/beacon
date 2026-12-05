namespace Beacon.Web.Commands.Content;

/// <summary>Opens a file embedded in the web build by its logical name (levels and sprite sheets).</summary>
public sealed class OpenEmbeddedResource
{
    public Stream Execute(string name) =>
        typeof(OpenEmbeddedResource).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"'{name}' is not embedded in the web build.");
}
