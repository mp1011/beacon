namespace Beacon.Web.Tests.Commands.Rendering;

public class ListWorldHelpLinesTests
{
    private readonly WorldReloadState _state = new();
    private readonly TileMap _map = new();
    private readonly WorldStreaming _world = new();

    public ListWorldHelpLinesTests() => _world.Loaded = _map.Regions;

    /// <summary>Lines measured at one unit a character.</summary>
    private IReadOnlyList<string> List(int maxWidth = 100) =>
        new ListWorldHelpLines(_state, tileMap: _map, _world).Execute(measure: text => text.Length, maxWidth);

    [Fact]
    public void InTheWorldShowsTheReloadKey() =>
        Assert.Contains(expectedSubstring: "Alt + M", actualString: Assert.Single(List()));

    [Fact]
    public void OutsideTheWorldShowsNothing()
    {
        _world.Loaded = null;
        _state.Error = "failed";

        Assert.Empty(List());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void SaysThatAReloadIsUnderWay(bool requested, bool fetching)
    {
        (_state.Requested, _state.Fetching) = (requested, fetching);

        Assert.Contains(expectedSubstring: "Reloading", actualString: Assert.Single(List()));
    }

    [Fact]
    public void PutsTheWrappedFailureAboveTheKey()
    {
        _state.Error = "one two three\nabcdefghijkl";

        var lines = List(maxWidth: 8);

        Assert.Equal(expected: ["one two", "three", "abcdefgh", "ijkl"], actual: lines.Take(4));
        Assert.Contains(expectedSubstring: "Alt + M", actualString: string.Join(separator: " ", values: lines.Skip(4)));
    }
}
