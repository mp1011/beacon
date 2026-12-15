namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>knockback.json</c> into the knockback settings. Run it once at startup.</summary>
public sealed class LoadKnockbackSettings(OpenEmbeddedResource openEmbeddedResource, ParseKnockbackSettings parseKnockbackSettings)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("knockback.json"));
        parseKnockbackSettings.Execute(reader.ReadToEnd());
    }
}
