namespace Beacon.RegionEditor.Tests.Commands.Files;

public class FormatRegionJsonTests
{
    [Fact]
    public void WritesRegionsInOrderInTheShippedLayout()
    {
        var document = new RegionDocument(
            path: "",
            regions:
            [
                new NamedRegion(Name: "zed", Rect: new PixelRect(X: 1, Y: 2, Width: 3, Height: 4)),
                new NamedRegion(Name: "a\"b", Rect: new PixelRect(X: 5, Y: 6, Width: 7, Height: 8)),
            ]
        );

        Assert.Equal(
            expected: "{\n    \"regions\": {\n        \"zed\": \"1,2,3,4\",\n        \"a\\u0022b\": \"5,6,7,8\"\n    }\n}\n",
            actual: new FormatRegionJson().Execute(document)
        );
    }

    [Fact]
    public void WritesAnEmptySheet() =>
        Assert.Equal(
            expected: "{\n    \"regions\": {\n    }\n}\n",
            actual: new FormatRegionJson().Execute(RegionDocument.Empty)
        );
}
