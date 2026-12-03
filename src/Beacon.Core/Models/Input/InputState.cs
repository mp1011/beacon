namespace Beacon.Core.Models.Input;

/// <summary>Keys held during the current frame, as supplied by the host.</summary>
public sealed class InputState
{
    public bool LeftHeld { get; set; }
    public bool RightHeld { get; set; }
}
