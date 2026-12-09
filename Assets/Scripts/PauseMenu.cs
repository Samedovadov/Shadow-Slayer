using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;

    [Header("Audio Snapshots")]
    [SerializeField] private AudioMixerSnapshot normalSnapshot;
    [SerializeField] private AudioMixerSnapshot pausedSnapshot;
    private PlayerHealth playerHealth;
    private Button rewardButton;

    void Start()
    {
        ResumeGame();
#if UNITY_ANDROID && !UNITY_EDITOR
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        Transform template = pausePanel.transform.Find("ResumeButton");
        if (template != null)
        {
            rewardButton = Instantiate(template.GetComponent<Button>(), template.parent);
            rewardButton.name = "RewardHealButton";
            RectTransform rect = (RectTransform)rewardButton.transform;
            rect.anchoredPosition += Vector2.right * (rect.rect.width + 32f);
            TMP_Text label = rewardButton.GetComponentInChildren<TMP_Text>(true);
            label.text = GameLanguage.Translate("WATCH AD · +1 HP");
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = label.fontSize * 0.65f;
            label.enableAutoSizing = true;
            rewardButton.onClick = new Button.ButtonClickedEvent();
            rewardButton.onClick.AddListener(() =>
            {
                if (playerHealth != null && playerHealth.CanHeal)
                    TestAds.ShowReward(() =>
                    {
                        if (playerHealth != null && playerHealth.CanHeal)
                            playerHealth.Heal(1);
                    });
            });
        }
#endif
    }

    private void Update()
    {
        if (rewardButton != null && pausePanel.activeSelf)
            rewardButton.interactable = playerHealth != null && playerHealth.CanHeal && TestAds.RewardAvailable;
    }

    public void PauseGame()
    {
        if (pausedSnapshot != null)
        {
            pausedSnapshot.TransitionTo(0f);
        }

        CameraFollow.CancelStrongHit();
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        RestoreNormalAudio();
        pausePanel.SetActive(false);
    }

    public void RestartGame()
    {
        RestoreNormalAudio();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        RestoreNormalAudio();
        SceneManager.LoadScene("MainMenu");
    }

    private void RestoreNormalAudio()
    {
        CameraFollow.CancelStrongHit();
        Time.timeScale = 1f;

        if (normalSnapshot != null)
        {
            normalSnapshot.TransitionTo(0f);
        }
    }
}
