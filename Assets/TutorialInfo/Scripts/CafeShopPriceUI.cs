
using UnityEngine;
using TMPro;
using System.Globalization;

public class CafeShopPriceUI : MonoBehaviour
{
    [Header("Managers")]
    public InventoryManager inventoryManager;
    public RestockManager restockManager;
    public UpgradeManager upgradeManager;

    [Header("Restock Button Labels")]
    public TMP_Text coffeePriceText;
    public TMP_Text milkPriceText;
    public TMP_Text teaPriceText;

    [Header("Upgrade Button Labels")]
    public TMP_Text speedUpgradeText;
    public TMP_Text restockUpgradeText;
    public TMP_Text queueUpgradeText;

    private float nextUpdateTime;

    private string Money(int amount)
    {
        return amount.ToString(
            "N0",
            CultureInfo.GetCultureInfo("vi-VN")
        ) + " VND";
    }

    void OnEnable()
    {
        nextUpdateTime = 0f;
        RefreshPrices();
    }

    void Update()
    {
        if (Time.unscaledTime < nextUpdateTime)
        {
            return;
        }

        nextUpdateTime = Time.unscaledTime + 0.25f;
        RefreshPrices();
    }

    public void RefreshPrices()
    {
        if (inventoryManager == null ||
            restockManager == null ||
            upgradeManager == null)
        {
            return;
        }

        int amount = restockManager.restockAmount;

        // Ingredient purchase prices.
        if (coffeePriceText != null)
        {
            coffeePriceText.text =
                "BUY COFFEE\n+" + amount +
                " | " + Money(
                    amount * inventoryManager.coffeeCost
                );
        }

        if (milkPriceText != null)
        {
            milkPriceText.text =
                "BUY MILK\n+" + amount +
                " | " + Money(
                    amount * inventoryManager.milkCost
                );
        }

        if (teaPriceText != null)
        {
            teaPriceText.text =
                "BUY TEA\n+" + amount +
                " | " + Money(
                    amount * inventoryManager.teaCost
                );
        }

        // Speed upgrade.
        if (speedUpgradeText != null)
        {
            if (upgradeManager.speedLevel >=
                upgradeManager.maxLevel)
            {
                speedUpgradeText.text = "SPEED\nMAX";
            }
            else
            {
                int cost = upgradeManager.speedBaseCost *
                    (upgradeManager.speedLevel + 1);

                speedUpgradeText.text =
                    "SPEED LV." +
                    (upgradeManager.speedLevel + 1) +
                    "\n" + Money(cost);
            }
        }

        // Restock upgrade.
        if (restockUpgradeText != null)
        {
            if (upgradeManager.restockLevel >=
                upgradeManager.maxLevel)
            {
                restockUpgradeText.text = "RESTOCK\nMAX";
            }
            else
            {
                int cost = upgradeManager.restockBaseCost *
                    (upgradeManager.restockLevel + 1);

                restockUpgradeText.text =
                    "RESTOCK LV." +
                    (upgradeManager.restockLevel + 1) +
                    "\n" + Money(cost);
            }
        }

        // Queue capacity upgrade.
        if (queueUpgradeText != null)
        {
            if (upgradeManager.queueLevel >=
                upgradeManager.maxQueueLevel)
            {
                queueUpgradeText.text = "QUEUE\nMAX";
            }
            else
            {
                int cost = upgradeManager.queueBaseCost *
                    (upgradeManager.queueLevel + 1);

                queueUpgradeText.text =
                    "QUEUE LV." +
                    (upgradeManager.queueLevel + 1) +
                    "\n" + Money(cost);
            }
        }
    }
}
