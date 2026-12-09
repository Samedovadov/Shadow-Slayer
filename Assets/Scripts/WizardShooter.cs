
using UnityEngine;
using Unity.Profiling;
using UnityEngine.Pool;

public class WizardShooter : MonoBehaviour
{
    public enum WizardState
    {
        Idle,
        Aim,
        WindUp,
        Attack,
        Cooldown
    }

    [Header("References")]
    public EnemyData enemyData;
    public Transform player;
    public Transform firePoint;
    public GameObject projectilePrefab;

    [Header("Sprite")]
    public bool spriteFacesRight = false;

    [Header("Current State")]
    public WizardState currentState = WizardState.Idle;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;
    private Color normalColor;

    private float stateTimer;
    private bool hasShot;
    private float firePointOffsetX;
    private ObjectPool<WizardProjectile> projectilePool;
    private static readonly ProfilerMarker SpawnProjectileMarker = new("WizardShooter.SpawnProjectile");

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        if (enemyData == null)
        {
            Debug.LogError("WizardShooter: EnemyData is not assigned!", this);
            enabled = false;
            return;
        }

        if (spriteRenderer != null)
            normalColor = spriteRenderer.color;

        if (player == null)
        {
            GameObject foundPlayer =
                GameObject.FindGameObjectWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }

        if (firePoint != null)
            firePointOffsetX =
                Mathf.Abs(firePoint.localPosition.x);

        if (player == null)
            Debug.LogWarning("Wizard: Player not assigned!");

        if (firePoint == null)
            Debug.LogWarning("Wizard: FirePoint not assigned!");

        if (projectilePrefab != null && projectilePrefab.TryGetComponent(out WizardProjectile template))
        {
            projectilePool = new ObjectPool<WizardProjectile>(
                () =>
                {
                    WizardProjectile projectile = Instantiate(template);
                    projectile.gameObject.SetActive(false);
                    return projectile;
                },
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile =>
                {
                    if (projectile != null)
                        Destroy(projectile.gameObject);
                }
            );
            projectilePool.Release(projectilePool.Get());
        }
        else if (projectilePrefab != null)
        {
            Debug.LogError("Wizard projectile prefab is missing WizardProjectile.", this);
        }
    }

    void OnDestroy()
    {
        projectilePool?.Dispose();
    }

    internal void ReleaseProjectile(WizardProjectile projectile)
    {
        projectilePool.Release(projectile);
    }

    void Update()
    {
        if (player == null)
            return;

        FacePlayer();

        stateTimer += Time.deltaTime;

        switch (currentState)
        {
            case WizardState.Idle:
                if (CanDetectPlayer())
                    ChangeState(WizardState.Aim);
                break;

            case WizardState.Aim:
                if (!CanDetectPlayer())
                {
                    ChangeState(WizardState.Idle);
                }
                else if (stateTimer >= enemyData.aimTime)
                {
                    ChangeState(WizardState.WindUp);
                }
                break;

            case WizardState.WindUp:
                if (!CanDetectPlayer())
                {
                    ChangeState(WizardState.Idle);
                }
                else if (stateTimer >= enemyData.windUpTime)
                {
                    ChangeState(WizardState.Attack);
                }
                break;

            case WizardState.Attack:
                if (!hasShot && stateTimer >= enemyData.shotDelay)
                {
                    Shoot();
                    hasShot = true;
                }

                if (stateTimer >= enemyData.attackDuration)
                    ChangeState(WizardState.Cooldown);
                break;

            case WizardState.Cooldown:
                if (stateTimer >= enemyData.cooldownTime)
                    ChangeState(WizardState.Idle);
                break;
        }
    }

    bool CanDetectPlayer()
    {
        float distance =
            Vector2.Distance(transform.position, player.position);

        float heightDifference =
            Mathf.Abs(transform.position.y - player.position.y);

        if (distance > enemyData.detectionRange)
            return false;

        if (heightDifference > enemyData.maxHeightDifference)
            return false;

        if (mainCamera != null)
        {
            Vector3 screenPosition =
                mainCamera.WorldToViewportPoint(transform.position);

            if (screenPosition.z <= 0 ||
                screenPosition.x < 0 || screenPosition.x > 1 ||
                screenPosition.y < 0 || screenPosition.y > 1)
            {
                return false;
            }
        }

        return true;
    }

    void FacePlayer()
    {
        bool facingRight =
            player.position.x > transform.position.x;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX =
                spriteFacesRight ? !facingRight : facingRight;
        }

        if (firePoint != null)
        {
            Vector3 position = firePoint.localPosition;

            position.x = facingRight
                ? firePointOffsetX
                : -firePointOffsetX;

            firePoint.localPosition = position;
        }
    }

    void ChangeState(WizardState newState)
    {
        currentState = newState;
        stateTimer = 0f;

        if (spriteRenderer != null)
            spriteRenderer.color = normalColor;

        switch (newState)
        {
            case WizardState.WindUp:
                SoundEffects.Play(SoundEffects.Cue.WindUp);
                if (spriteRenderer != null)
                    spriteRenderer.color = Color.yellow;
                break;

            case WizardState.Attack:
                hasShot = false;

                if (animator != null)
                    animator.SetTrigger("Attack");
                break;
        }
    }

    void Shoot()
    {
        if (projectilePool == null || firePoint == null)
            return;

        Vector2 direction =
            ((Vector2)player.position + Vector2.up * 0.2f
            - (Vector2)firePoint.position).normalized;

        using (SpawnProjectileMarker.Auto())
        {
            projectilePool.Get().Launch(
                this,
                firePoint.position,
                direction,
                enemyData.projectileSpeed,
                enemyData.projectileDamage,
                enemyData.projectileLifetime
            );
        }

        Debug.Log("Wizard fired a projectile!");
    }
}
