
using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    public enum HealthType
    {
        Player,
        Enemy,
        Boss
    }

    [Header("Health Type")]
    [SerializeField] private HealthType healthType = HealthType.Enemy;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    private float baseMaxHealth;
    private float upgradeHealthBonus;
    private float waveHealthMultiplier = 1f;

    private DragonShield dragonShield;

    public HealthType Type => healthType;
    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<Health, float, float> OnHealthChanged;
    public event Action<Health, float> OnDamaged;
    public event Action<Health, float> OnHealed;
    public event Action<Health> OnDied;

    private void Awake()
    {
        dragonShield = GetComponent<DragonShield>();

        baseMaxHealth = maxHealth;

        RecalculateMaxHealth(false);

        Debug.Log(
            $"{gameObject.name} INITIAL MAX HEALTH: {MaxHealth}",
            this
        );
    }

    private void OnEnable()
    {
        ResetHealth();
    }

    // Set the base health from DragonData.
    public void SetBaseMaxHealth(float health)
    {
        if (healthType != HealthType.Player)
            return;

        baseMaxHealth = health;

        RecalculateMaxHealth(true);

        Debug.Log(
            $"PLAYER BASE HEALTH SET: {baseMaxHealth}\n" +
            $"FINAL MAX HEALTH: {MaxHealth}",
            this
        );
    }

    public void SetUpgradeBonus(float bonus)
    {
        if (healthType != HealthType.Player)
            return;

        upgradeHealthBonus = Mathf.Max(0f, bonus);

        RecalculateMaxHealth(true);

        Debug.Log(
            $"PLAYER HEALTH UPGRADE: +{upgradeHealthBonus} | " +
            $"MAX HEALTH: {MaxHealth}",
            this
        );
    }

    public void ApplyWaveDifficulty(float healthMultiplier)
    {
        if (healthType != HealthType.Player)
            return;

        waveHealthMultiplier = Mathf.Max(0.1f, healthMultiplier);

        RecalculateMaxHealth(true);
    }

    private void RecalculateMaxHealth(bool resetCurrentHealth)
    {
        if (healthType == HealthType.Player)
        {
            maxHealth =
                (baseMaxHealth + upgradeHealthBonus) *
                waveHealthMultiplier;
        }
        else
        {
            maxHealth = baseMaxHealth;
        }

        if (resetCurrentHealth)
        {
            ResetHealth();
        }
        else
        {
            CurrentHealth = maxHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        if (dragonShield != null && dragonShield.IsActive)
        {
            Debug.Log(
                $"{gameObject.name}: DAMAGE BLOCKED BY SHIELD!"
            );

            return;
        }

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Max(
            0f,
            CurrentHealth - damage
        );

        OnHealthChanged?.Invoke(
            this,
            previousHealth,
            CurrentHealth
        );

        OnDamaged?.Invoke(this, damage);

        if (CurrentHealth <= 0f)
            Die();

        Debug.Log(
            $"Current Health: {CurrentHealth}/{MaxHealth}"
        );
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Min(
            maxHealth,
            CurrentHealth + amount
        );

        float actualHealing =
            CurrentHealth - previousHealth;

        if (actualHealing <= 0f)
            return;

        OnHealthChanged?.Invoke(
            this,
            previousHealth,
            CurrentHealth
        );

        OnHealed?.Invoke(this, actualHealing);
    }

    public void ResetHealth()
    {
        float previousHealth = CurrentHealth;

        CurrentHealth = maxHealth;
        IsDead = false;

        OnHealthChanged?.Invoke(
            this,
            previousHealth,
            CurrentHealth
        );
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Debug.Log("HEALTH: Die() called!");

        if (OnDied == null)
            Debug.LogError("HEALTH: Nobody subscribed to OnDied!");
        else
            Debug.Log("HEALTH: OnDied subscribers found!");

        OnDied?.Invoke(this);
    }
}
