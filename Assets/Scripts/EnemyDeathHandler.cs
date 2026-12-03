
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PooledObject))]
public class EnemyDeathHandler : MonoBehaviour
{
    [Header("Death Effect")]
    [SerializeField] private GameObject deathEffectPrefab;

    [Header("Gold Rewards")]
    [SerializeField] private GameObject goldPrefab;
    [SerializeField, Min(0)] private int goldDropAmount = 1;

    [Header("XP Rewards")]
    [SerializeField] private GameObject xpPrefab;
    [SerializeField, Min(0)] private int xpDropAmount = 10;
    [SerializeField, Range(0f, 1f)] private float xpDropChance = 0.35f;

    [Header("Drop Settings")]
    [SerializeField, Min(0f)] private float scatterRadius = 0.8f;

    [Header("Health Rewards")]
    [SerializeField] private GameObject healthPrefab;
    [SerializeField, Range(0f, 1f)] private float healthDropChance = 0.08f;
    [SerializeField, Min(1)] private int healthRestoreAmount = 25;

    [Header("Shield Rewards")]
    [SerializeField] private GameObject shieldPrefab;
    [SerializeField, Range(0f, 1f)] private float shieldDropChance = 0.05f;
    [SerializeField, Min(1)] private int shieldDuration = 5;

    private Health health;
    private PooledObject pooledObject;
    private ObjectPoolManager poolManager;
    private Transform dragon;

    private void Awake()
    {
        health = GetComponent<Health>();
        pooledObject = GetComponent<PooledObject>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDied += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDied -= HandleDeath;
        }
    }

    public void Initialize(
        ObjectPoolManager manager,
        Transform dragonTarget)
    {
        poolManager = manager;
        dragon = dragonTarget;
    }

    private void HandleDeath(Health enemyHealth)
    {
        SpawnDeathEffect();
        SpawnRewards();

        if (pooledObject != null)
            pooledObject.ReturnToPool();
    }

    private void SpawnDeathEffect()
    {
        if (deathEffectPrefab == null || poolManager == null)
            return;

        GameObject effect = poolManager.Get(
            deathEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        if (effect == null)
            return;

        PooledParticleEffect particleEffect =
            effect.GetComponent<PooledParticleEffect>();

        if (particleEffect != null)
        {
            particleEffect.PlayEffect();
        }
    }

    private void SpawnRewards()
    {
        if (poolManager == null)
            return;

        // Guaranteed gold drop.
        SpawnReward(
            goldPrefab,
            RewardPickup.RewardType.Gold,
            1,
            goldDropAmount
        );

        // Independent XP drop chance.
        if (Random.value <= xpDropChance)
        {
            SpawnReward(
                xpPrefab,
                RewardPickup.RewardType.Experience,
                xpDropAmount,
                1
            );
        }

        // Independent health drop chance.
        if (Random.value <= healthDropChance)
        {
            SpawnReward(
                healthPrefab,
                RewardPickup.RewardType.Health,
                healthRestoreAmount,
                1
            );
        }

        // Independent shield drop chance.
        if (Random.value <= shieldDropChance)
        {
            SpawnReward(
                shieldPrefab,
                RewardPickup.RewardType.Shield,
                shieldDuration,
                1
            );
        }
    }

    private void SpawnReward(
        GameObject prefab,
        RewardPickup.RewardType rewardType,
        int rewardAmount,
        int dropCount)
    {
        if (prefab == null || dropCount <= 0 || rewardAmount <= 0)
            return;

        for (int i = 0; i < dropCount; i++)
        {
            Vector2 randomOffset =
                Random.insideUnitCircle * scatterRadius;

            Vector3 spawnPosition = transform.position +
                new Vector3(
                    randomOffset.x,
                    0f,
                    randomOffset.y
                );

            GameObject reward = poolManager.Get(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            if (reward == null)
                continue;

            RewardPickup pickup =
                reward.GetComponent<RewardPickup>();

            if (pickup != null)
            {
                pickup.Initialize(
                    rewardType,
                    rewardAmount,
                    dragon
                );
            }
            else
            {
                Debug.LogError(
                    $"EnemyDeathHandler: RewardPickup missing on {prefab.name}!",
                    prefab
                );
            }
        }
    }
}
