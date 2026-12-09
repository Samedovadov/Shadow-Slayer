
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int hp = 3;
    public float fallLimit = -8f;
    public TMP_Text healthText;
    [SerializeField] private Image heartIcon;

    public int HP => hp;
    public bool CanHeal => hp > 0 && hp < MaxHealth;

    [Header("Audio")]
    public AudioClip hurtSound;
    public AudioClip healSound;

    private bool invincible = false;
    private bool isRestarting = false;

    private SpriteRenderer sr;
    private AudioSource audioSource;
    private PlayerData playerData;
    private Color heartColor;
    private Vector3 heartScale;
    private float heartFlashEndsAt;

    private const float HeartFlashDuration = 0.24f;

    private int MaxHealth => playerData != null
        ? Mathf.Max(1, playerData.maxHealth)
        : 3;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        if (heartIcon != null)
        {
            heartColor = heartIcon.color;
            heartScale = heartIcon.rectTransform.localScale;
        }

        PlayerMovement movement = GetComponent<PlayerMovement>();

        if (movement != null)
        {
            playerData = movement.playerData;
        }

        if (playerData != null)
        {
            fallLimit = playerData.fallLimit;
        }
        else
        {
            Debug.LogWarning("PlayerData not found!");
        }

        SaveData data = SaveSystem.Load();

        string sceneName = SceneManager.GetActiveScene().name;

        if (string.IsNullOrEmpty(data.currentLevelScene) &&
            data.completedLevels.Count == 0)
        {
            data.savedHealth = MaxHealth;
            data.savedCrystals = 0;
        }

        if (data.currentLevelScene != sceneName)
        {
            data.currentLevelScene = sceneName;
            data.levelStartHealth = data.savedHealth;
            data.levelStartCrystals = data.savedCrystals;
        }

        data.savedHealth = Mathf.Clamp(
            data.savedHealth,
            1,
            MaxHealth
        );

        data.levelStartHealth = Mathf.Clamp(
            data.levelStartHealth,
            1,
            MaxHealth
        );

        SaveSystem.Save(data);

        hp = data.savedHealth;

        UpdateHealthUI();
    }

    void Update()
    {
        if (heartFlashEndsAt > 0f)
        {
            float strength = Mathf.Clamp01((heartFlashEndsAt - Time.unscaledTime) / HeartFlashDuration);
            SetHeartFlash(strength);

            if (strength <= 0f)
                heartFlashEndsAt = 0f;
        }

        if (!isRestarting && transform.position.y < fallLimit)
        {
            RestartLevel();
        }
    }

    public void TakeDamage(int damage)
    {
        if (invincible || isRestarting || damage <= 0)
            return;

        hp = Mathf.Max(0, hp - damage);
        UpdateHealthUI();
        PlayDamageFeedback();

        if (audioSource != null && hurtSound != null)
        {
            SoundEffects.PlayVaried(hurtSound, audioSource.volume);
        }

        if (hp <= 0)
        {
            RestartLevel();
            return;
        }

        SavePlayerData();
        StartCoroutine(Blink());
    }

    private void PlayDamageFeedback()
    {
        if (heartIcon != null)
        {
            heartFlashEndsAt = Time.unscaledTime + HeartFlashDuration;
            SetHeartFlash(1f);
        }

#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
        Handheld.Vibrate();
#endif
    }

    private void SetHeartFlash(float strength)
    {
        heartIcon.color = Color.Lerp(heartColor, new Color(1f, 0.45f, 0.45f, heartColor.a), strength);
        heartIcon.rectTransform.localScale = heartScale * (1f + 0.28f * strength);
    }

    IEnumerator Blink()
    {
        invincible = true;

        for (int i = 0; i < 6; i++)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.15f);
        }

        sr.enabled = true;
        invincible = false;
    }

    public void Heal(int amount)
    {
        if (isRestarting || amount <= 0)
            return;

        int oldHp = hp;

        hp = Mathf.Min(MaxHealth, hp + amount);
        UpdateHealthUI();

        if (hp > oldHp)
        {
            if (audioSource != null && healSound != null)
            {
                SoundEffects.PlayVaried(healSound, audioSource.volume);
            }

            SavePlayerData();
        }
    }

    public void SetHealth(int amount)
    {
        hp = Mathf.Clamp(amount, 1, MaxHealth);
        UpdateHealthUI();
        SavePlayerData();
    }

    void SavePlayerData()
    {
        SaveData data = SaveSystem.Load();
        data.savedHealth = hp;
        SaveSystem.Save(data);
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = hp + "/" + MaxHealth;
        }
    }

    void RestartLevel()
    {
        if (isRestarting)
            return;

        isRestarting = true;
        SoundEffects.Play(SoundEffects.Cue.Death);

        SaveData data = SaveSystem.Load();

        data.savedHealth = Mathf.Clamp(
            data.levelStartHealth,
            1,
            MaxHealth
        );

        data.savedCrystals = data.levelStartCrystals;

        SaveSystem.Save(data);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
