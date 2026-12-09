
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossShooter : MonoBehaviour
{
    [Header("Attack")]
    public Transform player;
    public Transform firePoint;
    public GameObject fireballPrefab;
    public float attackCooldown = 2.5f;
    [SerializeField] private TMP_Text bossName;

    private Animator animator;
    private SpriteRenderer sr;
    private BossHealth bossHealth;
    private float nextAttackTime;
    private float phaseWindUpEnds;
    private float recoveryEnds;
    private bool secondPhase;
    private Color normalColor;
    private PlayerMovement introPlayer;
    private CameraFollow introCamera;
    private Slider introBar;
    private Vector3 introCameraStart;
    private float introCameraSize;
    private bool introActive;
    private bool barWasWholeNumbers;
    private float nameAlpha;
    private Coroutine introRoutine;

    private const float PhaseWindUp = 0.9f;
    private const float VolleySpacing = 0.48f;
    private const float VolleyRecovery = 1.05f;
    private static readonly int IdleState = Animator.StringToHash("Base Layer.Boss_Idle");
    private static readonly int RiseState = Animator.StringToHash("Base Layer.Boss_Rise");

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        normalColor = sr.color;
        bossHealth = GetComponentInParent<BossHealth>();

        nextAttackTime = Time.time + 1.5f;

        Camera mainCamera = Camera.main;
        if (bossName != null && bossHealth != null && player != null &&
            player.TryGetComponent(out introPlayer) && mainCamera != null &&
            mainCamera.TryGetComponent(out introCamera) && introCamera.enabled)
        {
            introRoutine = StartCoroutine(PlayIntro());
        }
    }

    private IEnumerator PlayIntro()
    {
        introActive = true;
        introPlayer.SetControlsLocked(true);
        introCamera.enabled = false;
        Transform cameraTransform = introCamera.transform;
        Camera camera = introCamera.GetComponent<Camera>();
        introCameraSize = camera.orthographicSize;
        introCameraStart = cameraTransform.position;
        introCameraStart.x = player.position.x;
        introBar = bossHealth.bossHPBar;
        if (introBar != null)
        {
            barWasWholeNumbers = introBar.wholeNumbers;
            introBar.wholeNumbers = false;
            introBar.SetValueWithoutNotify(0f);
        }

        nameAlpha = bossName.alpha;
        bossName.alpha = 0f;
        FacePlayer();
        animator.Play(RiseState, 0, 0f);

        Vector3 focus = new Vector3(transform.position.x, sr.bounds.center.y, introCameraStart.z);
        const float panTime = 0.85f;
        const float nameRevealAt = 1.55f;
        const float revealTime = 1.2f;
        const float returnAt = 3.15f;
        const float duration = returnAt + panTime;
        bool riseFinished = false;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            if (!riseFinished && elapsed >= 1.88f)
            {
                riseFinished = true;
                animator.Play(IdleState, 0, 0f);
            }

            float reveal = Mathf.Clamp01((elapsed - nameRevealAt) / revealTime);
            bossName.alpha = nameAlpha * Mathf.Clamp01(reveal * 3f);
            if (introBar != null)
                introBar.SetValueWithoutNotify(introBar.maxValue * reveal);

            float pan = Mathf.Min(elapsed / panTime, (duration - elapsed) / panTime);
            float focusAmount = Mathf.SmoothStep(0f, 1f, pan);
            cameraTransform.position = Vector3.Lerp(introCameraStart, focus, focusAmount);
            camera.orthographicSize = Mathf.Lerp(introCameraSize, introCameraSize * 0.65f, focusAmount);
            yield return null;
        }

        introRoutine = null;
        FinishIntro();
    }

    private void FinishIntro()
    {
        if (!introActive)
            return;

        introActive = false;
        if (introCamera != null)
        {
            introCamera.transform.position = introCameraStart;
            introCamera.GetComponent<Camera>().orthographicSize = introCameraSize;
            introCamera.enabled = true;
        }
        if (introPlayer != null)
            introPlayer.SetControlsLocked(false);
        if (bossName != null)
            bossName.alpha = nameAlpha;
        if (animator != null && animator.isActiveAndEnabled && !bossHealth.IsDead)
            animator.Play(IdleState, 0, 0f);
        if (introBar != null)
        {
            introBar.wholeNumbers = barWasWholeNumbers;
            introBar.SetValueWithoutNotify(introBar.maxValue);
        }

        nextAttackTime = Time.time + 0.9f;
    }

    private void OnDisable()
    {
        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
            introRoutine = null;
        }
        FinishIntro();
    }

    void Update()
    {
        if (bossHealth == null || bossHealth.IsDead)
        {
            if (recoveryEnds > 0f)
            {
                recoveryEnds = 0f;
                sr.color = normalColor;
            }
            return;
        }

        if (player == null || introActive)
            return;

        if (Time.time < recoveryEnds)
            return;

        recoveryEnds = 0f;
        FacePlayer();

        if (bossHealth.IsSecondPhase && !secondPhase)
        {
            secondPhase = true;
            phaseWindUpEnds = Time.time + PhaseWindUp;
            nextAttackTime = phaseWindUpEnds;
            animator.ResetTrigger("Attack");
            SoundEffects.Play(SoundEffects.Cue.WindUp);
        }

        if (Time.time < phaseWindUpEnds)
        {
            float pulse = Mathf.PingPong((phaseWindUpEnds - Time.time) * 5f, 1f);
            sr.color = Color.Lerp(normalColor, new Color(1f, 0.44f, 0.17f), pulse);
            return;
        }

        if (secondPhase)
            sr.color = normalColor;

        if (Time.time >= nextAttackTime)
        {
            SoundEffects.Play(SoundEffects.Cue.WindUp);
            animator.SetTrigger("Attack");
            nextAttackTime = Time.time +
                (secondPhase ? Mathf.Max(2.3f, attackCooldown) : attackCooldown);
        }
    }

    void FacePlayer()
    {
        bool playerOnLeft =
            player.position.x < transform.position.x;

        sr.flipX = playerOnLeft;

        if (firePoint != null)
        {
            Vector3 pos = firePoint.localPosition;

            pos.x = Mathf.Abs(pos.x) *
                (playerOnLeft ? -1f : 1f);

            firePoint.localPosition = pos;
        }
    }

    public void SpawnFireball()
    {
        if (introActive || bossHealth == null || bossHealth.IsDead ||
            Time.time < recoveryEnds ||
            (bossHealth.IsSecondPhase && (!secondPhase || Time.time < phaseWindUpEnds)))
            return;

        if (FireAtPlayer() && secondPhase)
            StartCoroutine(FireFollowUp());
    }

    private IEnumerator FireFollowUp()
    {
        yield return new WaitForSeconds(VolleySpacing);

        if (!FireAtPlayer())
            yield break;

        recoveryEnds = Time.time + VolleyRecovery;
        nextAttackTime = Mathf.Max(nextAttackTime, recoveryEnds);
        animator.ResetTrigger("Attack");
        animator.CrossFadeInFixedTime(IdleState, 0.08f, 0);
        sr.color = normalColor * new Color(0.78f, 0.88f, 1f, 1f);
    }

    private bool FireAtPlayer()
    {
        if (bossHealth == null || bossHealth.IsDead)
            return false;

        if (player == null || firePoint == null ||
            fireballPrefab == null)
            return false;

        Vector2 direction =
            (player.position + Vector3.up * 0.5f -
             firePoint.position).normalized;

        GameObject fireball = Instantiate(
            fireballPrefab,
            firePoint.position,
            Quaternion.identity
        );

        BossProjectails projectile =
            fireball.GetComponent<BossProjectails>();

        if (projectile != null)
        {
            projectile.SetDirection(direction);
        }

        return true;
    }
}
