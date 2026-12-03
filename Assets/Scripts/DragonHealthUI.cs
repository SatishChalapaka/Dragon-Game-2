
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
            Debug.LogError(
                "DragonHealthUI: Health reference is missing!"
            );
            return;
        }

        if (healthSlider == null)
        {
            Debug.LogError(
                "DragonHealthUI: Health Slider is not assigned!"
            );
            return;
        }

        Unsubscribe();

        playerHealth = health;

        playerHealth.OnHealthChanged += UpdateHealthBar;
        isSubscribed = true;

        RefreshHealthBar();

        Debug.Log(
            $"DragonHealthUI INITIALIZED\n" +
            $"Max Health: {playerHealth.MaxHealth}\n" +
            $"Current Health: {playerHealth.CurrentHealth}"
        );
    }

    private void RefreshHealthBar()
    {
        if (playerHealth == null || healthSlider == null)
            return;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = Mathf.Max(
            1f,
            playerHealth.MaxHealth
        );

        healthSlider.SetValueWithoutNotify(
            Mathf.Clamp(
                playerHealth.CurrentHealth,
                0f,
                healthSlider.maxValue
            )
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
        if (healthSlider == null || playerHealth == null)
            return;

        if (health != playerHealth)
            return;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = Mathf.Max(
            1f,
            health.MaxHealth
        );

        healthSlider.SetValueWithoutNotify(
            Mathf.Clamp(
                currentHealth,
                0f,
                healthSlider.maxValue
            )
        );

        Debug.Log(
            $"HEALTH BAR UPDATED: {currentHealth}/{health.MaxHealth}"
        );
    }

    private void OnEnable()
    {
        if (playerHealth != null && !isSubscribed)
        {
            playerHealth.OnHealthChanged += UpdateHealthBar;
            isSubscribed = true;

            RefreshHealthBar();
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (isSubscribed && playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }

        isSubscribed = false;
    }
}
