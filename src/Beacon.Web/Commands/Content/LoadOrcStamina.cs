namespace Beacon.Web.Commands.Content;

/// <summary>Reads the embedded <c>orc.stamina.json</c> onto the orc: its maximum, recovery and action costs. Run it once at startup.</summary>
public sealed class LoadOrcStamina(OpenEmbeddedResource openEmbeddedResource, ParseEnemyStamina parseEnemyStamina, Orc orc)
{
    public void Execute()
    {
        using var reader = new StreamReader(openEmbeddedResource.Execute("orc.stamina.json"));
        parseEnemyStamina.Execute(enemy: orc, json: reader.ReadToEnd());
    }
}
