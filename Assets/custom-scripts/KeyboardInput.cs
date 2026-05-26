using UnityEngine;

/// <summary>
/// Keyboard input provider. Reads from Unity's traditional Input system.
/// </summary>
public class KeyboardInput : IVehicleInput
{
    public float Horizontal => Input.GetAxis("Horizontal");
    public float Vertical => -Input.GetAxis("Vertical");
}
