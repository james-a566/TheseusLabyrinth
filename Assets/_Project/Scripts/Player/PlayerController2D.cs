using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float accel = 60f;
    [SerializeField] private float decel = 70f;

    [Header("Jump")]
    [SerializeField] private float jumpVelocity = 12f;
    [SerializeField] private float coyoteTime = 0.08f;
    [SerializeField] private float jumpBuffer = 0.10f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody2D rb;

    private Vector2 moveInput;
    private float coyoteTimer;
    private float jumpBufferTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Ground state
        bool grounded = IsGrounded();
        if (grounded) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;

        // Jump buffer timer
        if (jumpBufferTimer > 0) jumpBufferTimer -= Time.deltaTime;

        // Attempt jump if buffered + coyote available
        if (jumpBufferTimer > 0 && coyoteTimer > 0)
        {
            JumpNow();
            jumpBufferTimer = 0;
            coyoteTimer = 0;
        }
    }

    private void FixedUpdate()
    {
        // Smooth horizontal movement
        float target = moveInput.x * moveSpeed;
        float vx = rb.linearVelocity.x;

        float rate = (Mathf.Abs(target) > 0.01f) ? accel : decel;
        float newVx = Mathf.MoveTowards(vx, target, rate * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector2(newVx, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        if (groundCheck == null)
            return false;

        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask) != null;
    }

    private void JumpNow()
    {
        var v = rb.linearVelocity;
        v.y = jumpVelocity;
        rb.linearVelocity = v;
    }

    // ----- Input System (Invoke Unity Events) -----
    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        jumpBufferTimer = jumpBuffer;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
#endif
}
