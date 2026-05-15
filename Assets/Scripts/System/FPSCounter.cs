using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    public TMP_Text fpsText;

    private float timer;

    void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= 0.25f)
        {
            float fps = 1f / Time.unscaledDeltaTime;

            int roundedFPS = Mathf.RoundToInt(fps);

            fpsText.text = "FPS: " + roundedFPS;

            if (roundedFPS >= 60)
                fpsText.color = Color.green;
            else if (roundedFPS >= 30)
                fpsText.color = Color.yellow;
            else
    fpsText.color = Color.red;

            timer = 0f;
        }
    }
}