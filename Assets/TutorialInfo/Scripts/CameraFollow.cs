
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Target")]
    public Transform target;

    [Header("Camera Angle And Distance")]
    public Vector3 offset = new Vector3(6f, 9f, -10f);
    public float lookHeight = 0.7f;

    [Header("Smooth Movement")]
    [Min(0.01f)]
    public float smoothTime = 0.25f;

    private Vector3 currentVelocity;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollow: Target is missing!");
            enabled = false;
            return;
        }

        // Snap camera to its initial position.
        transform.position = target.position + offset;

        UpdateCameraRotation();
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;

        // Smoothly follow Player.
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );

        // Keep the viewing angle fixed.
        UpdateCameraRotation();
    }

    private void UpdateCameraRotation()
    {
        Vector3 viewDirection = new Vector3(
            -offset.x,
            lookHeight - offset.y,
            -offset.z
        );

        if (viewDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(
                viewDirection,
                Vector3.up
            );
        }
    }
}
