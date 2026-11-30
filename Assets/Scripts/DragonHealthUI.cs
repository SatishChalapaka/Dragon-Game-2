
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

        playerHealth.OnHealthChanged += UpdateHealthBar;
        isSubscribed = true;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = playerHealth.MaxHealth;

        healthSlider.SetValueWithoutNotify(
            playerHealth.CurrentHealth
        );

        Debug.Log("DragonHealthUI connected to gameplay dragon.");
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
        playerHealth = null;
    }

    private void UpdateHealthBar(
        Health health,
        float previousHealth,
        float currentHealth)
    {
        if (healthSlider == null)
            return;

        healthSlider.SetValueWithoutNotify(currentHealth);
    }
}
