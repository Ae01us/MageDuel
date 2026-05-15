using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text statsText;

    [Header("Scene Names")]
    public string levelSelectSceneName = "LevelSelect";

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show(int score, float timeRemaining, bool enemiesDefeated)
    {
        if (panel == null)
        {
            Debug.LogError("VictoryUI panel reference missing!");
            return;
        }

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        if (titleText != null)
        {
            titleText.text = enemiesDefeated ? "TRIAL CLEARED!" : "TIME UP!";
        }

        if (statsText != null)
        {
            statsText.text =
                $"Score: {score}\n" +
                $"Time Remaining: {minutes:00}:{seconds:00}\n" +
                $"Result: {(enemiesDefeated ? "All enemies defeated" : "Enemies survived")}";
        }

        SaveResults(score, timeRemaining, enemiesDefeated);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.SetActive(true);
    }

    void SaveResults(int score, float timeRemaining, bool enemiesDefeated)
    {
        ScoreSystem.SetLastResult(score, timeRemaining, enemiesDefeated);
    }

    public void BackToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectSceneName);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}