using System.Collections;
using DG.Tweening;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Hazard Prefabs")]
    [SerializeField] private GameObject standardDebrisPrefab;
    [SerializeField] private GameObject quickMeteorPrefab;
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private GameObject blackHolePrefab;

    [Header("Pickup Prefabs")]
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private GameObject shieldPickupPrefab;
    [SerializeField] private float minPickupSpawnTime = 8f;
    [SerializeField] private float maxPickupSpawnTime = 14f;

    [Header("Screen Bounds")]
    [SerializeField] private float boundX = 35f;
    [SerializeField] private float boundY = 35f;

    [Header("Spawn Safety Buffer")]
    [SerializeField] private float minSpawnDistanceFromPlayer = 4f;

    private float survivalTimer = 0f;

    private void Start()
    {
        StartCoroutine(EndlessSpawnRoutine());
        StartCoroutine(PickupSpawnRoutine());
    }

    private void Update()
    {
        survivalTimer += Time.deltaTime;
    }

    private IEnumerator EndlessSpawnRoutine()
    {
        yield return new WaitForSeconds(1.2f);

        while (true)
        {
            float currentInterval = Mathf.Max(0.15f, 1.3f - (survivalTimer * 0.03f));

            ExecuteRandomPattern();
            yield return new WaitForSeconds(currentInterval);
        }
    }

    private void ExecuteRandomPattern()
    {
        float rand = Random.value;

        if (survivalTimer < 20f)
        {
            if (rand < 0.5f) SpawnTargetedOrQuickMeteor();
            else SpawnSpreadingRing();
        }
        else if (survivalTimer < 45f)
        {
            if (rand < 0.35f) SpawnLinearSweep();
            else if (rand < 0.7f) SpawnQuickMeteorBarrage();
            else if (rand < 0.92f) SpawnSpreadingRing();
            else SpawnBlackHole(); 
        }
        else
        {
            if (rand < 0.25f) SpawnLinearSweep();
            else if (rand < 0.5f) SpawnQuickMeteorBarrage();
            else if (rand < 0.72f) SpawnHeavyMeteorShower();
            else if (rand < 0.90f) SpawnLaserSweep();
            else SpawnBlackHole(); 
        }
    }

    private void SpawnBlackHole()
    {
        if (blackHolePrefab == null) return;

        float spawnX = Random.Range(-boundX * 0.65f, boundX * 0.65f);
        float spawnY = Random.Range(-boundY * 0.65f, boundY * 0.65f);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

        int safetyCounter = 0;
        while (IsTooCloseToAnyPlayer(spawnPos) && safetyCounter < 10)
        {
            spawnX = Random.Range(-boundX * 0.65f, boundX * 0.65f);
            spawnY = Random.Range(-boundY * 0.65f, boundY * 0.65f);
            spawnPos = new Vector3(spawnX, spawnY, 0f);
            safetyCounter++;
        }

        Instantiate(blackHolePrefab, spawnPos, Quaternion.identity);
    }

    private IEnumerator PickupSpawnRoutine()
    {
        yield return new WaitForSeconds(5f);

        while (true)
        {
            float waitTime = Random.Range(minPickupSpawnTime, maxPickupSpawnTime);
            yield return new WaitForSeconds(waitTime);

            GameObject prefabToSpawn = (Random.value > 0.5f) ? healthPickupPrefab : shieldPickupPrefab;

            if (prefabToSpawn != null)
            {
                float randomX = Random.Range(-boundX * 0.75f, boundX * 0.75f);
                float randomY = Random.Range(-boundY * 0.75f, boundY * 0.75f);
                Vector3 randomPos = new Vector3(randomX, randomY, 0f);

                GameObject pickup = Instantiate(prefabToSpawn, randomPos, Quaternion.identity);

                Vector3 targetScale = prefabToSpawn.transform.localScale;
                pickup.transform.localScale = Vector3.zero;
                pickup.transform.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack).SetLink(pickup);
            }
        }
    }

    private void SpawnSpreadingRing()
    {
        if (standardDebrisPrefab == null) return;

        Vector2 center = new Vector2(Random.Range(-boundX * 0.5f, boundX * 0.5f), Random.Range(-boundY * 0.5f, boundY * 0.5f));
        int count = 8;
        float radius = 1.8f;

        for (int i = 0; i < count; i++)
        {
            float angle = i * (Mathf.PI * 2f / count);
            Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            Vector3 spawnPos = (Vector3)center + offset;

            GameObject debris = Instantiate(standardDebrisPrefab, spawnPos, Quaternion.identity);
            PlaySpawnAnimation(debris);

            Vector2 driftDir = offset.normalized;
            Vector2 velocity = driftDir * 8f;

            if (debris.TryGetComponent<HazardMover>(out var mover))
            {
                mover.InitializeVelocity(velocity);
            }
        }
    }

    private void SpawnTargetedOrQuickMeteor()
    {
        GameObject prefabToUse = (Random.value > 0.2f) ? quickMeteorPrefab : standardDebrisPrefab;
        if (prefabToUse == null) return;

        Vector3 spawnPos = GetSafeSpawnPosition();
        GameObject hazard = Instantiate(prefabToUse, spawnPos, Quaternion.identity);
        PlaySpawnAnimation(hazard);

        Vector2 targetDir = -spawnPos.normalized;
        GameObject player = GetClosestPlayer(spawnPos);
        if (player != null)
        {
            targetDir = (player.transform.position - spawnPos).normalized;
        }

        float speed = (prefabToUse == quickMeteorPrefab) ? 25f : 16f;
        Vector2 velocity = targetDir * speed;

        if (hazard.TryGetComponent<HazardMover>(out var mover))
        {
            mover.InitializeVelocity(velocity);
        }
    }

    private void SpawnLinearSweep()
    {
        if (standardDebrisPrefab == null) return;

        Vector3 spawnPos = GetSafeSpawnPosition();
        GameObject debris = Instantiate(standardDebrisPrefab, spawnPos, Quaternion.identity);
        PlaySpawnAnimation(debris);

        Vector2 dir = -spawnPos.normalized;
        Vector2 velocity = dir * 18f;

        if (debris.TryGetComponent<HazardMover>(out var mover))
        {
            mover.InitializeVelocity(velocity);
        }
    }

    private void SpawnQuickMeteorBarrage()
    {
        if (quickMeteorPrefab == null) return;

        Vector3 spawnPos = GetSafeSpawnPosition();
        GameObject meteor = Instantiate(quickMeteorPrefab, spawnPos, Quaternion.identity);
        PlaySpawnAnimation(meteor);

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        Vector2 velocity = randomDir * 30f;

        if (meteor.TryGetComponent<HazardMover>(out var mover))
        {
            mover.InitializeVelocity(velocity);
        }
    }

    private void SpawnHeavyMeteorShower()
    {
        if (quickMeteorPrefab == null) return;

        for (int i = 0; i < 4; i++)
        {
            Vector3 spawnPos = GetSafeSpawnPosition();
            GameObject meteor = Instantiate(quickMeteorPrefab, spawnPos, Quaternion.identity);
            PlaySpawnAnimation(meteor);

            Vector2 randomDir = Random.insideUnitCircle.normalized;
            Vector2 velocity = randomDir * 28f;

            if (meteor.TryGetComponent<HazardMover>(out var mover))
            {
                mover.InitializeVelocity(velocity);
            }
        }
    }

    private void SpawnLaserSweep()
    {
        if (laserPrefab == null) return;

        Vector3 spawnPos = GetSafeSpawnPosition();
        GameObject laser = Instantiate(laserPrefab, spawnPos, Quaternion.identity);
        PlaySpawnAnimation(laser);

        Vector2 laserDir = Random.insideUnitCircle.normalized;
        Vector2 velocity = laserDir * 24f;

        if (laser.TryGetComponent<HazardMover>(out var mover))
        {
            mover.InitializeVelocity(velocity);
        }
    }

    private void PlaySpawnAnimation(GameObject hazard)
    {
        if (hazard == null) return;

        Vector3 originalScale = hazard.transform.localScale;
        hazard.transform.localScale = Vector3.zero;
        hazard.transform.DOScale(originalScale, 0.35f).SetEase(Ease.OutBack).SetLink(hazard);
    }

    private Vector3 GetSafeSpawnPosition()
    {
        Vector3 spawnPos = GetRandomEdgePosition();
        int safetyCounter = 0;

        while (IsTooCloseToAnyPlayer(spawnPos) && safetyCounter < 10)
        {
            spawnPos = GetRandomEdgePosition();
            safetyCounter++;
        }

        return spawnPos;
    }

    private bool IsTooCloseToAnyPlayer(Vector3 pos)
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in players)
        {
            if (p != null && Vector3.Distance(pos, p.transform.position) < minSpawnDistanceFromPlayer)
            {
                return true;
            }
        }
        return false;
    }

    private GameObject GetClosestPlayer(Vector3 pos)
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject p in players)
        {
            if (p != null)
            {
                float dist = Vector3.Distance(pos, p.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = p;
                }
            }
        }
        return closest;
    }

    private Vector3 GetRandomEdgePosition()
    {
        int edge = Random.Range(0, 4);
        switch (edge)
        {
            case 0: return new Vector3(boundX, Random.Range(-boundY, boundY), 0f);
            case 1: return new Vector3(-boundX, Random.Range(-boundY, boundY), 0f);
            case 2: return new Vector3(Random.Range(-boundX, boundX), boundY, 0f);
            default: return new Vector3(Random.Range(-boundX, boundX), -boundY, 0f);
        }
    }
}