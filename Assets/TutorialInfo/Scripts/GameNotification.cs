
using System.Collections;
using UnityEngine;
using TMPro;

public class GameNotification : MonoBehaviour
{
    public static GameNotification Instance { get; private set; }

    [Header("UI References")]
    public TMP_Text notificationText;
    public CanvasGroup canvasGroup;

    [Header("Settings")]
    public float displayDuration = 2.5f;

    private Coroutine hideCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        HideNotification();
    }

    public static void Show(string message)
    {
        if (Instance != null)
        {
            Instance.ShowMessage(message);
        }
    }

    public void ShowMessage(string message)
    {
        if (notificationText == null || canvasGroup == null)
        {
            Debug.LogError("GameNotification is not configured!");
            return;
        }

        notificationText.text = message;
        canvasGroup.alpha = 1f;

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(
            displayDuration
        );

        HideNotification();
        hideCoroutine = null;
    }

    private void HideNotification()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
