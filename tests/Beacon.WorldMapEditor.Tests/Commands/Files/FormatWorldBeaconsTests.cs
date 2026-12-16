namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class FormatWorldBeaconsTests
{
    [Fact]
    public void WritesOneBeaconALine() =>
        Assert.Equal(
            expected: "{\n  \"beacons\": [\n    \"10,5\",\n    \"3,-4\"\n  ]\n}\n",
            actual: new FormatWorldBeacons().Execute(
                [new TileCoordinate(X: 10, Y: 5), new TileCoordinate(X: 3, Y: -4)]
            )
        );

    [Fact]
    public void WritesAnEmptyListThatReadsBack() =>
        Assert.Empty(new ParseWorldBeacons().Execute(new FormatWorldBeacons().Execute([])));
}
