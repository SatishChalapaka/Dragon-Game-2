
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthImpactPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image impactImage;
    [SerializeField] private Health playerHealth;

    [Header("Impact Flash")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private Color healingColor = Color.green;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.25f;
    [SerializeField, Range(0f, 1f)] private float flashAlpha = 0.65f;

    [Header("Low Health Warning")]
    [SerializeField, Min(0f)] private float healthThreshold = 30f;
    [SerializeField, Min(0.01f)] private float warningBlinkSpeed = 0.5f;
    [SerializeField, Range(0f, 1f)] private float warningMinAlpha = 0f;
    [SerializeField, Range(0f, 1f)] private float warningMaxAlpha = 0.55f;

    private Coroutine effectRoutine;

    private bool isLowHealth;
    private bool isSubscribed;

    private void Awake()
    {
        if (impactImage == null)
            impactImage = GetComponent<Image>();

        if (impactImage != null)
        {
            impactImage.raycastTarget = false;
            SetImageAlpha(0f);
        }
    }

    private void OnEnable()
    {
        SubscribeToHealth();
    }

    private void Start()
    {
        UpdateLowHealthState();
    }

    private void OnDisable()
    {
        UnsubscribeFromHealth();

        if (effectRoutine != null)
        {
            StopCoroutine(effectRoutine);
            effectRoutine = null;
        }

        SetImageAlpha(0f);
    }

    public void SetPlayerHealth(Health newHealth)
    {
        UnsubscribeFromHealth();

        playerHealth = newHealth;

        SubscribeToHealth();
        UpdateLowHealthState();
    }

    private void SubscribeToHealth()
    {
        if (isSubscribed || playerHealth == null)
            return;

        playerHealth.OnDamaged += HandleDamage;
        playerHealth.OnHealed += HandleHealing;

        isSubscribed = true;
    }

    private void UnsubscribeFromHealth()
    {
        if (!isSubscribed || playerHealth == null)
            return;

        playerHealth.OnDamaged -= HandleDamage;
        playerHealth.OnHealed -= HandleHealing;

        isSubscribed = false;
    }

    private void HandleDamage(Health health, float damage)
    {
        UpdateLowHealthState();

        PlayImpact(damageColor);
    }

    private void HandleHealing(Health health, float amount)
    {
        UpdateLowHealthState();

        PlayImpact(healingColor);
    }

    private void UpdateLowHealthState()
    {
        if (playerHealth == null)
            return;

        isLowHealth =
            !playerHealth.IsDead &&
            playerHealth.CurrentHealth <= healthThreshold;
    }

    private void PlayImpact(Color impactColor)
    {
        if (impactImage == null)
            return;

        if (effectRoutine != null)
            StopCoroutine(effectRoutine);

        effectRoutine = StartCoroutine(ImpactRoutine(impactColor));
    }

    private IEnumerator ImpactRoutine(Color impactColor)
    {
        impactImage.color = impactColor;

        // Immediate impact flash.
        SetImageAlpha(flashAlpha);

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(
                flashAlpha,
                0f,
                elapsed / flashDuration
            );

            SetImageAlpha(alpha);

            yield return null;
        }

        SetImageAlpha(0f);

        // Continue blinking red while health is below threshold.
        while (isLowHealth && playerHealth != null && !playerHealth.IsDead)
        {
            impactImage.color = damageColor;

            float elapsedTime = 0f;

            while (elapsedTime < warningBlinkSpeed)
            {
                elapsedTime += Time.unscaledDeltaTime;

                float pulse = Mathf.PingPong(
                    elapsedTime / warningBlinkSpeed * 2f,
                    1f
                );

                float alpha = Mathf.Lerp(
                    warningMinAlpha,
                    warningMaxAlpha,
                    pulse
                );

                SetImageAlpha(alpha);

                yield return null;
            }

            UpdateLowHealthState();
        }

        SetImageAlpha(0f);
        effectRoutine = null;
    }

    private void SetImageAlpha(float alpha)
    {
        if (impactImage == null)
            return;

        Color color = impactImage.color;
        color.a = alpha;
        impactImage.color = color;
    }
}
