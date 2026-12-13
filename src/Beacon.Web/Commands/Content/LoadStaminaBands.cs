namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>stamina_bands.json</c> into the stamina bands. Run it once at startup.</summary>
public sealed class LoadStaminaBands(OpenEmbeddedResource openEmbeddedResource, ParseStaminaBands parseStaminaBands)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("stamina_bands.json"));
        parseStaminaBands.Execute(reader.ReadToEnd());
    }
}
