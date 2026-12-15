using System.Text.RegularExpressions;

namespace Beacon.Core.Tests.Commands.Behavior;

public class ParsePlayerStatsTests
{
    private const string Json = """
        { "moveSpeed": 111, "jumpHeight": 22, "acceleration": 33, "deceleration": 44, "releasedJumpSpeed": 55,
          "coyoteSteps": 3, "jumpBufferSteps": 2, "stompBounceSpeed": 66, "stompDamage": 7 }
        """;

    private readonly Player _player = new();

    private void Parse(string json) => new ParsePlayerStats().Execute(player: _player, json);

    [Fact]
    public void SetsEveryTuningValue()
    {
        Parse(Json);

        Assert.Equal(
            expected: (111, 22, 33, 44, 55, 3, 2, 66, 7),
            actual: (_player.MoveSpeed, _player.JumpHeight, _player.Acceleration, _player.Deceleration, _player.ReleasedJumpSpeed,
                _player.CoyoteSteps, _player.JumpBufferSteps, _player.StompBounceSpeed, _player.StompDamage)
        );
    }

    [Fact]
    public void ConfiguredAccelerationAndSpeedDriveTheWalk()
    {
        Parse(Json);
        var input = new InputState { RightHeld = true };
        var walk = new SetPlayerHorizontalVelocity(player: _player, input: input);

        for (var i = 0; i < 10; i++)
        {
            walk.Execute();
        }

        Assert.Equal(expected: 111, actual: _player.Velocity.X);
    }

    [Fact]
    public void ConfiguredStompDamageIsDeductedFromTheOrc()
    {
        Parse(Json);
        var orc = new Orc();
        var before = orc.Health;

        orc.ChangeHealth(-_player.StompDamage);

        Assert.Equal(expected: before - 7, actual: orc.Health);
    }

    [Theory]
    [InlineData("moveSpeed", 0)]
    [InlineData("jumpHeight", 0)]
    [InlineData("stompDamage", -1)]
    [InlineData("coyoteSteps", -1)]
    public void RejectsOutOfRangeValues(string name, int value)
    {
        var json = Regex.Replace(
            input: Json,
            pattern: $"\"{name}\": -?\\d+",
            replacement: $"\"{name}\": {value}"
        );

        Assert.Throws<FormatException>(() => Parse(json));
    }
}
