
using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField, Min(100f)] private float maxHealth = 100f;

    private float baseMaxHealth;
    private float upgradeHealthBonus;
    private float waveHealthMultiplier = 1f;

    private DragonShield dragonShield;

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

        baseMaxHealth = Mathf.Max(100f, maxHealth);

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

    public void SetUpgradeBonus(float bonus)
    {
        upgradeHealthBonus = Mathf.Max(0f, bonus);

        RecalculateMaxHealth(true);

        Debug.Log(
            $"HEALTH UPGRADE: +{upgradeHealthBonus} | " +
            $"MAX HEALTH: {MaxHealth}",
            this
        );
    }

    public void ApplyWaveDifficulty(float healthMultiplier)
    {
        waveHealthMultiplier = Mathf.Max(0.1f, healthMultiplier);

        RecalculateMaxHealth(true);
    }

    private void RecalculateMaxHealth(bool resetCurrentHealth)
    {
        maxHealth =
            (baseMaxHealth + upgradeHealthBonus) *
            waveHealthMultiplier;

        maxHealth = Mathf.Max(1f, maxHealth);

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

        // Active shield blocks all incoming damage.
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
