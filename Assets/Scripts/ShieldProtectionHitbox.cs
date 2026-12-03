
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class ShieldProtectionHitbox : MonoBehaviour
{
    [Header("Shield Collision Settings")]
    [SerializeField, Min(0.1f)]
    private float protectionRadius = 0.5f;

    private Transform dragon;
    private SphereCollider shieldCollider;

    private void Awake()
    {
        SetupCollider();
    }

    private void SetupCollider()
    {
        shieldCollider = GetComponent<SphereCollider>();

        shieldCollider.isTrigger = true;
        shieldCollider.radius = protectionRadius;
    }

    public void Initialize(Transform dragonTransform)
    {
        dragon = dragonTransform;

        SetupCollider();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (dragon == null)
            return;

        // Ignore the dragon itself.
        if (other.transform.root == dragon.root)
            return;

        // Never destroy or damage the boss itself.
        if (IsBoss(other))
            return;

        // Handle enemy projectiles.
        EnemyProjectile enemyProjectile =
            other.GetComponentInParent<EnemyProjectile>();

        if (enemyProjectile != null)
        {
            enemyProjectile.AbsorbByShield();

            Debug.Log("Shield absorbed an enemy projectile!");

            return;
        }

        // Handle boss projectiles.
        BossProjectile bossProjectile =
            other.GetComponentInParent<BossProjectile>();

        if (bossProjectile != null)
        {
            ReturnProjectileToPool(other);

            Debug.Log("Shield absorbed a boss projectile!");

            return;
        }

        // Handle normal enemies.
        Health enemyHealth =
            other.GetComponentInParent<Health>();

        if (enemyHealth == null)
            return;

        // Never damage the dragon.
        if (enemyHealth.transform.root == dragon.root)
            return;

        // Kill the normal enemy through its Health system.
        // This preserves its death effects and reward handling.
        if (!enemyHealth.IsDead)
        {
            enemyHealth.TakeDamage(enemyHealth.CurrentHealth);

            Debug.Log(
                $"Shield destroyed enemy: {enemyHealth.gameObject.name}"
            );
        }
    }

    private bool IsBoss(Collider other)
    {
        if (other.GetComponentInParent<BossDeathHandler>() != null)
            return true;

        if (other.GetComponentInParent<BossAttackController>() != null)
            return true;

        if (other.GetComponentInParent<BossContactDamage>() != null)
            return true;

        if (other.GetComponentInParent<BossMovement>() != null)
            return true;

        if (other.GetComponentInParent<BossWorldHealthBar>() != null)
            return true;

        return false;
    }

    private void ReturnProjectileToPool(Collider other)
    {
        PooledObject pooledObject =
            other.GetComponentInParent<PooledObject>();

        if (pooledObject != null)
        {
            pooledObject.ReturnToPool();
        }
        else
        {
            Debug.LogWarning(
                "Shield: Projectile has no PooledObject component!",
                other.gameObject
            );
        }
    }
}
