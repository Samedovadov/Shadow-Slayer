
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Data")]
    public EnemyData enemyData;

    [Header("Audio")]
    public AudioClip hitSound;

    [Header("Effects")]
    [SerializeField] private ParticleSystem hitBurstPrefab;

    private enum DeathEffect { None, Shatter, Spirit }

    [SerializeField] private DeathEffect deathEffect;

    [SerializeField] private Material hitFlashMaterial;

    private static Sprite hitStar;
    private Material originalMaterial;
    private Coroutine hitFlash;

    private int currentHealth;
    public bool IsDefeated => currentHealth <= 0;
    private SpriteRenderer sr;
    private Animator animator;

    private int MaxHealth => enemyData != null
        ? Mathf.Max(1, enemyData.maxHealth)
        : 3;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (enemyData == null)
        {
            SkeletonPatrol skeleton = GetComponent<SkeletonPatrol>();

            if (skeleton != null)
            {
                enemyData = skeleton.enemyData;
            }
        }

        if (enemyData == null)
        {
            Debug.LogError(
                "EnemyHealth: EnemyData is not assigned!",
                this
            );

            enabled = false;
            return;
        }

        currentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        Vector3 hitPosition = sr != null ? sr.bounds.center : transform.position;
        TakeDamage(damage, hitPosition, Vector2.right);
    }

    public void TakeDamage(int damage, Vector2 hitPosition, Vector2 hitDirection)
    {
        if (!enabled || currentHealth <= 0 || damage <= 0)
            return;

        currentHealth -= damage;

        Debug.Log("Skeleton HP: " + currentHealth);

        SoundEffects.PlayVaried(hitSound);

        if (hitBurstPrefab != null)
        {
            PlayHitBurst(hitPosition, hitDirection);
        }

        if (currentHealth <= 0)
        {
            CameraFollow.PlayStrongHit();
            PlayDeathEffect();
            Destroy(gameObject, deathEffect == DeathEffect.None ? 0.2f : 0f);
        }
        else
        {
            if (sr != null && hitFlashMaterial != null)
            {
                if (hitFlash != null)
                    StopCoroutine(hitFlash);
                else
                    originalMaterial = sr.sharedMaterial;

                hitFlash = StartCoroutine(HitEffect());
            }
        }
    }

    private void PlayDeathEffect()
    {
        if (sr == null || deathEffect == DeathEffect.None)
            return;

        if (deathEffect == DeathEffect.Spirit)
        {
            EnemySpirit.Spawn(sr);
            return;
        }

        if (hitBurstPrefab == null)
            return;

        ParticleSystem shards = Instantiate(hitBurstPrefab, sr.bounds.center, Quaternion.identity);
        var settings = shards.main;
        settings.maxParticles = 10;
        settings.gravityModifier = 0.65f;

        var renderer = shards.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerID = sr.sortingLayerID;
        renderer.sortingOrder = sr.sortingOrder + 2;

        for (int i = 0; i < 10; i++)
        {
            float spread = (i - 4.5f) / 4.5f;
            float size = Random.Range(0.09f, 0.2f);
            shards.Emit(new ParticleSystem.EmitParams
            {
                position = new Vector3(spread * sr.bounds.extents.x, Random.Range(-0.12f, 0.12f), 0f),
                velocity = new Vector3(spread * 2.8f, Random.Range(1.3f, 3f), 0f),
                rotation = Random.Range(0f, 180f),
                angularVelocity = Random.Range(-300f, 300f),
                startSize3D = new Vector3(size, size * 0.65f, size),
                startLifetime = Random.Range(0.3f, 0.45f),
                startColor = Color.Lerp(new Color32(155, 148, 137, 255), new Color32(255, 245, 219, 255), Random.value)
            }, 1);
        }
    }

    private void PlayHitBurst(Vector2 hitPosition, Vector2 hitDirection)
    {
        Vector3 position = new Vector3(hitPosition.x, hitPosition.y, transform.position.z);
        Vector2 direction = hitDirection.x < 0 ? Vector2.left : Vector2.right;
        ParticleSystem sparks = Instantiate(hitBurstPrefab, position + (Vector3)direction * 0.18f, Quaternion.identity);
        ParticleSystemRenderer sparkRenderer = sparks.GetComponent<ParticleSystemRenderer>();

        if (sr != null)
        {
            sparkRenderer.sortingLayerID = sr.sortingLayerID;
            sparkRenderer.sortingOrder = sr.sortingOrder + 1;
        }

        for (int i = 0; i < 5; i++)
        {
            float angle = (i - 2) * 14f;
            Vector3 velocity = Quaternion.Euler(0, 0, angle) * direction;
            var spark = new ParticleSystem.EmitParams
            {
                velocity = velocity * Random.Range(2.5f, 4f),
                startSize3D = new Vector3(0.19f, 0.05f, 0.05f),
                rotation = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg,
                startLifetime = Random.Range(0.19f, 0.24f),
                startColor = new Color32(255, 144, 42, 255)
            };
            sparks.Emit(spark, 1);
        }

        var flash = new GameObject("Hit Star");
        flash.transform.position = position;
        SpriteRenderer flashRenderer = flash.AddComponent<SpriteRenderer>();
        flashRenderer.sprite = GetHitStar();
        flashRenderer.sortingLayerID = sparkRenderer.sortingLayerID;
        flashRenderer.sortingOrder = sparkRenderer.sortingOrder + 1;
        Destroy(flash, 0.12f);
    }

    private static Sprite GetHitStar()
    {
        if (hitStar != null)
            return hitStar;

        const int size = 15;
        const int center = size / 2;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point
        };
        var pixels = new Color32[size * size];
        var rim = new Color32(66, 27, 25, 255);
        var orange = new Color32(255, 121, 30, 255);
        var core = new Color32(255, 194, 74, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int horizontal = Mathf.Abs(x - center);
                int vertical = Mathf.Abs(y - center);
                if (horizontal + vertical <= center && Mathf.Min(horizontal, vertical) <= 2 &&
                    horizontal + 2 * vertical <= 11 && 2 * horizontal + vertical <= 11)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int borderX = x + dx;
                            int borderY = y + dy;
                            if (borderX < 0 || borderX >= size || borderY < 0 || borderY >= size)
                                continue;

                            int index = borderY * size + borderX;
                            if (pixels[index].a == 0)
                                pixels[index] = rim;
                        }
                    }

                    pixels[y * size + x] = horizontal + vertical <= 2 ? core : orange;
                }
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        hitStar = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 26f);
        return hitStar;
    }

    private IEnumerator HitEffect()
    {
        sr.sharedMaterial = hitFlashMaterial;
        yield return new WaitForSeconds(0.08f);
        sr.sharedMaterial = originalMaterial;
        hitFlash = null;
    }

    private void OnDisable()
    {
        if (hitFlash == null)
            return;

        StopCoroutine(hitFlash);
        if (sr != null)
            sr.sharedMaterial = originalMaterial;
        hitFlash = null;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentHealth > 0 && collision.gameObject.CompareTag("Player"))
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            PlayerHealth player =
                collision.gameObject.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(1);
            }
        }
    }
}
