
using UnityEngine;

public class RestockManager : MonoBehaviour
{
    public EconomyManager economyManager;
    public InventoryManager inventoryManager;

    [Header("Restock Settings")]
    public int restockAmount = 5;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            BuyCoffee();
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            BuyMilk();
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            BuyTea();
        }
    }

    bool CanRestock()
    {
        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return false;
        }

        if (economyManager == null ||
            inventoryManager == null)
        {
            Debug.LogError("RestockManager is not configured!");
            return false;
        }

        if (restockAmount <= 0)
        {
            Debug.LogError("Invalid restock amount!");
            return false;
        }

        return true;
    }

    public void BuyCoffee()
    {
        if (!CanRestock()) return;

        int cost = restockAmount * inventoryManager.coffeeCost;

        if (economyManager.TrySpendCash(cost))
        {
            inventoryManager.AddCoffee(restockAmount);
            Debug.Log("Coffee restocked successfully!");
            GameNotification.Show("Imported coffees");
        }
    }

    public void BuyMilk()
    {
        if (!CanRestock()) return;

        int cost = restockAmount * inventoryManager.milkCost;

        if (economyManager.TrySpendCash(cost))
        {
            inventoryManager.AddMilk(restockAmount);
            Debug.Log("Milk restocked successfully!");
            GameNotification.Show("Imported milks");
        }
    }

    public void BuyTea()
    {
        if (!CanRestock()) return;

        int cost = restockAmount * inventoryManager.teaCost;

        if (economyManager.TrySpendCash(cost))
        {
            inventoryManager.AddTea(restockAmount);
            Debug.Log("Tea restocked successfully!");
            GameNotification.Show("Imported teas");
        }
    }
}
