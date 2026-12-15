
using UnityEngine;

public class CafeSeatingManager : MonoBehaviour
{
    [Header("Eight Seat Points")]
    public Transform[] seatPoints = new Transform[8];

    [Header("Eight Approach Points")]
    public Transform[] approachPoints = new Transform[8];

    [Header("Exit")]
    public Transform exitPoint;

    private bool[] occupied = new bool[8];

    public int ReserveAvailableSeat()
    {
        int count = Mathf.Min(
            8,
            Mathf.Min(seatPoints.Length, approachPoints.Length)
        );

        if (count == 0)
        {
            return -1;
        }

        // Start at a random seat to distribute customers.
        int start = Random.Range(0, count);

        for (int i = 0; i < count; i++)
        {
            int index = (start + i) % count;

            if (!occupied[index] &&
                seatPoints[index] != null &&
                approachPoints[index] != null)
            {
                occupied[index] = true;

                Debug.Log(
                    "Reserved seat: " + (index + 1)
                );

                return index;
            }
        }

        return -1;
    }

    public void ReleaseSeat(int index)
    {
        if (index < 0 || index >= occupied.Length)
        {
            return;
        }

        occupied[index] = false;

        Debug.Log(
            "Seat released: " + (index + 1)
        );
    }

    public int GetOccupiedCount()
    {
        int count = 0;

        foreach (bool isOccupied in occupied)
        {
            if (isOccupied)
            {
                count++;
            }
        }

        return count;
    }
}
