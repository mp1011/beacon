namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class FormatWorldRegionsTests
{
    [Fact]
    public void WritesOneRegionALine()
    {
        var json = new FormatWorldRegions().Execute(
            [
                TestEditing.Region(name: "a", x: 1, y: -2, width: 16, height: 17),
                TestEditing.Region(name: "b", x: 30, y: 4),
            ]
        );

        Assert.Equal(
            expected: "{\n  \"regions\": {\n    \"a\": \"1,-2,16,17\",\n    \"b\": \"30,4,20,20\"\n  }\n}\n",
            actual: json
        );
    }
}
