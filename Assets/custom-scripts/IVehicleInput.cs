/// <summary>
/// Interface for vehicle input providers.
/// Allows swapping input sources (keyboard, AI, gamepad) without changing vehicle logic.
/// </summary>
public interface IVehicleInput
{
    float Horizontal { get; }
    float Vertical { get; }
}
