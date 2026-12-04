
using UnityEngine;
using UnityEngine.UI;

public class DragonHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider healthSlider;

    private Health playerHealth;
    private bool isSubscribed;

    public void Initialize(Health health)
    {
        if (health == null)
        {
            Debug.LogError("DragonHealthUI: Health reference is missing!");
            return;
        }

        if (healthSlider == null)
        {
            Debug.LogError("DragonHealthUI: Health Slider is not assigned!");
            return;
        }

        Unsubscribe();

        playerHealth = health;

        if (isActiveAndEnabled)
            Subscribe();

        RefreshHealthBar();

        Debug.Log(
            $"DragonHealthUI INITIALIZED\n" +
            $"Player: {playerHealth.gameObject.name}\n" +
            $"Max Health: {playerHealth.MaxHealth}\n" +
            $"Current Health: {playerHealth.CurrentHealth}"
        );
    }

    private void Subscribe()
    {
        if (playerHealth == null || isSubscribed)
            return;

        playerHealth.OnHealthChanged += UpdateHealthBar;
        isSubscribed = true;
    }

    private void Unsubscribe()
    {
        if (isSubscribed && playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }

        isSubscribed = false;
    }

    private void RefreshHealthBar()
    {
        if (playerHealth == null || healthSlider == null)
            return;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = playerHealth.MaxHealth;

        healthSlider.SetValueWithoutNotify(
            playerHealth.CurrentHealth
        );

        Debug.Log(
            $"HEALTH BAR: {healthSlider.value}/{healthSlider.maxValue}"
        );
    }

    private void UpdateHealthBar(
        Health health,
        float previousHealth,
        float currentHealth)
    {
        if (health != playerHealth || healthSlider == null)
            return;

        healthSlider.maxValue = health.MaxHealth;

        healthSlider.SetValueWithoutNotify(currentHealth);

        Debug.Log(
            $"HEALTH BAR UPDATED: {currentHealth}/{health.MaxHealth}"
        );
    }

    private void OnEnable()
    {
        Subscribe();
        RefreshHealthBar();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
