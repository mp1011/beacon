namespace Beacon.Web.Tests.Commands.Input;

public class RequestWorldReloadFromKeysTests
{
    private readonly WorldReloadState _state = new();
    private readonly TileMap _map = new();
    private readonly WorldStreaming _world = new();

    public RequestWorldReloadFromKeysTests() => _world.Loaded = _map.Regions;

    private void Press(KeyboardKey[] down, params KeyboardKey[] pressed) =>
        new RequestWorldReloadFromKeys(
            _state,
            tileMap: _map,
            _world,
            player: new Player(),
            new PlayerVitals()
        )
            .Execute(isDown: down.Contains, isPressed: pressed.Contains);

    [Theory]
    [InlineData(KeyboardKey.LeftAlt)]
    [InlineData(KeyboardKey.RightAlt)]
    public void AltWithMRequestsAReloadAndClearsTheLastFailure(KeyboardKey alt)
    {
        _state.Error = "failed";

        Press(down: [alt], KeyboardKey.M);

        Assert.True(_state.Requested);
        Assert.Null(_state.Error);
    }

    [Fact]
    public void MAloneRequestsNothing()
    {
        Press(down: [], KeyboardKey.M);

        Assert.False(_state.Requested);
    }

    [Fact]
    public void OutsideTheWorldRequestsNothing()
    {
        _world.Loaded = null;

        Press(down: [KeyboardKey.LeftAlt], KeyboardKey.M);

        Assert.False(_state.Requested);
    }

    [Fact]
    public void WhileFetchingRequestsNothingMore()
    {
        _state.Fetching = true;

        Press(down: [KeyboardKey.LeftAlt], KeyboardKey.M);

        Assert.False(_state.Requested);
    }
}
