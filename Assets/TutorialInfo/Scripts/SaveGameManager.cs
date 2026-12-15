using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class SaveGameManager : MonoBehaviour
{
    [Header("References")]
    public EconomyManager economyManager;
    public InventoryManager inventoryManager;
    public UpgradeManager upgradeManager;
    public BusinessDayManager businessDayManager;

    private string savePath;
    private bool isReady = false;

    [Serializable]
    public class SaveData
    {
        public int saveVersion = 1;

        // Economy
        public int currentCash;
        public int totalRevenue;
        public int totalIngredientCost;
        public int totalPurchases;
        public int completedOrders;

        // Inventory
        public int coffeeBeans;
        public int milk;
        public int teaLeaves;

        // Upgrades
        public int speedLevel;
        public int restockLevel;
        public int queueLevel;

        // Day Summary
        public int currentDay;
        public float timeRemaining;
        public bool dayEnded;

        public int dayStartRevenue;
        public int dayStartCost;
        public int dayStartOrders;
    }

    private IEnumerator Start()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "savegame.json"
        );

        // Wait for other managers to run Start().
        yield return null;

        if (!HasValidReferences())
        {
            Debug.LogError("SaveGameManager is not configured!");
            yield break;
        }

        isReady = true;

        if (File.Exists(savePath))
        {
            LoadGame();
        }
        else
        {
            Debug.Log("No save file. Starting a new game.");
        }
    }

    private bool HasValidReferences()
    {
        return economyManager != null &&
               inventoryManager != null &&
               upgradeManager != null;
    }

    public void SaveGame()
    {
        if (!isReady || !HasValidReferences())
        {
            Debug.LogWarning("Save system is not ready!");
            return;
        }

        SaveData data = new SaveData();

        data.currentCash = economyManager.currentCash;
        data.totalRevenue = economyManager.totalRevenue;
        data.totalIngredientCost = economyManager.totalIngredientCost;
        data.totalPurchases = economyManager.totalPurchases;
        data.completedOrders = economyManager.completedOrders;

        data.coffeeBeans = inventoryManager.coffeeBeans;
        data.milk = inventoryManager.milk;
        data.teaLeaves = inventoryManager.teaLeaves;

        data.speedLevel = upgradeManager.speedLevel;
        data.restockLevel = upgradeManager.restockLevel;
        data.queueLevel = upgradeManager.queueLevel;

        if(businessDayManager != null)
        {
            data.currentDay = businessDayManager.currentDay;
            data.timeRemaining = businessDayManager.timeRemaining;
            data.dayEnded = businessDayManager.dayEnded;
            data.dayStartRevenue = businessDayManager.dayStartRevenue;
            data.dayStartCost = businessDayManager.dayStartCost;
            data.dayStartOrders = businessDayManager.dayStartOrders;
        }

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);

            Debug.Log("Game saved: " + savePath);
            GameNotification.Show("Game saved!");
        }
        catch (Exception e)
        {
            Debug.LogError("Save failed: " + e.Message);
            GameNotification.Show("Failed to save game!");
        }
    }

    public void LoadGame()
    {
        if (!isReady || !HasValidReferences())
        {
            Debug.LogWarning("Save system is not ready!");
            return;
        }

        if (!File.Exists(savePath))
        {
            Debug.LogWarning("No save file found!");
            GameNotification.Show("No saved data!");
            return;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null || data.saveVersion != 1)
            {
                Debug.LogError("Invalid save data version!");
                return;
            }

            if (data.currentCash < 0 ||
                data.totalRevenue < 0 ||
                data.totalIngredientCost < 0 ||
                data.totalPurchases < 0 ||
                data.completedOrders < 0 ||
                data.coffeeBeans < 0 ||
                data.milk < 0 ||
                data.teaLeaves < 0)
            {
                Debug.LogError("Save data contains invalid values!");
                return;
            }

            economyManager.currentCash = data.currentCash;
            economyManager.totalRevenue = data.totalRevenue;
            economyManager.totalIngredientCost = data.totalIngredientCost;
            economyManager.totalPurchases = data.totalPurchases;
            economyManager.completedOrders = data.completedOrders;

            inventoryManager.coffeeBeans = data.coffeeBeans;
            inventoryManager.milk = data.milk;
            inventoryManager.teaLeaves = data.teaLeaves;

            upgradeManager.RestoreUpgradeLevels(
                data.speedLevel,
                data.restockLevel,
                data.queueLevel
            );

            if(businessDayManager != null)
            {
                businessDayManager.RestoreDayState(
                    data.currentDay,
                    data.timeRemaining,
                    data.dayEnded,
                    data.dayStartRevenue,
                    data.dayStartCost,
                    data.dayStartOrders
                    );
            }

            economyManager.ShowEconomyStatus();
            inventoryManager.ShowInventory();

            Debug.Log("Game loaded successfully!");
            GameNotification.Show("Game loaded!");
        }
        catch (Exception e)
        {
            Debug.LogError("Load failed: " + e.Message);
            GameNotification.Show("Load file failed!");
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && isReady)
        {
            SaveGame();
        }
    }

    private void OnApplicationQuit()
    {
        if (isReady)
        {
            SaveGame();
        }
    }

    public void StartNewGame()
    {
        if (!isReady || string.IsNullOrEmpty(savePath))
        {
            Debug.LogWarning("Save system is not ready!");
            return;
        }

        try
        {
            // Remove previous saved progress.
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }

            Debug.Log("Old save deleted. Starting new game.");

            // Reload the initial cafe scene.
            SceneManager.LoadScene(
                "CafeMain",
                LoadSceneMode.Single
            );
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "Cannot start new game: " + e.Message
            );

            GameNotification.Show(
                "Unable to start a new game!"
            );
        }
    }
}
