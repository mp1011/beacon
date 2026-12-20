namespace Beacon.TileMaker.Tests.Commands.Tilesets;

public class ValidateAutoTileFieldsTests
{
    private static Dictionary<AutoSide, string> Sides(string left = "", string top = "") =>
        new() { [AutoSide.Left] = left, [AutoSide.Top] = top, [AutoSide.Right] = "", [AutoSide.Bottom] = "" };

    private static TilesetSheet TypedSheet()
    {
        var sheet = new TilesetSheet(name: "sheet", tilesX: 3, tilesY: 2);
        TileCommands.SetMetadata(sheet: sheet, x: 0, y: 0, type: "solid", tags: []);
        return sheet;
    }

    [Fact]
    public void ReportsACellTheSheetLacks()
    {
        using var sheet = TypedSheet();
        var messages = TileCommands.ValidateAutoFields(sheet, x: 0, y: 0, group: "", sides: Sides(left: "AB, ZZ"));
        var message = Assert.Single(messages);
        Assert.Contains(expectedSubstring: "ZZ", actualString: message);
        Assert.Contains(expectedSubstring: "Left", actualString: message);
    }

    [Fact]
    public void RejectsAutoRulesOnATileWithNoType()
    {
        using var sheet = TypedSheet();
        var messages = TileCommands.ValidateAutoFields(sheet, x: 1, y: 0, group: "grass", sides: Sides());
        Assert.Single(messages);
        Assert.Contains(expectedSubstring: "type", actualString: messages[0]);
    }

    [Fact]
    public void AcceptsValidFields()
    {
        using var sheet = TypedSheet();
        var messages = TileCommands.ValidateAutoFields(
            sheet: sheet,
            x: 0,
            y: 0,
            group: "grass",
            sides: Sides(left: "ab, BC", top: "AA")
        );
        Assert.Empty(messages);
    }

    [Fact]
    public void AcceptsEmptyFieldsOnATileWithNoType()
    {
        using var sheet = TypedSheet();
        var messages = TileCommands.ValidateAutoFields(sheet: sheet, x: 1, y: 0, group: " ", sides: Sides());
        Assert.Empty(messages);
    }
}
