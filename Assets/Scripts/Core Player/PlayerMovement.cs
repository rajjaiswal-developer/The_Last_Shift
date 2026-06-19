using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float crouchSpeed = 2.5f;
    public float gravity = -9.81f;
    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isRunning = false;
    private bool isCrouching = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.height = normalHeight;
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Sprint
        isRunning = Input.GetKey(KeyCode.LeftShift);

        // Crouch
        if(Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
            controller.height = isCrouching ? crouchHeight : normalHeight;
        }

        float speed = isCrouching ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);

        controller.Move(move * speed * Time.deltaTime);

        // Gravity
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
