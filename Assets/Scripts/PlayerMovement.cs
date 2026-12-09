
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    [Header("Data")]
    public PlayerData playerData;
    public LevelData levelData;

    [Header("Movement")]
    public float speed = 7f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    [SerializeField] private ParticleSystem landingDustPrefab;

    [Header("Combat")]
    public Transform attackPoint;
    public float attackRadius = 0.7f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.8f;
    public int attackDamage = 1;
    [SerializeField] private ParticleSystem projectileCutBurstPrefab;

    [Header("Collectibles")]
    public TMP_Text crystalText;

    [Header("Audio")]
    public AudioClip swordSound;

    private int crystals = 0;
    private int crystalGoal;
    public int Crystals => crystals;
    public event System.Action<int> CrystalsChanged;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[1];
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    private Vector2 move;
    private bool controlsLocked;
    private bool grounded;
    private bool wasFalling;
    private float lastGroundedAt = float.NegativeInfinity;
    private float jumpBufferedUntil = float.NegativeInfinity;
    private float nextAttackTime;
    private float projectileCutUntil = float.NegativeInfinity;
    private readonly List<Collider2D> projectileHits = new(8);
    private ContactFilter2D projectileFilter;

    private const float ProjectileCutWindow = 0.16f;
    private const float ProjectileCutReach = 0.18f;
    private const float CoyoteTime = 0.10f;
    private const float JumpBufferTime = 0.12f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        projectileFilter = new ContactFilter2D { useTriggers = true };
        projectileFilter.SetLayerMask(LayerMask.GetMask("Default"));

        if (playerData != null)
        {
            speed = playerData.speed;
            jumpForce = playerData.jumpForce;
            groundCheckRadius = playerData.groundCheckRadius;
            attackRadius = playerData.attackRadius;
            attackCooldown = playerData.attackCooldown;
            attackDamage = playerData.attackDamage;
        }
        else
        {
            Debug.LogError("PlayerData is not assigned!");
        }

        if (levelData != null)
        {
            transform.position = levelData.playerSpawnPosition;
        }
        else
        {
            Debug.LogWarning("LevelData is not assigned to Player!");
        }

        SaveData data = SaveSystem.Load();
        SetCrystals(data.savedCrystals);
    }

    void Update()
    {
        animator.SetFloat("Speed", controlsLocked ? 0f : Mathf.Abs(move.x));
        animator.SetBool("Grounded", grounded);
        animator.SetFloat("YSpeed", rb.linearVelocity.y);

        if (!controlsLocked && Mathf.Abs(move.x) > 0.1f)
        {
            bool facingRight = move.x > 0f;
            spriteRenderer.flipX = !facingRight;

            if (attackPoint != null)
            {
                Vector3 pos = attackPoint.localPosition;

                pos.x = Mathf.Abs(pos.x) *
                    (facingRight ? 1f : -1f);

                attackPoint.localPosition = pos;
            }
        }
    }

    private bool HasGroundSupport()
    {
        Bounds body = bodyCollider.bounds;
        float probeDepth = Mathf.Min(groundCheckRadius, 0.06f);
        Vector2 origin = new Vector2(body.center.x, body.min.y + probeDepth);
        Vector2 size = new Vector2(body.size.x, probeDepth);

        var filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(groundLayer);
        filter.SetNormalAngle(45f, 135f);

        return Physics2D.BoxCast(origin, size, 0f, Vector2.down, filter, groundHits, probeDepth) > 0;
    }

    private void PlayLandingDust()
    {
        if (landingDustPrefab == null)
            return;

        ParticleSystem dust = Instantiate(landingDustPrefab, groundCheck.position, Quaternion.identity);
        var renderer = dust.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerID = spriteRenderer.sortingLayerID;
        renderer.sortingOrder = spriteRenderer.sortingOrder + 1;

        for (int i = -3; i <= 3; i++)
        {
            float size = Random.Range(0.1f, 0.18f);
            dust.Emit(new ParticleSystem.EmitParams
            {
                position = new Vector3(i * 0.045f, 0.04f, 0f),
                velocity = new Vector3(i * 0.56f, Random.Range(0.3f, 0.85f), 0f),
                startSize3D = new Vector3(size, size * 0.75f, size),
                startLifetime = Random.Range(0.18f, 0.28f),
                startColor = new Color32(196, 179, 155, 225)
            }, 1);
        }
    }

    void FixedUpdate()
    {
        if (attackPoint != null && Time.time <= projectileCutUntil)
            CutProjectiles();

        float now = Time.time;
        Vector2 velocity = rb.linearVelocity;
        grounded = velocity.y <= 0f && HasGroundSupport();
        if (grounded)
        {
            lastGroundedAt = now;
            if (wasFalling)
            {
                PlayLandingDust();
                wasFalling = false;
            }
        }
        else if (velocity.y < -0.5f)
        {
            wasFalling = true;
        }

        if (now <= jumpBufferedUntil && now - lastGroundedAt <= CoyoteTime)
        {
            jumpBufferedUntil = float.NegativeInfinity;
            lastGroundedAt = float.NegativeInfinity;
            grounded = false;
            velocity.y = jumpForce;
            SoundEffects.Play(SoundEffects.Cue.Jump);
        }

        velocity.x = controlsLocked ? 0f : move.x * speed;
        rb.linearVelocity = velocity;
    }

    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;
        if (locked)
        {
            jumpBufferedUntil = float.NegativeInfinity;
            projectileCutUntil = float.NegativeInfinity;
        }
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (!controlsLocked && value.isPressed && Time.timeScale > 0f)
            jumpBufferedUntil = Time.time + JumpBufferTime;
    }

    public void OnFire(InputValue value)
    {
        if (controlsLocked || !value.isPressed)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        animator.SetTrigger("Attack");

        if (audioSource != null && swordSound != null)
        {
            SoundEffects.PlayVaried(swordSound, audioSource.volume);
        }
    }

    public void DealDamage()
    {
        if (controlsLocked || attackPoint == null)
            return;

        projectileCutUntil = Time.time + ProjectileCutWindow;
        CutProjectiles();

        Collider2D[] enemies =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRadius,
                enemyLayer
            );

        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth skeleton =
                enemy.GetComponentInParent<EnemyHealth>();

            if (skeleton != null)
            {
                skeleton.TakeDamage(
                    attackDamage,
                    enemy.ClosestPoint(attackPoint.position),
                    attackPoint.position - transform.position
                );
            }

            BossHealth boss =
                enemy.GetComponentInParent<BossHealth>();

            if (boss != null)
            {
                boss.TakeDamage(attackDamage);
            }
        }
    }

    private void CutProjectiles()
    {
        Physics2D.OverlapCircle(
            attackPoint.position, attackRadius + ProjectileCutReach,
            projectileFilter, projectileHits
        );

        foreach (Collider2D hit in projectileHits)
        {
            if (hit == null)
                continue;

            Vector3 position = hit.bounds.center;
            bool cut = hit.GetComponentInParent<BossProjectails>() is BossProjectails bossFireball
                ? bossFireball.TryCut()
                : hit.GetComponentInParent<WizardProjectile>() is WizardProjectile wizardFireball &&
                  wizardFireball.TryCut();

            if (cut)
            {
                PickupBurst.Play(projectileCutBurstPrefab, position, spriteRenderer, new Color32(255, 174, 76, 255));
                SoundEffects.Play(SoundEffects.Cue.ProjectileCut);
            }
        }
    }

    public void CollectCrystal()
    {
        SetCrystals(crystals + 1);
        SavePlayerData();
    }

    public void SetCrystals(int amount)
    {
        crystals = Mathf.Max(0, amount);
        UpdateCrystalUI();
        CrystalsChanged?.Invoke(crystals);
    }

    public void SetCrystalGoal(int target)
    {
        crystalGoal = Mathf.Max(0, target);
        UpdateCrystalUI();
    }

    void SavePlayerData()
    {
        SaveData data = SaveSystem.Load();
        data.savedCrystals = crystals;
        SaveSystem.Save(data);
    }

    void UpdateCrystalUI()
    {
        if (crystalText == null)
            return;

        if (crystalGoal == 0)
            crystalText.text = crystals.ToString();
        else if (crystals >= crystalGoal)
            crystalText.text = $"<color=#9CFFD0>{crystalGoal}/{crystalGoal}  <size=66%>{GameLanguage.Translate("EXIT OPEN")}</size></color>";
        else
            crystalText.text = $"{crystals}/{crystalGoal}";
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRadius
        );
    }
}
