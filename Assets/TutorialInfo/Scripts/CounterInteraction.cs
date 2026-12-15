
using UnityEngine;

public class CounterInteraction : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Collider counterCollider;

    [Header("Interaction Settings")]
    public float interactionDistance = 2f;

    public bool CanInteract()
    {
        if (player == null || counterCollider == null)
        {
            Debug.LogError(
                "CounterInteraction is not configured!"
            );

            return false;
        }

        Vector3 closestPoint = counterCollider.ClosestPoint(
            player.position
        );

        float distance = Vector3.Distance(
            player.position,
            closestPoint
        );

        if (distance <= interactionDistance)
        {
            return true;
        }

        return false;
    }
}
