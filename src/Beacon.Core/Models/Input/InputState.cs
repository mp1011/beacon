namespace Beacon.Core.Models.Input;

/// <summary>Keyboard input, as supplied by the host.</summary>
public sealed class InputState
{
    public bool LeftHeld { get; set; }
    public bool RightHeld { get; set; }

    /// <summary>The way the held keys point: -1 left, 1 right, and 0 for neither or both.</summary>
    public int WalkDirection => (RightHeld ? 1 : 0) - (LeftHeld ? 1 : 0);

    /// <summary>Whether the down key is held now, which crouches a player on the ground.</summary>
    public bool DownHeld { get; set; }

    /// <summary>Whether the jump key is down now. Releasing it early shortens a jump.</summary>
    public bool JumpHeld { get; set; }

    /// <summary>A jump key press that no simulation step has consumed yet.</summary>
    public bool JumpPressed { get; set; }

    /// <summary>Whether the attack key is down now. Holding it at an unlit Beacon lights it.</summary>
    public bool AttackHeld { get; set; }

    /// <summary>An attack key press that no simulation step has consumed yet.</summary>
    public bool AttackPressed { get; set; }

    /// <summary>Number of a level the player asked to warp to that has not been loaded yet.</summary>
    public int? RequestedLevel { get; set; }

    /// <summary>Name of the enemy type of a test map the player asked for that has not been loaded yet.</summary>
    public string? RequestedEnemyTest { get; set; }

    /// <summary>Whether the player asked to return to the world, which has not been loaded yet.</summary>
    public bool WorldRequested { get; set; }
}
