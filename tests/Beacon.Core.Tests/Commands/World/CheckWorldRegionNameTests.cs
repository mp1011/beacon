namespace Beacon.Core.Tests.Commands.World;

public class CheckWorldRegionNameTests
{
    private static readonly WorldRegion[] Taken =
        [new(Name: "taken", Bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20))];

    private static string? Check(string name, int index) =>
        new CheckWorldRegionName().Execute(regions: Taken, name, index);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("taken")]
    [InlineData("Island")]
    [InlineData("a-b")]
    [InlineData("a b")]
    [InlineData("caf\u00e9")]
    [InlineData("con")]
    [InlineData("prn")]
    [InlineData("aux")]
    [InlineData("nul")]
    [InlineData("com1")]
    [InlineData("lpt9")]
    public void Refuses(string name) => Assert.NotNull(Check(name, index: -1));

    [Theory]
    [InlineData("island_temple_2", -1)]
    [InlineData("taken", 0)]
    [InlineData("console", -1)]
    [InlineData("com", -1)]
    public void Accepts(string name, int index) => Assert.Null(Check(name, index));
}
