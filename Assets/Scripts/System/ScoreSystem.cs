using UnityEngine;

public static class ScoreSystem
{
    public static int LastScore { get; private set; }
    public static float LastTimeRemaining { get; private set; }
    public static bool LastCompleted { get; private set; }

    public static string CurrentLevelId { get; private set; } = "Level1";

    public static void SetCurrentLevel(string levelId)
    {
        CurrentLevelId = levelId;
    }

    public static void SetLastResult(int score, float timeRemaining, bool completed)
    {
        LastScore = score;
        LastTimeRemaining = timeRemaining;
        LastCompleted = completed;

        PlayerPrefs.SetInt(GetLastScoreKey(CurrentLevelId), score);
        PlayerPrefs.SetFloat(GetLastTimeKey(CurrentLevelId), timeRemaining);
        PlayerPrefs.SetInt(GetLastCompletedKey(CurrentLevelId), completed ? 1 : 0);

        int high = GetHighScore(CurrentLevelId);

        if (score > high)
        {
            PlayerPrefs.SetInt(GetHighScoreKey(CurrentLevelId), score);
        }

        float bestTime = GetBestTimeRemaining(CurrentLevelId);

        if (completed && timeRemaining > bestTime)
        {
            PlayerPrefs.SetFloat(GetBestTimeKey(CurrentLevelId), timeRemaining);
        }

        PlayerPrefs.Save();
    }

    public static int GetHighScore(string levelId)
    {
        return PlayerPrefs.GetInt(GetHighScoreKey(levelId), 0);
    }

    public static int GetLastScore(string levelId)
    {
        return PlayerPrefs.GetInt(GetLastScoreKey(levelId), 0);
    }

    public static float GetLastTimeRemaining(string levelId)
    {
        return PlayerPrefs.GetFloat(GetLastTimeKey(levelId), 0f);
    }

    public static float GetBestTimeRemaining(string levelId)
    {
        return PlayerPrefs.GetFloat(GetBestTimeKey(levelId), 0f);
    }

    public static bool GetLastCompleted(string levelId)
    {
        return PlayerPrefs.GetInt(GetLastCompletedKey(levelId), 0) == 1;
    }

    private static string GetHighScoreKey(string levelId) => $"HS_{levelId}";
    private static string GetLastScoreKey(string levelId) => $"LS_{levelId}";
    private static string GetLastTimeKey(string levelId) => $"LT_{levelId}";
    private static string GetBestTimeKey(string levelId) => $"BT_{levelId}";
    private static string GetLastCompletedKey(string levelId) => $"LC_{levelId}";
}