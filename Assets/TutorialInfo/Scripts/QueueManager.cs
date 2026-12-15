
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class QueueManager : MonoBehaviour
{
    public EconomyManager economyManager;
    public InventoryManager inventoryManager;
    public Transform[] queuePoints;
    [Header("Queue Capacity")]
    [Min(1)]
    public int activeCapacity = 3;
    public CustomerMovement[] startingCustomers;

    [Header("Service Position Check")]
    public float serviceArrivalDistance = 0.25f;

    private List<CustomerMovement> waitingCustomers =
        new List<CustomerMovement>();

    public bool HasSpace()
    {
        int capacity = Mathf.Clamp(
            activeCapacity,
            0,
            queuePoints.Length
        );

        return waitingCustomers.Count < capacity;
    }

    public bool SetActiveCapacity(int newCapacity)
    {
        if (newCapacity < waitingCustomers.Count ||
            newCapacity < 1 ||
            newCapacity > queuePoints.Length)
        {
            Debug.LogWarning("Invalid queue capacity!");
            return false;
        }

        for (int i = 0; i < newCapacity; i++)
        {
            if (queuePoints[i] == null)
            {
                Debug.LogError("Queue point is missing!");
                return false;
            }
        }

        activeCapacity = newCapacity;

        Debug.Log(
            "Queue capacity upgraded to " + activeCapacity
        );

        return true;
    }

    void Start()
    {
        foreach (CustomerMovement customer in startingCustomers)
        {
            RegisterCustomer(customer);
        }
    }

    public void RegisterCustomer(CustomerMovement customer)
    {
        if (customer == null)
        {
            return;
        }

        if (waitingCustomers.Contains(customer))
        {
            return;
        }

        if (!HasSpace())
        {
            Debug.LogWarning("Queue is full!");
            return;
        }

        int queueIndex = waitingCustomers.Count;

        if (queuePoints[queueIndex] == null)
        {
            Debug.LogError("Queue point is missing!");
            return;
        }

        waitingCustomers.Add(customer);


        CustomerOrder order =
            customer.GetComponent<CustomerOrder>();

        if (order == null)
        {
            order = customer.gameObject.AddComponent<CustomerOrder>();
        }

        order.GenerateOrder();
    

        customer.SetTarget(queuePoints[queueIndex]);

        Debug.Log(
            customer.gameObject.name +
            " joined the queue at position " +
            (queueIndex + 1)
        );
    }

    public void TryServeOrder(CustomerOrder.DrinkType preparedDrink)
    {
        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return;
        }

            if (waitingCustomers.Count == 0)
        {
            Debug.Log("Cannot serve: Queue is empty!");
            return;
        }

        if (waitingCustomers.Count == 0)
        {
            GameNotification.Show(
                "Chua co khach trong hang!"
            );
            return;
        }

        if (!IsFirstCustomerAtServicePoint())
        {
            Debug.Log(
                "First customer has not reached QueuePoint_01!"
            );

            GameNotification.Show(
                "Customer is not in position!"
            );

            return;
        }

        CustomerMovement firstCustomer = waitingCustomers[0];

        CustomerOrder order =
            firstCustomer.GetComponent<CustomerOrder>();

        if (order == null)
        {
            Debug.LogError("Customer has no order!");
            return;
        }


        if (order.selectedDrink == preparedDrink)
        {
            if (economyManager == null ||
                inventoryManager == null)
            {
                Debug.LogError(
                    "EconomyManager or InventoryManager is missing!"
                );
                return;
            }

            int ingredientCost;

            bool success = inventoryManager.TryConsumeIngredients(
                preparedDrink,
                out ingredientCost
            );

            if (!success)
            {
                Debug.Log(
                    "Cannot serve: Not enough ingredients!"
                );

                GameNotification.Show(
                    "Cannot serve: Not enough ingredients!"
                );

                return;
            }

            Debug.Log(
                "Correct drink! Served " +
                firstCustomer.gameObject.name +
                " - " + order.GetDrinkName()
            );

            economyManager.AddIngredientCost(ingredientCost);
            economyManager.AddRevenue(order.orderPrice);

            GameNotification.Show(
                "Success! +" + order.orderPrice + " VND"
            );

            ServeFirstCustomer();
        }

        else
        {
            Debug.Log(
                "Wrong drink! " +
                firstCustomer.gameObject.name +
                " wants " + order.GetDrinkName()
            );
            GameNotification.Show(
                "Wrong drink! " +
                firstCustomer.gameObject.name +
                " wants " + order.GetDrinkName()
            );
        }
    }

    public CustomerOrder GetFirstCustomerOrder()
    {
        if (waitingCustomers.Count == 0)
        {
            return null;
        }

        CustomerMovement firstCustomer = waitingCustomers[0];

        return firstCustomer.GetComponent<CustomerOrder>();
    }

    public void ServeFirstCustomer()
    {
        if (waitingCustomers.Count == 0)
        {
            Debug.Log("Queue is empty!");
            return;
        }

        CustomerMovement firstCustomer = waitingCustomers[0];

        waitingCustomers.RemoveAt(0);

        Debug.Log(
            firstCustomer.gameObject.name +
            " has been served!"
        );

        CustomerAfterService afterService =
            firstCustomer.GetComponent<CustomerAfterService>();

        if (afterService != null)
        {
            afterService.BeginAfterService();
        }
        else
        {
            Debug.LogError(
                "CustomerAfterService missing on " +
                firstCustomer.name
            );

            Destroy(firstCustomer.gameObject);
        }

        UpdateQueuePositions();
    }

    private void UpdateQueuePositions()
    {
        for (int i = 0; i < waitingCustomers.Count; i++)
        {
            waitingCustomers[i].SetTarget(queuePoints[i]);

            Debug.Log(
                waitingCustomers[i].gameObject.name +
                " moves to position " +
                (i + 1)
            );
        }
    }

    public bool IsFirstCustomerAtServicePoint()
    {
        // Check whether a customer is waiting.
        if (waitingCustomers.Count == 0)
        {
            return false;
        }

        // Check the first queue position.
        if (queuePoints == null ||
            queuePoints.Length == 0 ||
            queuePoints[0] == null)
        {
            return false;
        }

        CustomerMovement firstCustomer = waitingCustomers[0];

        if (firstCustomer == null)
        {
            return false;
        }

        // Measure horizontal distance to QueuePoint_01.
        Vector3 customerPosition =
            firstCustomer.transform.position;

        Vector3 servicePosition =
            queuePoints[0].position;

        customerPosition.y = 0f;
        servicePosition.y = 0f;

        float distance = Vector3.Distance(
            customerPosition,
            servicePosition
        );

        return distance <= serviceArrivalDistance;
    }

}
