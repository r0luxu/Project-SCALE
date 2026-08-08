using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float baseJumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.25f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    private Rigidbody rb;
    private PlayerInputActions input;

    private Vector2 moveInput;

    private bool jumpPressed;
    private bool isGrounded;
    private bool jumping;

    private readonly int SpeedHash = Animator.StringToHash("Speed");
    private readonly int GroundedHash = Animator.StringToHash("Grounded");
    private readonly int JumpHash = Animator.StringToHash("Jump");

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        input = new PlayerInputActions();
    }

    void OnEnable()
    {
        input.Enable();

        input.Player.Move.performed += ctx =>
            moveInput = ctx.ReadValue<Vector2>();

        input.Player.Move.canceled += ctx =>
            moveInput = Vector2.zero;

        input.Player.Jump.performed += ctx =>
            jumpPressed = true;
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundRadius);

        animator.SetBool(GroundedHash, isGrounded);

        animator.SetFloat(
            SpeedHash,
            moveInput.magnitude,
            0.1f,
            Time.deltaTime);

        if (jumpPressed && isGrounded && !jumping)
        {
            jumpPressed = false;
            jumping = true;

            animator.SetTrigger(JumpHash);
        }

        if (jumping && isGrounded && rb.linearVelocity.y <= 0.05f)
        {
            jumping = false;
        }
    }

        //-------------------------------------------------
    // Animation Event
    //-------------------------------------------------

    public void TakeOff()
    {
        float currentScale = transform.localScale.x;

        float jumpForce =
            baseJumpForce /
            Mathf.Sqrt(currentScale);

        rb.AddForce(
            Vector3.up * jumpForce,
            ForceMode.Impulse);
    }

    //-------------------------------------------------
    // Animation Event
    //-------------------------------------------------

    public void FootImpact()
    {
        // Camera shake / particles / sound later.
    }

    void FixedUpdate()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 move =
            (forward * moveInput.y +
             right * moveInput.x).normalized;

        Vector3 targetVelocity = move * moveSpeed;

        Vector3 velocity = rb.linearVelocity;

        Vector3 velocityChange =
            targetVelocity -
            new Vector3(
                velocity.x,
                0f,
                velocity.z);

        rb.AddForce(
            velocityChange,
            ForceMode.VelocityChange);

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(move);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime));
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundRadius);
    }
}