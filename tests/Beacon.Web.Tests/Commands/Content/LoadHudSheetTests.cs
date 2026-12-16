namespace Beacon.Web.Tests.Commands.Content;

public class LoadHudSheetTests
{
    [Fact]
    public void TheShippedSheetHasEveryPieceTheHudIsLaidOutFrom()
    {
        var sheet = new HudSheet();
        new LoadHudSheet(new OpenEmbeddedResource(), new ParseHudSheet(sheet)).Execute();

        var vitals = new PlayerVitals { Health = 1, MaxHealth = 2 };
        var map = new TileMap();
        var type = new FindTileType(tileMap: map, new FindTileCell(map));
        var measure = new MeasureLightDistance(tileMap: map, new LightMap(), findTileType: type);
        var findDarkLevel = new FindDarkLevel(new DarkLevelBands(), measureLightDistance: measure);
        var layOut = new LayOutHud(sheet, vitals, new FindPlayerDarkLevel(new Player(), findDarkLevel));
        for (var lights = 0; lights <= PlayerVitals.MaxLightCharges; lights++)
        {
            vitals.LightCharges = lights;
            Assert.NotEmpty(layOut.Execute());
        }
    }
}
