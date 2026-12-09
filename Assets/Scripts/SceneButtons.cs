
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButtons : MonoBehaviour
{
    [Header("Reset Confirmation")]
    public GameObject resetConfirmPanel;

    public void PlayGame()
    {
        SaveData data = SaveSystem.Load();

        if (data.completedLevels.Contains(3))
        {
            SaveSystem.ResetProgress();
            SceneManager.LoadScene("Level1");
            return;
        }

        string scene = !data.completedLevels.Contains(1) ? "Level1"
            : !data.completedLevels.Contains(4) ? "CombatTrial"
            : !data.completedLevels.Contains(2) ? "Level2"
            : "Level3";

        Debug.Log("Completed levels: " +
            string.Join(", ", data.completedLevels));

        Debug.Log("Loading level: " + scene);

        SceneManager.LoadScene(scene);
    }

    public void OpenResetConfirmation()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(true);
    }

    public void CancelReset()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        SaveSystem.ResetProgress();

        SceneManager.LoadScene("MainMenu");
    }

    public void PlayAgain()
    {
        ConfirmReset();
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
