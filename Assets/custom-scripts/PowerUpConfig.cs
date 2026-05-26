using UnityEngine;

/// <summary>
/// Power-up configuration ScriptableObject.
/// Allows designers to tweak power-up parameters without modifying code.
/// Create via Assets > Create > Kart > PowerUpConfig.
/// </summary>
[CreateAssetMenu(fileName = "PowerUpConfig", menuName = "Kart/PowerUpConfig")]
public class PowerUpConfig : ScriptableObject
{
    public PowerUpType type;
    public float duration = 3f;
    public float rotationSpeed = 90f;
    public Color displayColor = Color.white;
    public float cylinderSize = 1f;
}
