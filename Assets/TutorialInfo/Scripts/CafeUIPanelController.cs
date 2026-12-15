
using UnityEngine;

public class CafeUIPanelController : MonoBehaviour
{
    [Header("Service Buttons")]
    public GameObject drinkButtonsRow;
    public CounterInteraction counterInteraction;
    public QueueManager queueManager;

    [Header("Popup Panels")]
    public GameObject shopPanel;
    public GameObject settingsPanel;

    [Header("Save System")]
    public SaveGameManager saveGameManager;

    [Header("Distance Check")]
    public float checkInterval = 0.1f;

    private float nextCheckTime;

    void Awake()
    {
        CloseAll();

        if (drinkButtonsRow != null)
        {
            drinkButtonsRow.SetActive(false);
        }
    }

    void Update()
    {
        bool businessOpen = IsBusinessOpen();

        if (!businessOpen)
        {
            if ((shopPanel != null && shopPanel.activeSelf) ||
                (settingsPanel != null && settingsPanel.activeSelf))
            {
                CloseAll();
            }
        }

        if (Time.unscaledTime < nextCheckTime)
        {
            return;
        }

        nextCheckTime = Time.unscaledTime +
            Mathf.Max(0.05f, checkInterval);

        UpdateServiceButtons();
    }

    private bool IsBusinessOpen()
    {
        return BusinessDayManager.Instance == null ||
               BusinessDayManager.Instance.IsBusinessOpen;
    }

    private void UpdateServiceButtons()
    {
        if (drinkButtonsRow == null)
        {
            return;
        }

        bool popupOpen =
            (shopPanel != null && shopPanel.activeSelf) ||
            (settingsPanel != null && settingsPanel.activeSelf);

        bool canServe = false;

        if (IsBusinessOpen() &&
            !popupOpen &&
            counterInteraction != null &&
            queueManager != null)
        {
            bool playerNearCounter =
                counterInteraction.CanInteract();

            bool customerReady =
                queueManager.IsFirstCustomerAtServicePoint();

            canServe = playerNearCounter && customerReady;
        }

        if (drinkButtonsRow.activeSelf != canServe)
        {
            drinkButtonsRow.SetActive(canServe);
        }
    }

    public void ToggleShop()
    {
        if (!IsBusinessOpen() || shopPanel == null)
        {
            return;
        }

        bool shouldOpen = !shopPanel.activeSelf;

        CloseAll();
        shopPanel.SetActive(shouldOpen);
        UpdateServiceButtons();
    }

    public void ToggleSettings()
    {
        if (!IsBusinessOpen() || settingsPanel == null)
        {
            return;
        }

        bool shouldOpen = !settingsPanel.activeSelf;

        CloseAll();
        settingsPanel.SetActive(shouldOpen);
        UpdateServiceButtons();
    }

    public void CloseAll()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        UpdateServiceButtons();
    }

    public void ExitGame()
    {
        // Save progress before quitting.
        if (saveGameManager != null)
        {
            saveGameManager.SaveGame();
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
