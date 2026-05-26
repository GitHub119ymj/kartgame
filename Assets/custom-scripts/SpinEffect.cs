using System.Collections;
using UnityEngine;

/// <summary>
/// Spin power-up effect strategy.
/// Makes the vehicle spin uncontrollably for a duration.
/// </summary>
public class SpinEffect : IPowerUpEffect
{
    public PowerUpType Type => PowerUpType.YellowSpin;
    public bool IsActive { get; private set; }

    private Rigidbody targetRb;

    public IEnumerator Apply(GameObject target, float duration)
    {
        IsActive = true;
        targetRb = target.GetComponent<Rigidbody>();
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (targetRb != null)
            {
                targetRb.angularVelocity = new Vector3(0, 180f * Mathf.Deg2Rad, 0);
            }
            yield return null;
        }

        Cleanup();
    }

    public void Cancel()
    {
        Cleanup();
    }

    private void Cleanup()
    {
        if (targetRb != null)
        {
            targetRb.angularVelocity = Vector3.zero;
        }
        IsActive = false;
    }
}
