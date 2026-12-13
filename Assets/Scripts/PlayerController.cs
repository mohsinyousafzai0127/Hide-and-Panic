using UnityEngine;

// Moves the player with WASD, relative to where the camera is looking.
// Uses a CharacterController (simpler than a Rigidbody, no physics conflicts).
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 5.5f;
    [SerializeField] private float turnSpeed = 12f;      // how fast the player turns to face movement
    [SerializeField] private float gravity = -20f;
    [SerializeField] private Transform cameraTransform;  // drag Main Camera here
    [SerializeField] private Animator animator;          // optional, assigned later in Phase 4

    // Other scripts (disguise, seeker) read these
    public bool IsMoving { get; private set; }
    public bool IsSprinting { get; private set; }

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1. Read input (-1 to 1 on each axis)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0f, v).normalized;

        // 2. Camera-relative directions, flattened so we don't move up or down
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * input.z + camRight * input.x;

        // 3. Pick speed
        IsMoving = moveDir.sqrMagnitude > 0.01f;
        IsSprinting = IsMoving && Input.GetKey(KeyCode.LeftShift);
        float speed = IsSprinting ? sprintSpeed : walkSpeed;

        // 4. Turn smoothly to face the movement direction
        if (IsMoving)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        // 5. Gravity keeps the player on the floor
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        // 6. Move
        Vector3 velocity = moveDir * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // 7. Tell the Animator our speed (used in Phase 4)
        if (animator != null)
            animator.SetFloat("Speed", IsMoving ? speed : 0f);
    }
}