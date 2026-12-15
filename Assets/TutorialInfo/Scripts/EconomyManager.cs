
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    [Header("Money")]
    public int startingCash = 100000;

    public int currentCash;
    public int totalRevenue;
    public int totalIngredientCost;
    public int totalPurchases;
    public int completedOrders;

    public int TotalProfit
    {
        get
        {
            return totalRevenue - totalIngredientCost;
        }
    }

    void Start()
    {
        currentCash = startingCash;
        totalRevenue = 0;
        totalIngredientCost = 0;
        totalPurchases = 0;
        completedOrders = 0;

        ShowEconomyStatus();
    }

    public void AddRevenue(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Invalid revenue amount!");
            return;
        }

        currentCash += amount;
        totalRevenue += amount;
        completedOrders++;

        Debug.Log("Payment received: " + amount + " VND");

        ShowEconomyStatus();
    }

    public void AddIngredientCost(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("Invalid ingredient cost!");
            return;
        }

        // Record expense without deducting cash again.
        totalIngredientCost += amount;

        Debug.Log("Ingredient cost recorded: " + amount);
    }

    public bool TrySpendCash(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Invalid purchase amount!");
            return false;
        }

        if (currentCash < amount)
        {
            Debug.LogWarning(
                "Not enough cash to buy ingredients!"
            );

            GameNotification.Show(
                "Not enough cash to buy ingredients!"
            );

            return false;
        }

        currentCash -= amount;
        totalPurchases += amount;

        Debug.Log("Purchase paid: " + amount + " VND");

        ShowEconomyStatus();
        return true;
    }

    public void ShowEconomyStatus()
    {
        Debug.Log(
            "Cash: " + currentCash +
            " | Revenue: " + totalRevenue +
            " | Ingredient Cost: " + totalIngredientCost +
            " | Purchases: " + totalPurchases +
            " | Profit: " + TotalProfit +
            " | Orders: " + completedOrders
        );
    }
}
