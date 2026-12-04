
using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerHitFeedback : MonoBehaviour
{
    private Health playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDamaged += HandlePlayerDamaged;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDamaged -= HandlePlayerDamaged;
        }
    }

    private void HandlePlayerDamaged(
        Health health,
        float damage)
    {
        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.PlayEnemyHit();
        SoundManager.Instance.Vibrate();
    }
}
