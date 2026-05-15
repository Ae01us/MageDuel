using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text HPText;
    public TMP_Text WaveText;
    public TMP_Text ScoreText;

    public void SetHP(int hp, int maxHp)
    {
        if (HPText != null)
            HPText.text = $"HP: {hp}/{maxHp}";
    }

    public void SetWave(int wave)
    {
        if (WaveText != null)
            WaveText.text = $"Wave: {wave}";
    }

    public void SetScore(int score)
    {
        if (ScoreText != null)
            ScoreText.text = $"Score: {score}";
    }
}