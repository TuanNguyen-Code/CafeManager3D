
using UnityEngine;

public class CharacterVisualAnimator : MonoBehaviour
{
    [Header("Visual References")]
    public Transform visualModel;
    public Animator animator;

    [Header("Rotation Settings")]
    public float rotationSpeed = 10f;
    public float modelYawOffset = 0f;

    private Vector3 previousPosition;

    void OnEnable()
    {
        previousPosition = transform.position;
    }

    void LateUpdate()
    {
        Vector3 movement =
            transform.position - previousPosition;

        previousPosition = transform.position;

        // Ignore vertical movement and gravity.
        movement.y = 0f;

        float speed = movement.magnitude /
            Mathf.Max(Time.deltaTime, 0.0001f);

        // Update Idle / Walk animation.
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                speed,
                0.1f,
                Time.deltaTime
            );
        }

        // Rotate only the visual model.
        if (visualModel != null &&
            speed > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(
                    movement.normalized,
                    Vector3.up
                ) *
                Quaternion.Euler(
                    0f,
                    modelYawOffset,
                    0f
                );

            visualModel.rotation = Quaternion.Slerp(
                visualModel.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}
