
using System.Collections;
using UnityEngine;

public class CustomerAfterService : MonoBehaviour
{
    [Header("Behavior Settings")]
    [Range(0f, 1f)]
    public float leaveImmediatelyChance = 0.30f;

    public float sittingDuration = 5f;
    public float arrivalDistance = 0.25f;
    public float maxTravelTime = 20f;

    [Header("Animation")]
    public Animator animator;
    public Transform visualModel;
    public float seatedYawOffset = 0f;

    private CustomerMovement customerMovement;
    private CafeSeatingManager seatingManager;

    private int reservedSeat = -1;
    private bool serviceCompleted = false;

    void Awake()
    {
        customerMovement = GetComponent<CustomerMovement>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }

        if (visualModel == null)
        {
            CharacterVisualAnimator visual =
                GetComponent<CharacterVisualAnimator>();

            if (visual != null)
            {
                visualModel = visual.visualModel;
            }
        }
    }

    public void BeginAfterService()
    {
        // Prevent processing a customer twice.
        if (serviceCompleted)
        {
            return;
        }

        serviceCompleted = true;

        seatingManager =
            FindFirstObjectByType<CafeSeatingManager>();

        if (seatingManager == null ||
            seatingManager.exitPoint == null ||
            customerMovement == null)
        {
            Debug.LogError(
                "CustomerAfterService missing references!"
            );

            Destroy(gameObject);
            return;
        }

        bool wantsToSit =
            Random.value >= leaveImmediatelyChance;

        if (wantsToSit)
        {
            reservedSeat =
                seatingManager.ReserveAvailableSeat();
        }

        // If no seat is available, leave directly.
        StartCoroutine(AfterServiceRoutine());
    }

    private IEnumerator AfterServiceRoutine()
    {
        if (reservedSeat >= 0)
        {
            Transform approachPoint =
                seatingManager.approachPoints[reservedSeat];

            Transform seatPoint =
                seatingManager.seatPoints[reservedSeat];

            // Walk toward the chair.
            yield return WalkTo(approachPoint);
            yield return WalkTo(seatPoint);

            bool reachedSeat =
                seatPoint != null &&
                Vector3.Distance(
                    transform.position,
                    seatPoint.position
                ) <= arrivalDistance + 0.15f;

            if (reachedSeat)
            {
                // Face the direction defined by SeatPoint.
                if (visualModel != null)
                {
                    visualModel.rotation =
                        seatPoint.rotation *
                        Quaternion.Euler(
                            0f,
                            seatedYawOffset,
                            0f
                        );
                }

                if (animator != null)
                {
                    animator.SetBool("IsSitting", true);
                }

                Debug.Log(gameObject.name + " is sitting.");

                // Stay seated for five seconds.
                yield return new WaitForSeconds(sittingDuration);

                if (animator != null)
                {
                    animator.SetBool("IsSitting", false);
                }

                // Let the stand-up transition play.
                yield return new WaitForSeconds(0.35f);
            }

            ReleaseReservedSeat();
        }

        // Leave the cafe.
        yield return WalkTo(seatingManager.exitPoint);

        Debug.Log(gameObject.name + " has left the cafe.");

        // Remove the customer from the scene.
        Destroy(gameObject);
    }

    private IEnumerator WalkTo(Transform destination)
    {
        if (destination == null ||
            customerMovement == null)
        {
            yield break;
        }

        customerMovement.SetTarget(destination);

        float elapsed = 0f;

        while (destination != null &&
               Vector3.Distance(
                   transform.position,
                   destination.position
               ) > arrivalDistance &&
               elapsed < maxTravelTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        customerMovement.SetTarget(null);

        if (elapsed >= maxTravelTime)
        {
            Debug.LogWarning(
                gameObject.name +
                " could not reach " +
                destination.name
            );
        }
    }

    private void ReleaseReservedSeat()
    {
        if (reservedSeat >= 0 &&
            seatingManager != null)
        {
            seatingManager.ReleaseSeat(reservedSeat);
            reservedSeat = -1;
        }
    }

    void OnDisable()
    {
        ReleaseReservedSeat();
    }

    void OnDestroy()
    {
        ReleaseReservedSeat();
    }
}
