using System.Collections;
using UnityEngine;

/// <summary>
/// Boost power-up effect strategy.
/// Multiplies the vehicle's motor force for a duration.
/// Stores baseMotorForce from the IVehicleController on first apply to prevent
/// repeated triggers from overwriting originalMotorForce with an already-boosted value.
/// </summary>
public class BoostEffect : IPowerUpEffect
{
    public PowerUpType Type => PowerUpType.RedBoost;
    public bool IsActive { get; private set; }

    private readonly IVehicleController controller;
    private float baseMotorForce;
    private bool hasBase;

    public BoostEffect(IVehicleController controller)
    {
        this.controller = controller;
    }

    public IEnumerator Apply(GameObject target, float duration)
    {
        IsActive = true;

        if (controller != null)
        {
            // Only capture the base value if we don't have one yet,
            // or if the previous boost has fully cleaned up (controller restored to base).
            // This prevents repeated triggers from saving the *boosted* value as "original".
            if (!hasBase)
            {
                baseMotorForce = controller.MotorForce;
                hasBase = true;
            }

            controller.MotorForce = baseMotorForce * 2.5f;
        }

        yield return new WaitForSeconds(duration);

        Cleanup();
    }

    public void Cancel()
    {
        Cleanup();
    }

    private void Cleanup()
    {
        if (hasBase && controller != null)
        {
            controller.MotorForce = baseMotorForce;
        }
        IsActive = false;
        hasBase = false;
    }
}
