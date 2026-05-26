using System.Collections;
using UnityEngine;

/// <summary>
/// Reverse power-up effect strategy.
/// Reverses the vehicle's input controls for a duration.
/// The vehicle controller checks IsEffectActive(PowerUpType.BlueReverse) to negate input.
/// </summary>
public class ReverseEffect : IPowerUpEffect
{
    public PowerUpType Type => PowerUpType.BlueReverse;
    public bool IsActive { get; private set; }

    public IEnumerator Apply(GameObject target, float duration)
    {
        IsActive = true;
        yield return new WaitForSeconds(duration);
        IsActive = false;
    }

    public void Cancel()
    {
        IsActive = false;
    }
}
