
using UnityEngine;

public class WizardProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public int damage = 1;
    public float lifetime = 5f;

    [Header("Collision")]
    public LayerMask groundLayer;

    private Rigidbody2D projectileBody;
    private WizardShooter shooter;
    private float expiresAt;
    private bool inFlight;

    void Awake()
    {
        projectileBody = GetComponent<Rigidbody2D>();
    }

    internal void Launch(
        WizardShooter owner, Vector3 position, Vector2 direction,
        float speed, int newDamage, float newLifetime)
    {
        shooter = owner;
        damage = newDamage;
        lifetime = newLifetime;
        expiresAt = Time.time + lifetime;
        transform.SetPositionAndRotation(position, Quaternion.identity);

        if (direction != Vector2.zero)
            transform.up = direction;

        inFlight = true;
        gameObject.SetActive(true);
        if (projectileBody != null)
        {
            projectileBody.angularVelocity = 0f;
            projectileBody.linearVelocity = direction * speed;
        }
    }

    void Start()
    {
        if (!inFlight)
        {
            expiresAt = Time.time + lifetime;
            inFlight = true;
        }
    }

    void Update()
    {
        if (inFlight && Time.time >= expiresAt)
            Despawn();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!inFlight)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            Debug.Log("Wizard projectile hit player!");

            Despawn();
            return;
        }

        if ((groundLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Despawn();
        }
    }

    internal bool TryCut()
    {
        if (!inFlight)
            return false;

        Despawn();
        return true;
    }

    private void Despawn()
    {
        inFlight = false;
        if (shooter != null)
            shooter.ReleaseProjectile(this);
        else
            Destroy(gameObject);
    }
}
