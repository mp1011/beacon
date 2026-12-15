namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the player's stats JSON onto them: <c>moveSpeed</c>, <c>jumpHeight</c>, <c>acceleration</c>, <c>deceleration</c>,
/// <c>releasedJumpSpeed</c>, <c>coyoteSteps</c>, <c>jumpBufferSteps</c>, <c>stompBounceSpeed</c> and <c>stompDamage</c>.
/// Throws <see cref="FormatException"/> for a value below zero, or a speed, height or acceleration below 1.
/// </summary>
public sealed class ParsePlayerStats
{
    public void Execute(Player player, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var moveSpeed = Read(root: root, name: "moveSpeed", min: 1);
        var jumpHeight = Read(root: root, name: "jumpHeight", min: 1);
        var acceleration = Read(root: root, name: "acceleration", min: 1);
        var deceleration = Read(root: root, name: "deceleration", min: 1);
        var releasedJumpSpeed = Read(root: root, name: "releasedJumpSpeed", min: 0);
        var coyoteSteps = Read(root: root, name: "coyoteSteps", min: 0);
        var jumpBufferSteps = Read(root: root, name: "jumpBufferSteps", min: 0);
        var stompBounceSpeed = Read(root: root, name: "stompBounceSpeed", min: 0);
        var stompDamage = Read(root: root, name: "stompDamage", min: 0);

        player.MoveSpeed = moveSpeed;
        player.JumpHeight = jumpHeight;
        player.Acceleration = acceleration;
        player.Deceleration = deceleration;
        player.ReleasedJumpSpeed = releasedJumpSpeed;
        player.CoyoteSteps = coyoteSteps;
        player.JumpBufferSteps = jumpBufferSteps;
        player.StompBounceSpeed = stompBounceSpeed;
        player.StompDamage = stompDamage;
    }

    private static int Read(JsonElement root, string name, int min)
    {
        var value = root.GetProperty(name).GetInt32();
        if (value < min)
        {
            throw new FormatException($"Player '{name}' must be at least {min} ({value}).");
        }

        return value;
    }
}
