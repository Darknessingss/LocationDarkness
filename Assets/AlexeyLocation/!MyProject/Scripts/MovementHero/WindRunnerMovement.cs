using UnityEngine;
using UnityEngine.InputSystem;

public class WindRunnerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float minJumpDistance = 0.01f;
    [SerializeField] private float maxJumpDistance = 0.65f;
    [SerializeField] private LayerMask groundMask;

    [Header("Animator")]
    [SerializeField] private Animator animator;

    [SerializeField] private Rigidbody rigidbodyComponent;
    private PlayerControls controls;
    private Vector2 moveInput;
    private bool isSprinting;
    private bool isGrounded;
    private bool jumpPressed;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    void Awake()
    {
        controls = new PlayerControls();

        controls.Player.Move.performed += context => moveInput = context.ReadValue<Vector2>();
        controls.Player.Move.canceled += context => moveInput = Vector2.zero;

        controls.Player.Sprint.performed += context => isSprinting = true;
        controls.Player.Sprint.canceled += context => isSprinting = false;

        controls.Player.Jump.performed += context => jumpPressed = true;
        controls.Player.Jump.canceled += context => jumpPressed = false;
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();

    void FixedUpdate()
    {
        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, out RaycastHit hit, maxJumpDistance, groundMask)
                     && hit.distance >= minJumpDistance;

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        float targetSpeed = 0f;
        float animationSpeed = 0f;
        Vector3 moveDirection = Vector3.zero;

        if (isMoving)
        {
            moveDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
            targetSpeed = isSprinting ? runSpeed : walkSpeed;
            animationSpeed = targetSpeed / runSpeed;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rigidbodyComponent.MoveRotation(Quaternion.Slerp(rigidbodyComponent.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        Vector3 currentVelocity = rigidbodyComponent.linearVelocity;
        currentVelocity.x = moveDirection.x * targetSpeed;
        currentVelocity.z = moveDirection.z * targetSpeed;
        rigidbodyComponent.linearVelocity = currentVelocity;

        animator.SetFloat(SpeedHash, animationSpeed, 0.1f, Time.fixedDeltaTime);
        animator.SetBool(IsGroundedHash, isGrounded);

        if (jumpPressed && isGrounded)
        {
            rigidbodyComponent.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger(JumpHash);
            jumpPressed = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * maxJumpDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * minJumpDistance);
    }
}