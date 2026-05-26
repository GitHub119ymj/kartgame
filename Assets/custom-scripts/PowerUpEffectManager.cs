using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages power-up effects using the Strategy pattern.
/// Each power-up type is handled by an IPowerUpEffect implementation.
/// To add a new power-up type: create a new IPowerUpEffect class and register it in InitializeEffects().
/// No existing effect code needs modification.
/// </summary>
public class PowerUpEffectManager : MonoBehaviour
{
    private Dictionary<PowerUpType, IPowerUpEffect> effects = new Dictionary<PowerUpType, IPowerUpEffect>();
    private Coroutine currentEffectCoroutine;
    private IPowerUpEffect currentEffect;
    private IVehicleController controller;
    private bool initialized;

    private void Awake()
    {
        controller = GetComponent<IVehicleController>();
    }

    private void Start()
    {
        InitializeEffects();
        initialized = true;
    }

    /// <summary>
    /// Register all power-up effect strategies here.
    /// Add new types by creating a new IPowerUpEffect and adding it to this method.
    /// </summary>
    private void InitializeEffects()
    {
        RegisterEffect(new SpinEffect());
        RegisterEffect(new BoostEffect(controller));
        RegisterEffect(new ReverseEffect());
    }

    private void RegisterEffect(IPowerUpEffect effect)
    {
        effects[effect.Type] = effect;
    }

    public void ApplyPowerUp(PowerUpType type, float duration)
    {
        if (!initialized) InitializeEffects();

        // Cancel current effect before applying new one
        if (currentEffectCoroutine != null)
        {
            StopCoroutine(currentEffectCoroutine);
            if (currentEffect != null && currentEffect.IsActive)
            {
                currentEffect.Cancel();
            }
            currentEffectCoroutine = null;
            currentEffect = null;
        }

        if (effects.TryGetValue(type, out var effect))
        {
            currentEffect = effect;
            currentEffectCoroutine = StartCoroutine(effect.Apply(gameObject, duration));
        }
    }

    /// <summary>
    /// Check if a specific power-up effect is currently active.
    /// Used by vehicle controllers to modify input/behavior accordingly.
    /// </summary>
    public bool IsEffectActive(PowerUpType type)
    {
        return effects.TryGetValue(type, out var effect) && effect.IsActive;
    }

    // Backward-compatible convenience methods
    public bool IsSpinning() => IsEffectActive(PowerUpType.YellowSpin);
    public bool IsReversed() => IsEffectActive(PowerUpType.BlueReverse);
}
