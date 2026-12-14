namespace Beacon.Web.Tests.Commands.Content;

public class LoadHudSheetTests
{
    [Fact]
    public void TheShippedSheetHasEveryPieceTheHudIsLaidOutFrom()
    {
        var sheet = new HudSheet();
        new LoadHudSheet(new OpenEmbeddedResource(), new ParseHudSheet(sheet)).Execute();

        var vitals = new PlayerVitals { Health = 1, MaxHealth = 2 };
        var layOut = new LayOutHud(sheet, vitals);
        for (var lights = 0; lights <= PlayerVitals.MaxLightCharges; lights++)
        {
            vitals.LightCharges = lights;
            Assert.NotEmpty(layOut.Execute());
        }
    }
}
