using TMPro;
using UnityEngine;

public class RoundTimer : MonoBehaviour
{
    public float roundTime = 180f;
    public TMP_Text timerText;
    public VictoryUI victoryUI;
    public GameManager gameManager;

    private float currentTime;
    private bool roundEnded = false;

    void Start()
    {
        currentTime = roundTime;

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (victoryUI == null)
            victoryUI = FindFirstObjectByType<VictoryUI>();

        UpdateTimerUI();
    }

    void Update()
    {
        if (roundEnded) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            EndRound(false);
        }

        UpdateTimerUI();
    }

    public void AllEnemiesDefeated()
    {
        if (roundEnded) return;

        EndRound(true);
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }

    void EndRound(bool enemiesDefeated)
    {
        roundEnded = true;

        int finalScore = gameManager != null ? gameManager.score : 0;

        if (victoryUI != null)
        {
            victoryUI.Show(finalScore, currentTime, enemiesDefeated);
        }
        else
        {
            Debug.LogError("VictoryUI missing on RoundTimer.");
        }
    }
    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}