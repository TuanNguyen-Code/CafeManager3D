
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("References")]
    public EconomyManager economyManager;

    public PlayerMovement playerMovement;

    public RestockManager restockManager;

    [Header("Queue Upgrade")]
    public QueueManager queueManager;

    public int queueLevel = 0;
    public int maxQueueLevel = 2;
    public int queueBaseCost = 40000;

    private int baseQueueCapacity;

    [Header("Upgrade Levels")]
    public int speedLevel = 0;
    public int restockLevel = 0;

    [Header("Upgrade Settings")]
    public int maxLevel = 3;
    public int speedBaseCost = 20000;
    public int restockBaseCost = 30000;

    private float baseMoveSpeed;
    private int baseRestockAmount;

    void Start()
    {
        if (playerMovement == null ||
            restockManager == null)
        {
            Debug.LogError("UpgradeManager missing references!");
            enabled = false;
            return;
        }

        baseMoveSpeed = playerMovement.moveSpeed;
        baseRestockAmount = restockManager.restockAmount;

        speedLevel = 0;
        restockLevel = 0;

        if (queueManager == null)
        {
            Debug.LogError("QueueManager is missing!");
        }
        else
        {
            baseQueueCapacity = queueManager.activeCapacity;
            queueLevel = 0;
        }
    }

    public void UpgradeSpeed()
    {
        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return;
        }

        if (economyManager == null ||
            playerMovement == null)
        {
            Debug.LogError("Speed upgrade not configured!");
            return;
        }

        if (speedLevel >= maxLevel)
        {
            GameNotification.Show("Max speed level reached!");
            return;
        }

        int cost = speedBaseCost * (speedLevel + 1);

        if (!economyManager.TrySpendCash(cost))
        {
            return;
        }

        speedLevel++;

        playerMovement.moveSpeed =
            baseMoveSpeed + speedLevel;

        GameNotification.Show(
            "Speed upgraded! Level " + speedLevel
        );

        Debug.Log(
            "Speed level: " + speedLevel +
            " | Move Speed: " + playerMovement.moveSpeed
        );
    }

    public void UpgradeRestock()
    {
        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return;
        }

        if (economyManager == null ||
            restockManager == null)
        {
            Debug.LogError("Restock upgrade not configured!");
            return;
        }

        if (restockLevel >= maxLevel)
        {
            GameNotification.Show("Max restock level reached!");
            return;
        }

        int cost = restockBaseCost * (restockLevel + 1);

        if (!economyManager.TrySpendCash(cost))
        {
            return;
        }

        restockLevel++;

        restockManager.restockAmount =
            baseRestockAmount + restockLevel * 2;

        GameNotification.Show(
            "Restock upgraded! Level " + restockLevel
        );

        Debug.Log(
            "Restock level: " + restockLevel +
            " | Restock Amount: " +
            restockManager.restockAmount
        );
    }

    public void UpgradeQueueCapacity()
    {
        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return;
        }

        if (economyManager == null || queueManager == null)
        {
            Debug.LogError("Queue upgrade is not configured!");
            return;
        }

        if (queueLevel >= maxQueueLevel)
        {
            GameNotification.Show("Max queue level reached!");
            return;
        }

        int newCapacity = baseQueueCapacity + queueLevel + 1;

        if (newCapacity > queueManager.queuePoints.Length)
        {
            Debug.LogError("Not enough QueuePoints!");
            return;
        }

        int cost = queueBaseCost * (queueLevel + 1);

        if (economyManager.currentCash < cost)
        {
            GameNotification.Show("Not enough money to upgrade!");
            return;
        }

        if (!queueManager.SetActiveCapacity(newCapacity))
        {
            return;
        }

        if (!economyManager.TrySpendCash(cost))
        {
            // Restore capacity if payment cannot be completed.
            queueManager.SetActiveCapacity(newCapacity - 1);
            return;
        }

        queueLevel++;

        GameNotification.Show(
            "Queue upgraded! Max capacity: " +
            queueManager.activeCapacity
        );

        Debug.Log(
            "Queue Level: " + queueLevel +
            " | Capacity: " + queueManager.activeCapacity
        );
    }

    public void RestoreUpgradeLevels(
        int savedSpeedLevel,
        int savedRestockLevel,
        int savedQueueLevel)
    {
        if (playerMovement == null ||
            restockManager == null ||
            queueManager == null)
        {
            Debug.LogError("Cannot restore upgrades: missing references!");
            return;
        }

        speedLevel = Mathf.Clamp(savedSpeedLevel, 0, maxLevel);
        restockLevel = Mathf.Clamp(savedRestockLevel, 0, maxLevel);
        queueLevel = Mathf.Clamp(savedQueueLevel, 0, maxQueueLevel);

        playerMovement.moveSpeed =
            baseMoveSpeed + speedLevel;

        restockManager.restockAmount =
            baseRestockAmount + restockLevel * 2;

        int restoredCapacity = baseQueueCapacity + queueLevel;

        queueManager.SetActiveCapacity(restoredCapacity);

        Debug.Log(
            "Upgrades restored | Speed: " + speedLevel +
            " | Restock: " + restockLevel +
            " | Queue: " + queueLevel
        );
    }
}
