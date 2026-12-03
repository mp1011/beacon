namespace Beacon.Core.Models.Input;

/// <summary>Keyboard input, as supplied by the host.</summary>
public sealed class InputState
{
    public bool LeftHeld { get; set; }
    public bool RightHeld { get; set; }

    /// <summary>A jump key press that no simulation step has consumed yet.</summary>
    public bool JumpPressed { get; set; }

    /// <summary>Number of a level the player asked to warp to that has not been loaded yet.</summary>
    public int? RequestedLevel { get; set; }
}
