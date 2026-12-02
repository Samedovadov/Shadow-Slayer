using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 5f;

    private const float HitStopDuration = 0.05f;
    private const float ShakeDuration = 0.16f;

    private Vector3 shakeOffset;
    private float shakeEnd;
    private float hitStopEnd;
    private float previousTimeScale;
    private bool hitStopActive;

    public static void PlayStrongHit()
    {
        Camera camera = Camera.main;
        if (camera != null && camera.TryGetComponent(out CameraFollow follow) && follow.isActiveAndEnabled)
            follow.BeginStrongHit();
    }

    public static void CancelStrongHit()
    {
        Camera camera = Camera.main;
        if (camera != null && camera.TryGetComponent(out CameraFollow follow))
            follow.ClearStrongHit();
    }

    private void BeginStrongHit()
    {
        if (hitStopActive || Time.timeScale <= 0f)
            return;

        float now = Time.unscaledTime;
        shakeEnd = now + ShakeDuration;
        hitStopEnd = now + HitStopDuration;
        previousTimeScale = Time.timeScale;
        hitStopActive = true;
        Time.timeScale = 0f;
    }

    void LateUpdate()
    {
        float now = Time.unscaledTime;
        if (hitStopActive && now >= hitStopEnd)
            EndHitStop();

        Vector3 position = transform.position - shakeOffset;
        if (player != null)
            position.x = Mathf.Lerp(position.x, player.position.x, followSpeed * Time.deltaTime);

        float strength = 0.075f * Mathf.Clamp01((shakeEnd - now) / ShakeDuration);
        shakeOffset = strength > 0f ? (Vector3)(Random.insideUnitCircle * strength) : Vector3.zero;
        transform.position = position + shakeOffset;
    }

    private void EndHitStop()
    {
        if (!hitStopActive)
            return;

        hitStopActive = false;
        if (Time.timeScale == 0f)
            Time.timeScale = previousTimeScale;
    }

    private void ClearStrongHit()
    {
        EndHitStop();
        shakeEnd = 0f;
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
    }

    private void OnDisable()
    {
        ClearStrongHit();
    }
}
