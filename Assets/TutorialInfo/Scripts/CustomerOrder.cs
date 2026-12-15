
using UnityEngine;

public class CustomerOrder : MonoBehaviour
{
    public enum DrinkType
    {
        BlackCoffee,
        MilkCoffee,
        Tea
    }

    public DrinkType selectedDrink;
    public int orderPrice;

    private bool hasOrdered = false;

    public void GenerateOrder()
    {
        if (hasOrdered)
        {
            return;
        }

        int randomDrink = Random.Range(0, 3);

        selectedDrink = (DrinkType)randomDrink;

        switch (selectedDrink)
        {
            case DrinkType.BlackCoffee:
                orderPrice = 20000;
                break;

            case DrinkType.MilkCoffee:
                orderPrice = 25000;
                break;

            case DrinkType.Tea:
                orderPrice = 15000;
                break;
        }

        hasOrdered = true;

        Debug.Log(
            gameObject.name +
            " ordered " +
            GetDrinkName() +
            " - Price: " +
            orderPrice + " VND"
        );
    }

    public string GetDrinkName()
    {
        switch (selectedDrink)
        {
            case DrinkType.BlackCoffee:
                return "Black Coffee";

            case DrinkType.MilkCoffee:
                return "Milk Coffee";

            case DrinkType.Tea:
                return "Tea";

            default:
                return "Unknown";
        }
    }
}
