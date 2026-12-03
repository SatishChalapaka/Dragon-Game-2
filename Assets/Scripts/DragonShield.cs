
using System.Collections;
using UnityEngine;

public class DragonShield : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField, Min(0.1f)]
    private float defaultShieldDuration = 5f;

    [Header("Shield Protection Prefab")]
    [SerializeField]
    private GameObject shieldProtectionPrefab;

    private GameObject activeShieldObject;
    private Coroutine shieldCoroutine;

    public bool IsActive { get; private set; }

    public void ActivateShield(float duration)
    {
        duration = Mathf.Max(0.1f, duration);

        // Refresh an existing shield.
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null;
        }

        RemoveShieldVisual();

        IsActive = true;

        SpawnShieldVisual();

        shieldCoroutine = StartCoroutine(
            ShieldTimer(duration)
        );

        Debug.Log(
            $"{gameObject.name}: SHIELD ACTIVATED for {duration} seconds!",
            this
        );
    }

    public void ActivateDefaultShield()
    {
        ActivateShield(defaultShieldDuration);
    }

    private void SpawnShieldVisual()
    {
        if (shieldProtectionPrefab == null)
        {
            Debug.LogWarning(
                "DragonShield: Shield Protection Prefab is not assigned!",
                this
            );
            return;
        }

        activeShieldObject = Instantiate(
            shieldProtectionPrefab,
            transform
        );

        activeShieldObject.transform.localPosition = Vector3.zero;
        activeShieldObject.transform.localRotation = Quaternion.identity;

        ShieldProtectionHitbox hitbox =
            activeShieldObject.GetComponent<ShieldProtectionHitbox>();

        if (hitbox == null)
        {
            hitbox =
                activeShieldObject.AddComponent<ShieldProtectionHitbox>();
        }

        hitbox.Initialize(transform);

        ParticleSystem[] particles =
            activeShieldObject.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem particle in particles)
        {
            particle.Play(true);
        }
    }

    private IEnumerator ShieldTimer(float duration)
    {
        yield return new WaitForSeconds(duration);

        DeactivateShield();
    }

    private void DeactivateShield()
    {
        IsActive = false;

        shieldCoroutine = null;

        RemoveShieldVisual();

        Debug.Log(
            $"{gameObject.name}: SHIELD EXPIRED!",
            this
        );
    }

    private void RemoveShieldVisual()
    {
        if (activeShieldObject != null)
        {
            Destroy(activeShieldObject);
            activeShieldObject = null;
        }
    }

    private void OnDisable()
    {
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null;
        }

        IsActive = false;

        RemoveShieldVisual();
    }
}
