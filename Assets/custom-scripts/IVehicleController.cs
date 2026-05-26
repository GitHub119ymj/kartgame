/// <summary>
/// Interface for vehicle controllers.
/// Provides a uniform API for systems (like power-ups) to interact with vehicles,
/// decoupling them from specific implementations.
/// </summary>
public interface IVehicleController
{
    float MotorForce { get; set; }
    float MaxSteerAngle { get; }
    float CurrentSpeed { get; }
}
