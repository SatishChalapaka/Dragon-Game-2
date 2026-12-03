
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PooledObject))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float damage = 10f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask dragonLayers;

    private Rigidbody rb;
    private PooledObject pooledObject;

    private Vector3 direction;
    private float remainingLifetime;
    private float activeDamage;

    private bool isReturning;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pooledObject = GetComponent<PooledObject>();

        rb.useGravity = false;
        rb.isKinematic = true;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        activeDamage = damage;
    }

    private void OnEnable()
    {
        isReturning = false;
        direction = Vector3.zero;
        remainingLifetime = lifetime;
        activeDamage = damage;
    }

    public void Launch(
        Vector3 shootDirection,
        float damageMultiplier = 1f)
    {
        isReturning = false;

        direction = shootDirection.normalized;
        remainingLifetime = lifetime;

        activeDamage = damage * Mathf.Max(0.1f, damageMultiplier);

        rb.position = transform.position;

        if (direction.sqrMagnitude > 0f)
        {
            rb.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void FixedUpdate()
    {
        if (isReturning || direction.sqrMagnitude == 0f)
            return;

        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );

        remainingLifetime -= Time.fixedDeltaTime;

        if (remainingLifetime <= 0f)
            ReturnToPool();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isReturning)
            return;

        // If the shield is touched, absorb the projectile.
        if (other.GetComponentInParent<ShieldProtectionHitbox>() != null)
        {
            AbsorbByShield();
            return;
        }

        int otherLayer = 1 << other.gameObject.layer;

        if ((dragonLayers.value & otherLayer) == 0)
            return;

        Health health =
            other.GetComponentInParent<Health>();

        if (health == null)
            return;

        health.TakeDamage(activeDamage);

        ReturnToPool();
    }

    public void AbsorbByShield()
    {
        if (isReturning)
            return;

        Debug.Log(
            $"{gameObject.name}: Absorbed by dragon shield!"
        );

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (isReturning)
            return;

        isReturning = true;
        direction = Vector3.zero;
        remainingLifetime = 0f;

        if (pooledObject != null)
        {
            pooledObject.ReturnToPool();
        }
    }

    private void OnDisable()
    {
        direction = Vector3.zero;
        remainingLifetime = 0f;
        activeDamage = damage;
        isReturning = false;
    }
}
