namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class RefreshLightLevelsTests
{
    [Fact]
    public void RendersTheLightOfTheCheckedBeaconsInPlaceOfTheOldPicture()
    {
        var beacon = new TileCoordinate(X: 3, Y: 2);
        var state = TestEditing.LightState(width: 50, height: 5);
        state.Beacons.Add(beacon);
        state.LitBeacons.Add(beacon);
        var lightMap = new LightMap();
        using var images = new WorldImages();
        var old = new Bitmap(width: 1, height: 1);
        images.LightLevels = old;
        var refresh = new RefreshLightLevels(
            lightBeacons: TestEditing.LightBeacons(lightMap),
            render: TestEditing.RenderLight(lightMap),
            images
        );

        refresh.Execute(state);

        Assert.NotSame(expected: old, actual: images.LightLevels);
        Assert.Equal(expected: Color.White.ToArgb(), actual: images.LightLevels!.GetPixel(x: 4, y: 2).ToArgb());
        Assert.Equal(expected: Color.Black.ToArgb(), actual: images.LightLevels.GetPixel(x: 45, y: 2).ToArgb());
    }
}
