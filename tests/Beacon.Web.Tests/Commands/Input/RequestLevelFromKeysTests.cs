namespace Beacon.Web.Tests.Commands.Input;

public class RequestLevelFromKeysTests
{
    private readonly InputState _input = new();

    private void Press(params KeyboardKey[] keys) => new RequestLevelFromKeys(_input).Execute(keys.Contains);

    [Theory]
    [InlineData(KeyboardKey.One, 1)]
    [InlineData(KeyboardKey.Two, 2)]
    [InlineData(KeyboardKey.Three, 3)]
    public void ANumberKeyRequestsItsLevel(KeyboardKey key, int level)
    {
        Press(key);

        Assert.Equal(expected: level, actual: _input.RequestedLevel);
    }

    [Fact]
    public void KeyZeroRequestsTheWorld()
    {
        _input.RequestedLevel = 2;

        Press(KeyboardKey.Zero);

        Assert.True(_input.WorldRequested);
        Assert.Null(_input.RequestedLevel);
    }

    [Fact]
    public void ANumberKeyReplacesARequestForTheWorld()
    {
        _input.WorldRequested = true;

        Press(KeyboardKey.One);

        Assert.False(_input.WorldRequested);
    }

    [Fact]
    public void OtherKeysRequestNothingAndKeepAPendingRequest()
    {
        Press(KeyboardKey.Four);
        Assert.Null(_input.RequestedLevel);

        _input.RequestedLevel = 2;
        Press();

        Assert.Equal(expected: 2, actual: _input.RequestedLevel);
    }
}
