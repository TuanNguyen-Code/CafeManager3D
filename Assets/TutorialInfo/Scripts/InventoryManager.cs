
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Starting Ingredients")]
    public int coffeeBeans = 20;
    public int milk = 10;
    public int teaLeaves = 10;

    [Header("Cost Per Unit")]
    public int coffeeCost = 3000;
    public int milkCost = 4000;
    public int teaCost = 2000;

    public bool TryConsumeIngredients(
        CustomerOrder.DrinkType drink,
        out int ingredientCost)
    {
        int requiredCoffee = 0;
        int requiredMilk = 0;
        int requiredTea = 0;

        ingredientCost = 0;

        switch (drink)
        {
            case CustomerOrder.DrinkType.BlackCoffee:
                requiredCoffee = 2;
                break;

            case CustomerOrder.DrinkType.MilkCoffee:
                requiredCoffee = 2;
                requiredMilk = 1;
                break;

            case CustomerOrder.DrinkType.Tea:
                requiredTea = 1;
                break;

            default:
                Debug.LogError("Unknown drink type!");
                return false;
        }

        if (coffeeBeans < requiredCoffee ||
            milk < requiredMilk ||
            teaLeaves < requiredTea)
        {
            Debug.LogWarning(
                "Not enough ingredients for " + drink
            );

            ShowInventory();
            return false;
        }

        coffeeBeans -= requiredCoffee;
        milk -= requiredMilk;
        teaLeaves -= requiredTea;

        ingredientCost =
            requiredCoffee * coffeeCost +
            requiredMilk * milkCost +
            requiredTea * teaCost;

        Debug.Log(
            "Prepared " + drink +
            " | Ingredient cost: " +
            ingredientCost + " VND"
        );

        ShowInventory();
        return true;
    }

    public void ShowInventory()
    {
        Debug.Log(
            "Inventory | Coffee: " + coffeeBeans +
            " | Milk: " + milk +
            " | Tea: " + teaLeaves
        );
    }


    public void AddCoffee(int amount)
    {
        if (amount <= 0) return;

        coffeeBeans += amount;
        ShowInventory();
    }

    public void AddMilk(int amount)
    {
        if (amount <= 0) return;

        milk += amount;
        ShowInventory();
    }

    public void AddTea(int amount)
    {
        if (amount <= 0) return;

        teaLeaves += amount;
        ShowInventory();
    }

}
