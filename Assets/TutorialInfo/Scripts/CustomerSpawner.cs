
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab;
    public Transform spawnPoint;
    public QueueManager queueManager;

    [Header("Automatic Spawning")]
    public bool autoSpawn = true;
    public float spawnInterval = 6f;
    [Header("NPC Limit")]
    public int maxNpcInScene = 8;
    private float spawnTimer = 0f;
    private int customerNumber = 4;

    void Update()
    {
        // Manual spawning for testing.
        if (Input.GetKeyDown(KeyCode.N))
        {
            SpawnCustomer();
        }

        // Automatic spawning.
        if (!autoSpawn)
        {
            return;
        }

        if (spawnInterval <= 0f)
        {
            return;
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            if (queueManager != null && queueManager.HasSpace())
            {
                SpawnCustomer();
            }
        }
    }

    public void SpawnCustomer()
    {
        int npcCount =
            FindObjectsByType<CustomerMovement>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            ).Length;

        if (npcCount >= maxNpcInScene)
        {
            Debug.Log(
                "NPC limit reached: " +
                npcCount + "/" + maxNpcInScene
            );

            return;
        }

        if (BusinessDayManager.Instance != null && !BusinessDayManager.Instance.IsBusinessOpen)
        {
            return;
        }

        if (customerPrefab == null ||
            spawnPoint == null ||
            queueManager == null)
        {
            Debug.LogError("CustomerSpawner is not configured!");
            return;
        }

        if (!queueManager.HasSpace())
        {
            Debug.Log("Cannot spawn: Queue is full!");
            return;
        }

        GameObject newCustomer = Instantiate(
            customerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        newCustomer.name = "Customer_" +
            customerNumber.ToString("D2");

        customerNumber++;

        CustomerMovement movement =
            newCustomer.GetComponent<CustomerMovement>();

        if (movement == null)
        {
            Debug.LogError("Customer prefab has no CustomerMovement!");
            Destroy(newCustomer);
            return;
        }

        movement.SetTarget(null);
        queueManager.RegisterCustomer(movement);

        Debug.Log(newCustomer.name + " spawned successfully!");
    }
}
