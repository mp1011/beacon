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

    [Fact]
    public void ReadsBackWhatIsFormattedInOrder()
    {
        WorldRegion[] regions =
        [
            TestEditing.Region(name: "zeta", x: 5, y: -300, width: 16, height: 256),
            TestEditing.Region(name: "alpha", x: 100, y: 40),
        ];

        var read = TestEditing.ParseRegions().Execute(new FormatWorldRegions().Execute(regions));

        Assert.Equal(expected: regions, actual: read);
    }

    [Fact]
    public void ReadsNoRegions() =>
        Assert.Empty(TestEditing.ParseRegions().Execute(new FormatWorldRegions().Execute([])));
}
