namespace Beacon.Web.Tests.Commands.Input;

public class RequestLevelFromKeysTests
{
    private readonly InputState _input = new();

    private void Press(params KeyboardKey[] keys) => new RequestLevelFromKeys(_input).Execute(keys.Contains);

    [Theory]
    [InlineData(KeyboardKey.One, 1)]
    [InlineData(KeyboardKey.Two, 2)]
    public void ANumberKeyRequestsItsLevel(KeyboardKey key, int level)
    {
        Press(key);

        Assert.Equal(level, _input.RequestedLevel);
    }

    [Fact]
    public void OtherKeysRequestNothingAndKeepAPendingRequest()
    {
        Press(KeyboardKey.Three);
        Assert.Null(_input.RequestedLevel);

        _input.RequestedLevel = 2;
        Press();

        Assert.Equal(2, _input.RequestedLevel);
    }
}
