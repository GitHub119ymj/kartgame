using UnityEngine;

/// <summary>
/// Vehicle configuration ScriptableObject.
/// Allows designers to tweak vehicle parameters without modifying code.
/// Create via Assets > Create > Kart > VehicleConfig.
/// When assigned to a vehicle, overrides its inspector defaults.
/// </summary>
[CreateAssetMenu(fileName = "VehicleConfig", menuName = "Kart/VehicleConfig")]
public class VehicleConfig : ScriptableObject
{
    public float maxSteerAngle = 15f;
    public float motorForce = 500f;
}
