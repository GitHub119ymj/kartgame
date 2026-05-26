using System.Collections;
using UnityEngine;

/// <summary>
/// Strategy interface for power-up effects.
/// Each power-up type implements this interface to define its behavior.
/// Adding a new power-up type only requires a new IPowerUpEffect implementation
/// and registration in PowerUpEffectManager - no existing effect code needs modification.
/// </summary>
public interface IPowerUpEffect
{
    PowerUpType Type { get; }
    bool IsActive { get; }
    IEnumerator Apply(GameObject target, float duration);
    void Cancel();
}
