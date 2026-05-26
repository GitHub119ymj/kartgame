using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public List<Transform> spawnPoints;
    public float spawnInterval = 10f;
    public float powerUpDuration = 3f;
    public float cylinderSize = 1f;

    [Header("PowerUp Configs (optional, overrides inspector defaults)")]
    public List<PowerUpConfig> powerUpConfigs;

    private void Start()
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points assigned to PowerUpSpawner!");
            return;
        }

        StartCoroutine(SpawnPowerUpsRoutine());
    }

    private IEnumerator SpawnPowerUpsRoutine()
    {
        while (true)
        {
            SpawnPowerUp();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnPowerUp()
    {
        if (spawnPoints.Count == 0) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

        // Use config-based spawning if configs are available
        if (powerUpConfigs != null && powerUpConfigs.Count > 0)
        {
            SpawnFromConfig(spawnPoint);
            return;
        }

        // Fallback: original behavior using inspector defaults
        SpawnDefault(spawnPoint);
    }

    private void SpawnFromConfig(Transform spawnPoint)
    {
        PowerUpConfig cfg = powerUpConfigs[Random.Range(0, powerUpConfigs.Count)];

        GameObject powerUpObject = CreatePowerUpCylinder(cfg.type, cfg.displayColor, cfg.cylinderSize);
        powerUpObject.transform.position = spawnPoint.position;
        powerUpObject.transform.rotation = spawnPoint.rotation;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = cfg.type;
        powerUp.duration = cfg.duration;
        powerUp.rotationSpeed = cfg.rotationSpeed;
        powerUp.config = cfg;

        Rigidbody rb = powerUpObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void SpawnDefault(Transform spawnPoint)
    {
        PowerUpType randomType = (PowerUpType)Random.Range(0, 3);
        Color color = GetDefaultColor(randomType);

        GameObject powerUpObject = CreatePowerUpCylinder(randomType, color, cylinderSize);
        powerUpObject.transform.position = spawnPoint.position;
        powerUpObject.transform.rotation = spawnPoint.rotation;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = randomType;
        powerUp.duration = powerUpDuration;

        Rigidbody rb = powerUpObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private static Color GetDefaultColor(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.YellowSpin: return Color.yellow;
            case PowerUpType.RedBoost: return Color.red;
            case PowerUpType.BlueReverse: return Color.blue;
            default: return Color.white;
        }
    }

    private GameObject CreatePowerUpCylinder(PowerUpType type, Color color, float size)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.localScale = new Vector3(size, size * 0.5f, size);
        cylinder.name = "PowerUp_" + type.ToString();
        cylinder.tag = "PowerUp";

        Renderer renderer = cylinder.GetComponent<Renderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        renderer.material = material;

        Collider collider = cylinder.GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        return cylinder;
    }
}
