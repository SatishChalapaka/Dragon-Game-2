
using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(PooledObject))]
public class RewardPickup : MonoBehaviour
{
    public enum RewardType
    {
        Gold,
        Experience,
        Health,
        Shield
    }

    [Header("Reward Settings")]
    [SerializeField] private RewardType rewardType;
    [SerializeField] private int amount = 1;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Health Pickup Effect")]
    [SerializeField] private GameObject healthParticlePickup;

    private Transform dragon;
    private PooledObject pooledObject;

    private bool isCollected;

    public static event Action<RewardType, int> OnRewardCollected;

    public RewardType Type => rewardType;
    public int Amount => amount;

    private void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
    }

    private void OnEnable()
    {
        isCollected = false;
    }

    public void Initialize(
        RewardType type,
        int rewardAmount,
        Transform dragonTarget)
    {
        rewardType = type;
        amount = Mathf.Max(0, rewardAmount);
        dragon = dragonTarget;

        isCollected = false;
    }

    private void Update()
    {
        if (isCollected || dragon == null)
            return;

        // Move continuously toward the dragon along -Z.
        transform.position +=
            Vector3.back * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || dragon == null)
            return;

        Health dragonHealth =
            other.GetComponentInParent<Health>();

        if (dragonHealth == null)
            return;

        if (dragonHealth.transform != dragon)
            return;

        CollectReward(dragonHealth);
    }

    private void CollectReward(Health dragonHealth)
    {
        if (isCollected)
            return;

        // Mark collected before applying the reward.
        isCollected = true;

        switch (rewardType)
        {
            case RewardType.Gold:
                break;

            case RewardType.Experience:
                break;

            case RewardType.Health:
                float previousHealth =
                    dragonHealth.CurrentHealth;

                dragonHealth.Heal(amount);

                // Play the effect only if health was restored.
                if (dragonHealth.CurrentHealth > previousHealth)
                {
                    PlayHealthPickupEffect(dragonHealth.transform);
                }
                break;

            case RewardType.Shield:
                DragonShield shield =
                    dragonHealth.GetComponent<DragonShield>();

                if (shield == null)
                {
                    shield =
                        dragonHealth.gameObject.AddComponent<DragonShield>();
                }

                shield.ActivateShield(amount);
                break;
        }

        OnRewardCollected?.Invoke(rewardType, amount);

        Debug.Log(
            $"Collected {rewardType}: {amount}"
        );

        if (pooledObject != null)
            pooledObject.ReturnToPool();
    }


    private void PlayHealthPickupEffect(Transform target)
    {
        if (healthParticlePickup == null)
        {
            Debug.LogWarning(
                "RewardPickup: Health Particle Pickup prefab is not assigned!",
                this
            );
            return;
        }

        GameObject effect = Instantiate(
            healthParticlePickup,
            target
        );

        // Keep the effect at the dragon's local position.
        effect.transform.localPosition = Vector3.zero;
        effect.transform.localRotation = Quaternion.identity;

        ParticleSystem[] particles =
            effect.GetComponentsInChildren<ParticleSystem>(true);

        float destroyDelay = 0f;

        foreach (ParticleSystem particle in particles)
        {
            particle.Play(true);

            ParticleSystem.MainModule main = particle.main;

            float particleLifetime =
                main.duration + main.startLifetime.constantMax;

            destroyDelay = Mathf.Max(
                destroyDelay,
                particleLifetime
            );
        }

        if (destroyDelay > 0f)
            Destroy(effect, destroyDelay + 0.5f);
        else
            Destroy(effect, 3f);
    }

    private void OnDisable()
    {
        dragon = null;
        isCollected = false;
    }
}
