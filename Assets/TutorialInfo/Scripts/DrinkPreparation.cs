
using UnityEngine;

public class DrinkPreparation : MonoBehaviour
{
    public QueueManager queueManager;
    public CounterInteraction counterInteraction;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            PrepareBlackCoffee();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            PrepareMilkCoffee();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            PrepareTea();
        }
    }

    public void PrepareBlackCoffee()
    {
        PrepareDrink(CustomerOrder.DrinkType.BlackCoffee);
    }

    public void PrepareMilkCoffee()
    {
        PrepareDrink(CustomerOrder.DrinkType.MilkCoffee);
    }

    public void PrepareTea()
    {
        PrepareDrink(CustomerOrder.DrinkType.Tea);
    }

    private void PrepareDrink(CustomerOrder.DrinkType drink)
    {
        if (queueManager == null ||
            counterInteraction == null)
        {
            Debug.LogError(
                "DrinkPreparation is not configured!"
            );
            return;
        }


        if (!counterInteraction.CanInteract())
        {
            Debug.Log(
                "Too far from counter! Move closer to prepare drinks."
            );

            GameNotification.Show(
                "Too far from counter! Move closer to prepare drinks."
            );

            return;
        }


        Debug.Log("Preparing: " + drink);

        queueManager.TryServeOrder(drink);
    }
}
