
using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public Transform targetPoint;
    public float moveSpeed = 2f;

    private bool hasArrived = false;

    public void SetTarget(Transform newTarget)
    {
        targetPoint = newTarget;
        hasArrived = false;
    }

    void Update()
    {
        if (targetPoint == null || hasArrived)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(
            targetPoint.position.x,
            transform.position.y,
            targetPoint.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        float distance = Vector3.Distance(
            transform.position,
            targetPosition
        );

        if (distance < 0.05f)
        {
            hasArrived = true;

            Debug.Log(gameObject.name + " has arrived at the queue!");
        }
    }
}

