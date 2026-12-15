using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BusinessDayManager : MonoBehaviour
{
    public static BusinessDayManager Instance { get; private set; }

    [Header("References")]
    public EconomyManager economyManager;
    public CustomerSpawner customerSpawner;
    public SaveGameManager saveGameManager;

    [Header("UI")]
    public TMP_Text dayTimerText;
    public GameObject daySummaryPanel;
    public TMP_Text daySummaryText;
    public Button nextDayButton;
    public Button newGameButton;

    [Header("Day Settings")]
    public int maxDays = 5;
    public float dayDuration = 180f;

    [Header("Current State")]
    public int currentDay = 1;
    public float timeRemaining;
    public bool dayEnded = false;

    [Header("Daily Statistics Baseline")]
    public int dayStartRevenue;
    public int dayStartCost;
    public int dayStartOrders;

    public bool IsBusinessOpen
    {
        get { return !dayEnded; }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeRemaining = dayDuration;
        dayEnded = false;

        if (economyManager != null)
        {
            CaptureDayBaseline();
        }

        if (daySummaryPanel != null)
        {
            daySummaryPanel.SetActive(false);
        }

        UpdateTimerText();
    }

    void Update()
    {
        if (dayEnded)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndDay();
        }

        UpdateTimerText();
    }

    void CaptureDayBaseline()
    {
        dayStartRevenue = economyManager.totalRevenue;
        dayStartCost = economyManager.totalIngredientCost;
        dayStartOrders = economyManager.completedOrders;
    }

    void UpdateTimerText()
    {
        if (dayTimerText == null)
        {
            return;
        }

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        dayTimerText.text =
            "DAY " + currentDay + "/" + maxDays +
            " - " + minutes.ToString("00") +
            ":" + seconds.ToString("00");
    }

    void EndDay()
    {
        dayEnded = true;

        if (customerSpawner != null)
        {
            customerSpawner.autoSpawn = false;
        }

        ShowDaySummary();

        if (saveGameManager != null)
        {
            saveGameManager.SaveGame();
        }
    }

    void ShowDaySummary()
    {
        if (economyManager == null ||
            daySummaryPanel == null ||
            daySummaryText == null)
        {
            Debug.LogError("BusinessDayManager UI is missing!");
            return;
        }

        int revenue =
            economyManager.totalRevenue - dayStartRevenue;

        int cost =
            economyManager.totalIngredientCost - dayStartCost;

        int orders =
            economyManager.completedOrders - dayStartOrders;

        int profit = revenue - cost;

        string heading = currentDay >= maxDays
            ? "GAME COMPLETED!"
            : "DAY " + currentDay + " COMPLETED!";

        daySummaryText.text =
            heading +
            "\n\nRevenue: " + revenue + " VND" +
            "\nIngredient Cost: " + cost + " VND" +
            "\nProfit: " + profit + " VND" +
            "\nCompleted Orders: " + orders;

        daySummaryPanel.SetActive(true);

        if (nextDayButton != null)
        {
            nextDayButton.gameObject.SetActive(
                currentDay < maxDays
            );
        }
        if (newGameButton != null)
        {
            newGameButton.gameObject.SetActive(
                currentDay >= maxDays
                );
        }
    }

    public void NextDay()
    {
        if (!dayEnded || currentDay >= maxDays)
        {
            return;
        }

        currentDay++;
        timeRemaining = dayDuration;
        dayEnded = false;

        CaptureDayBaseline();

        if (daySummaryPanel != null)
        {
            daySummaryPanel.SetActive(false);
        }

        if (customerSpawner != null)
        {
            customerSpawner.autoSpawn = true;
        }

        UpdateTimerText();

        if (saveGameManager != null)
        {
            saveGameManager.SaveGame();
        }

        GameNotification.Show(
            "Day " + currentDay + " started!"
        );
    }

    public void RestoreDayState(
        int savedDay,
        float savedTime,
        bool savedEnded,
        int savedRevenueBaseline,
        int savedCostBaseline,
        int savedOrdersBaseline)
    {
        if (economyManager == null)
        {
            return;
        }

        // Backward compatibility with older save files.
        if (savedDay < 1)
        {
            currentDay = 1;
            timeRemaining = dayDuration;
            dayEnded = false;
            CaptureDayBaseline();
        }
        else
        {
            currentDay = Mathf.Clamp(savedDay, 1, maxDays);
            timeRemaining = Mathf.Clamp(
                savedTime, 0f, dayDuration
            );

            dayEnded = savedEnded;

            dayStartRevenue = Mathf.Clamp(
                savedRevenueBaseline,
                0,
                economyManager.totalRevenue
            );

            dayStartCost = Mathf.Clamp(
                savedCostBaseline,
                0,
                economyManager.totalIngredientCost
            );

            dayStartOrders = Mathf.Clamp(
                savedOrdersBaseline,
                0,
                economyManager.completedOrders
            );

            if (timeRemaining <= 0f)
            {
                dayEnded = true;
            }
        }

        if (customerSpawner != null)
        {
            customerSpawner.autoSpawn = !dayEnded;
        }

        if (dayEnded)
        {
            ShowDaySummary();
        }
        else if (daySummaryPanel != null)
        {
            daySummaryPanel.SetActive(false);
        }

        UpdateTimerText();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
