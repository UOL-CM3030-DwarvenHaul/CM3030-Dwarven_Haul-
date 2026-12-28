using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Horizontal Movement")]
    [SerializeField] float maxSpeed = 6f;

    [Tooltip("units/s² when pressing a direction on the ground")]
    [SerializeField] float groundAcceleration = 60f;

    [Tooltip("units/s² when no input on the ground")]
    [SerializeField] float groundDeceleration = 80f;

    [Tooltip("units/s² in the air (kept low so rope swings aren't killed)")]
    [SerializeField] float airAcceleration = 15f;

    [Header("Jumping")]
    [Tooltip("world units, default is 2.5 tiles")]
    [SerializeField] float jumpHeight = 2.5f;

    [Tooltip("seconds after leaving ground you can still jump")]
    [SerializeField] float coyoteTime = 0.1f;

    [Tooltip("seconds a jump press is remembered before landing")]
    [SerializeField] float jumpBufferTime = 0.1f;

    [Tooltip("fraction of upward speed kept when jump is released early (1 = no cut)")]
    [SerializeField, Range(0f, 1f)] float jumpCutMultiplier = 0.5f;

    [Header("Ground Check")]
    [Tooltip("use Normal Angle 45-135 (floors only), layer mask off allows jumping off dwarf head")]
    [SerializeField] ContactFilter2D groundFilter;

    float movementDirection;
    float lastGroundedTime = float.NegativeInfinity;
    float lastJumpPressedTime = float.NegativeInfinity;
    bool isGrounded;
    bool isJumping;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Order matters: ground state, then jump, then horizontal movement
        CheckGround();
        TryJump();
        ApplyHorizontalMovement();
    }

    void CheckGround()
    {
        isGrounded = rb.IsTouching(groundFilter);
        if (isGrounded)
        {
            lastGroundedTime = Time.time;
        }

        // Once we stop rising, the jump is over (jump cut no longer applies)
        if (rb.linearVelocityY <= 0f)
        {
            isJumping = false;
        }
    }

    void TryJump()
    {
        bool jumpBuffered = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool recentlyGrounded = Time.time - lastGroundedTime <= coyoteTime;
        if (!jumpBuffered || !recentlyGrounded) return;

        // v = sqrt(2 * g * h) gives about jumpHeight, regardless of current fall speed, rope can still lower the jump
        float gravity = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;
        rb.linearVelocityY = Mathf.Sqrt(2f * gravity * jumpHeight);
        isJumping = true;

        lastJumpPressedTime = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
    }

    void ApplyHorizontalMovement()
    {
        float currentSpeed = rb.linearVelocityX;
        float targetSpeed = movementDirection * maxSpeed;
        float acceleration;

        if (isGrounded)
        {
            acceleration = (movementDirection != 0f) ? groundAcceleration : groundDeceleration;
        }
        else
        {
            // No input in the air: leave momentum alone (rope swings, knockback)
            if (movementDirection == 0f) return;

            // Already faster than maxSpeed in the input direction: don't brake the swing
            bool sameDirection = Mathf.Sign(currentSpeed) == Mathf.Sign(movementDirection);
            if (sameDirection && Mathf.Abs(currentSpeed) > maxSpeed) return;

            acceleration = airAcceleration;
        }

        // Move towards target speed, capped by acceleration * time step (no overshoot)
        float newSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        // Impulse = mass * change in velocity, so it feels the same at any mass
        // and other forces (rope, gravity) still act on the body
        rb.AddForceX((newSpeed - currentSpeed) * rb.mass, ForceMode2D.Impulse);
    }

    void OnMove(InputValue value)
    {
        movementDirection = value.Get<float>();
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            // Only remember the press; the jump happens in FixedUpdate
            lastJumpPressedTime = Time.time;
        }
        else if (isJumping && rb.linearVelocityY > 0f)
        {
            // Released early: cut the jump short
            // (Jump action needs Press > "Press And Release" in PlayerInputActions, otherwise this never runs)
            rb.linearVelocityY *= jumpCutMultiplier;
            isJumping = false;
        }
    }

    void OnInteract(InputValue value)
    {
        // TODO: pick up / drop / throw objects (hold longer to throw further)
        // TODO: reel player in, anchor yourself on ground
    }
}
