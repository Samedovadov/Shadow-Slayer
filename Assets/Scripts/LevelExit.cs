
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelExit : MonoBehaviour
{
    [Header("Level Settings")]
    public string nextScene = "Level2";
    public LevelData levelData;

    [Header("UI")]
    public TMP_Text requirementText;
    [SerializeField] private EnemyHealth[] requiredEnemies = System.Array.Empty<EnemyHealth>();
    [SerializeField] private string[] enemyTips = System.Array.Empty<string>();
    [SerializeField] private bool advanceAfterDefeatingEnemies;

    private bool isLoading = false;
    private bool isOpen;
    private PlayerMovement trackedPlayer;
    private SpriteRenderer portalVisual;
    private Color portalColor;
    private int lastTipIndex = -2;

    private void Start()
    {
        portalVisual = GetComponentInChildren<SpriteRenderer>();
        if (portalVisual != null)
            portalColor = portalVisual.color;

        trackedPlayer = FindAnyObjectByType<PlayerMovement>();
        if (trackedPlayer == null || levelData == null)
            return;

        trackedPlayer.SetCrystalGoal(levelData.targetCrystals);
        isOpen = CanOpen(trackedPlayer.Crystals);
        trackedPlayer.CrystalsChanged += OnCrystalsChanged;
        UpdatePortalVisual();
        UpdateEnemyTip();
    }

    private void OnDestroy()
    {
        if (trackedPlayer != null)
            trackedPlayer.CrystalsChanged -= OnCrystalsChanged;
    }

    private bool HasEnoughCrystals(int count)
    {
        return count >= levelData.targetCrystals;
    }

    private int FirstRemainingEnemy()
    {
        for (int i = 0; i < requiredEnemies.Length; i++)
        {
            EnemyHealth enemy = requiredEnemies[i];
            if (enemy != null && !enemy.IsDefeated)
                return i;
        }

        return -1;
    }

    private bool CanOpen(int crystals)
    {
        return HasEnoughCrystals(crystals) && FirstRemainingEnemy() < 0;
    }

    private void UpdateEnemyTip()
    {
        if (requiredEnemies.Length == 0 || requirementText == null)
            return;

        int index = FirstRemainingEnemy();
        if (index == lastTipIndex)
            return;

        lastTipIndex = index;
        requirementText.text = GameLanguage.Translate(index < 0
            ? "Trial complete! Follow the path to the portal."
            : enemyTips[index]);
    }

    private void OnCrystalsChanged(int count)
    {
        bool wasOpen = isOpen;
        isOpen = CanOpen(count);

        if (isOpen && !wasOpen)
        {
            if (requirementText != null && requiredEnemies.Length == 0)
                requirementText.text = "";

            SoundEffects.Play(SoundEffects.Cue.PortalOpen);
        }

        UpdatePortalVisual();
    }

    private void Update()
    {
        if (advanceAfterDefeatingEnemies)
        {
            if (!isLoading && levelData != null && requiredEnemies.Length > 0 &&
                FirstRemainingEnemy() < 0)
            {
                CompleteLevel();
                return;
            }

            UpdateEnemyTip();
            return;
        }

        if (requiredEnemies.Length > 0 && trackedPlayer != null && levelData != null)
        {
            if (!isOpen && CanOpen(trackedPlayer.Crystals))
                OnCrystalsChanged(trackedPlayer.Crystals);

            UpdateEnemyTip();
        }

        if (isOpen)
            UpdatePortalVisual();
    }

    private void UpdatePortalVisual()
    {
        if (portalVisual == null)
            return;

        if (isOpen)
        {
            Color highlight = new Color(0.64f, 1f, 0.82f, portalColor.a);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
            portalVisual.color = Color.Lerp(portalColor, highlight, pulse);
        }
        else
        {
            portalVisual.color = new Color(0.45f, 0.45f, 0.45f, portalColor.a);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (advanceAfterDefeatingEnemies || !other.CompareTag("Player") || isLoading)
            return;

        if (levelData == null)
        {
            Debug.LogError("LevelData is not assigned!");
            return;
        }

        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player == null)
        {
            Debug.LogError("PlayerMovement not found!");
            return;
        }

        if (FirstRemainingEnemy() >= 0)
            return;

        if (!HasEnoughCrystals(player.Crystals))
        {
            int remaining =
                levelData.targetCrystals - player.Crystals;

            Debug.Log(
                "You need " + remaining + " more crystals!"
            );

            if (requirementText != null)
            {
                requirementText.text =
                    string.Format(GameLanguage.Translate("Need {0} more crystals!"), remaining);
            }

            return;
        }

        CompleteLevel();
    }

    private void CompleteLevel()
    {
        isLoading = true;

        if (requirementText != null)
        {
            requirementText.text = "";
        }

        SaveData data = SaveSystem.Load();

        int completedLevel = levelData.levelNumber;

        if (!data.completedLevels.Contains(completedLevel))
        {
            data.completedLevels.Add(completedLevel);
        }

        data.highestUnlockedLevel = Mathf.Max(
            data.highestUnlockedLevel,
            advanceAfterDefeatingEnemies ? 2 : completedLevel + 1
        );

        SaveSystem.Save(data);

        Debug.Log("LEVEL SAVED: " + completedLevel);

        if (advanceAfterDefeatingEnemies)
            SceneManager.LoadScene(nextScene);
        else
            TestAds.LoadNextLevel(nextScene);
    }
}
