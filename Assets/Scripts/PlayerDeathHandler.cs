
using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Hit Effect")]
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private Vector3 hitEffectOffset = Vector3.zero;

    [Header("Death Effect")]
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private ObjectPoolManager poolManager;

    [Header("Death Effect Timing")]
    [SerializeField, Min(0f)]
    private float defeatPanelDelay = 2f;

    [Header("Disable On Death")]
    [SerializeField] private MonoBehaviour[] disableOnDeath;
    [SerializeField] private Collider[] collidersToDisable;
    [SerializeField] private Renderer[] renderersToHide;

    private Health health;
    private bool hasHandledDeath;
    private Coroutine deathRoutine;

    public event Action PlayerDied;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (poolManager == null)
            poolManager = ObjectPoolManager.Instance;
    }

    private void OnEnable()
    {
        hasHandledDeath = false;

        if (health == null)
            health = GetComponent<Health>();

        if (health != null)
        {
            health.OnDamaged += HandlePlayerDamaged;
            health.OnDied += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDamaged -= HandlePlayerDamaged;
            health.OnDied -= HandlePlayerDeath;
        }

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
            deathRoutine = null;
        }
    }

    private void HandlePlayerDamaged(Health damagedHealth, float damage)
    {
        if (hasHandledDeath)
            return;

        PlayHitEffect();
    }

    private void PlayHitEffect()
    {
        if (hitEffectPrefab == null)
            return;

        if (poolManager == null)
            poolManager = ObjectPoolManager.Instance;

        if (poolManager == null)
        {
            Debug.LogError("ObjectPoolManager not found!");
            return;
        }

        Vector3 effectPosition = transform.position + hitEffectOffset;

        GameObject effect = poolManager.Get(
            hitEffectPrefab,
            effectPosition,
            Quaternion.identity
        );

        if (effect != null)
            Debug.Log("Player hit effect spawned!");
    }

    private void HandlePlayerDeath(Health deadHealth)
    {
        if (hasHandledDeath)
            return;

        hasHandledDeath = true;

        PlayDeathEffect();
        DisablePlayerControls();
        DisablePlayerColliders();
        HidePlayerVisuals();

        deathRoutine = StartCoroutine(ShowDefeatAfterDelay());

        Debug.Log("Player has died!");
    }

    private void PlayDeathEffect()
    {
        if (deathEffectPrefab == null)
        {
            Debug.LogWarning("Death effect prefab is missing!");
            return;
        }

        if (poolManager == null)
            poolManager = ObjectPoolManager.Instance;

        if (poolManager == null)
        {
            Debug.LogError("ObjectPoolManager not found!");
            return;
        }

        GameObject effect = poolManager.Get(
            deathEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        if (effect != null)
            Debug.Log("Death effect spawned successfully!");
    }

    private void DisablePlayerControls()
    {
        foreach (MonoBehaviour component in disableOnDeath)
        {
            if (component == null || component == this)
                continue;

            component.enabled = false;
        }
    }

    private void DisablePlayerColliders()
    {
        foreach (Collider playerCollider in collidersToDisable)
        {
            if (playerCollider != null)
                playerCollider.enabled = false;
        }
    }

    private void HidePlayerVisuals()
    {
        foreach (Renderer playerRenderer in renderersToHide)
        {
            if (playerRenderer != null)
                playerRenderer.enabled = false;
        }
    }

    private IEnumerator ShowDefeatAfterDelay()
    {
        yield return new WaitForSeconds(defeatPanelDelay);

        deathRoutine = null;

        PlayerDied?.Invoke();
    }

    public void ResetDeathState()
    {
        hasHandledDeath = false;

        if (deathRoutine != null)
        {
            StopCoroutine(deathRoutine);
            deathRoutine = null;
        }

        foreach (MonoBehaviour component in disableOnDeath)
        {
            if (component != null && component != this)
                component.enabled = true;
        }

        foreach (Collider playerCollider in collidersToDisable)
        {
            if (playerCollider != null)
                playerCollider.enabled = true;
        }

        foreach (Renderer playerRenderer in renderersToHide)
        {
            if (playerRenderer != null)
                playerRenderer.enabled = true;
        }
    }
}
