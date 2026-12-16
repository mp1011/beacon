namespace Beacon.Core.Tests.Commands.World;

public class ParseWorldBeaconsTests
{
    [Fact]
    public void ReadsTheTilesInFileOrder()
    {
        var beacons = new ParseWorldBeacons().Execute("""{ "beacons": [ "10,5", "3,-4" ] }""");

        Assert.Equal(expected: [new TileCoordinate(X: 10, Y: 5), new TileCoordinate(X: 3, Y: -4)], actual: beacons);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("""{ "beacons": {} }""")]
    [InlineData("""{ "beacons": [], "other": 1 }""")]
    [InlineData("""{ "beacons": [ "1" ] }""")]
    [InlineData("""{ "beacons": [ "1,2,3" ] }""")]
    [InlineData("""{ "beacons": [ "a,2" ] }""")]
    [InlineData("""{ "beacons": [ 12 ] }""")]
    public void RejectsAFileASaveWouldNotKeep(string json) =>
        Assert.Throws<FormatException>(() => new ParseWorldBeacons().Execute(json));
}
