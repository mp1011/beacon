namespace Beacon.Web.Tests.Commands.Input;

public class RestartEnemyTestFromKeysTests
{
    private readonly InputState _input = new();
    private readonly EnemyTestState _state = new();

    private void Press(params KeyboardKey[] keys) =>
        new RestartEnemyTestFromKeys(_input, _state).Execute(
            isDown: keys.Contains,
            isPressed: key => key == KeyboardKey.R && keys.Contains(key)
        );

    [Theory]
    [InlineData(KeyboardKey.RightAlt)]
    [InlineData(KeyboardKey.LeftAlt)]
    public void AltWithRRequestsTheLoadedTestMapAgain(KeyboardKey alt)
    {
        _state.Name = "JawBat";

        Press(alt, KeyboardKey.R);

        Assert.Equal(expected: "JawBat", actual: _input.RequestedEnemyTest);
    }

    [Fact]
    public void RWithoutAltRequestsNothing()
    {
        _state.Name = "JawBat";

        Press(KeyboardKey.R);

        Assert.Null(_input.RequestedEnemyTest);
    }

    [Fact]
    public void RequestsNothingWhenNoTestMapIsLoaded()
    {
        Press(KeyboardKey.RightAlt, KeyboardKey.R);

        Assert.Null(_input.RequestedEnemyTest);
    }
}
