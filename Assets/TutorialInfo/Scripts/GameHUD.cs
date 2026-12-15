
using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("Managers")]
    public EconomyManager economyManager;
    public InventoryManager inventoryManager;
    public QueueManager queueManager;

    [Header("UI Text")]
    public TMP_Text cashText;
    public TMP_Text revenueText;
    public TMP_Text profitText;
    public TMP_Text inventoryText;
    public TMP_Text orderText;

    void Update()
    {
        RefreshHUD();
    }

    void RefreshHUD()
    {
        if (economyManager == null ||
            inventoryManager == null ||
            queueManager == null)
        {
            return;
        }

        if (cashText != null)
        {
            cashText.text =
                "Cash: " + economyManager.currentCash + " VND";
        }

        if (revenueText != null)
        {
            revenueText.text =
                "Revenue: " + economyManager.totalRevenue + " VND";
        }

        if (profitText != null)
        {
            profitText.text =
                "Profit: " + economyManager.TotalProfit + " VND";
        }

        if (inventoryText != null)
        {
            inventoryText.text =
                "Coffee: " + inventoryManager.coffeeBeans +
                " | Milk: " + inventoryManager.milk +
                " | Tea: " + inventoryManager.teaLeaves;
        }

        if (orderText != null)
        {
            CustomerOrder order =
                queueManager.GetFirstCustomerOrder();

            if (order == null)
            {
                orderText.text = "Current Order: No customers";
            }
            else
            {
                orderText.text =
                    "Current Order: " +
                    order.GetDrinkName() +
                    " - " + order.orderPrice + " VND";
            }
        }
    }
}
