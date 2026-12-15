
using UnityEngine;
using TMPro;

public class FPSMonitor : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text fpsText;

    [Header("Settings")]
    public int targetFPS = 30;
    public float updateInterval = 1f;

    private int frameCount = 0;
    private float elapsedTime = 0f;

    void Start()
    {
        if (Application.isMobilePlatform)
        {
            Application.targetFrameRate = targetFPS;
        }
    }

    void Update()
    {
        frameCount++;
        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= updateInterval)
        {
            float fps = frameCount / elapsedTime;

            if (fpsText != null)
            {
                fpsText.text = "FPS: " + fps.ToString("F1");
            }

            frameCount = 0;
            elapsedTime = 0f;
        }
    }
}
