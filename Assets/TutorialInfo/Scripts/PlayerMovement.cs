
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;

    [Header("Mobile Controls")]
    public VirtualJoystick joystick;

    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (controller == null)
        {
            return;
        }

        // Keyboard input for PC testing.
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector2 movementInput = new Vector2(x, z);

        // Use joystick when it is being moved.
        if (joystick != null &&
            joystick.Direction.sqrMagnitude > 0.001f)
        {
            movementInput = joystick.Direction;
        }


        Vector3 move;

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            // Get the camera's forward and right directions.
            Vector3 cameraForward = mainCamera.transform.forward;
            Vector3 cameraRight = mainCamera.transform.right;

            // Ignore vertical direction.
            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            // Move relative to the camera.
            move =
                cameraRight * movementInput.x +
                cameraForward * movementInput.y;
        }
        else
        {
            // Fallback if Main Camera is missing.
            move = new Vector3(
                movementInput.x,
                0f,
                movementInput.y
            );
        }

        move = Vector3.ClampMagnitude(move, 1f);


        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
