using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Level 1")]
    public string level1Id = "Level1";
    public string level1SceneName = "Level1";
    public TMP_Text level1HighScoreText;
    public TMP_Text level1LastScoreText;
    public TMP_Text level1BestTimeText;
    public TMP_Text level1LastTimeText;

    [Header("Level 2")]
    public string level2Id = "Level2";
    public string level2SceneName = "Level2";
    public TMP_Text level2HighScoreText;
    public TMP_Text level2LastScoreText;
    public TMP_Text level2BestTimeText;
    public TMP_Text level2LastTimeText;

    [Header("Endless")]
    public string endlessId = "Endless";
    public string endlessSceneName = "Endless";
    public TMP_Text endlessHighScoreText;
    public TMP_Text endlessLastScoreText;
    public TMP_Text endlessBestTimeText;
    public TMP_Text endlessLastTimeText;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Refresh();
    }

    public void Refresh()
    {
        level1HighScoreText.text = $"High Score: {ScoreSystem.GetHighScore(level1Id)}";
        level1LastScoreText.text = $"Last Score: {ScoreSystem.GetLastScore(level1Id)}";
        level1BestTimeText.text = $"Best Time Left: {FormatTime(ScoreSystem.GetBestTimeRemaining(level1Id))}";
        level1LastTimeText.text = $"Last Time Left: {FormatTime(ScoreSystem.GetLastTimeRemaining(level1Id))}";

        level2HighScoreText.text = $"High Score: {ScoreSystem.GetHighScore(level2Id)}";
        level2LastScoreText.text = $"Last Score: {ScoreSystem.GetLastScore(level2Id)}";
        level2BestTimeText.text = $"Best Time Left: {FormatTime(ScoreSystem.GetBestTimeRemaining(level2Id))}";
        level2LastTimeText.text = $"Last Time Left: {FormatTime(ScoreSystem.GetLastTimeRemaining(level2Id))}";

        endlessHighScoreText.text = $"High Score: {ScoreSystem.GetHighScore(endlessId)}";
        endlessLastScoreText.text = $"Last Score: {ScoreSystem.GetLastScore(endlessId)}";
        endlessBestTimeText.text = $"Best Time Left: {FormatTime(ScoreSystem.GetBestTimeRemaining(endlessId))}";
        endlessLastTimeText.text = $"Last Time Left: {FormatTime(ScoreSystem.GetLastTimeRemaining(endlessId))}";
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return $"{minutes:00}:{seconds:00}";
    }

    public void PlayLevel1()
    {
        ScoreSystem.SetCurrentLevel(level1Id);
        SceneManager.LoadScene(level1SceneName);
    }

    public void PlayLevel2()
    {
        ScoreSystem.SetCurrentLevel(level2Id);
        SceneManager.LoadScene(level2SceneName);
    }

    public void PlayEndless()
    {
        ScoreSystem.SetCurrentLevel(endlessId);
        SceneManager.LoadScene(endlessSceneName);
    }

    public void ReturnHome()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}