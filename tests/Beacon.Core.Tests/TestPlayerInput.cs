namespace Beacon.Core.Tests;

/// <summary>Wires up <see cref="ApplyPlayerInput"/> for tests that apply one step of the player's input.</summary>
internal static class TestPlayerInput
{
    public static void Apply(Player player, InputState input) => new ApplyPlayerInput(
        new SetPlayerCrouch(player, input),
        new SetPlayerHorizontalVelocity(player, input),
        new TurnPlayer(player, input),
        new ApplyPlayerJump(
            new DropThroughPlatform(player, input),
            new StartPlayerJump(player, input, new LaunchJump()),
            new CutPlayerJump(player, input)
        )
    ).Execute();
}
