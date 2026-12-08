using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDashController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 14f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 22f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float dashCooldown = 0.85f;

    [Header("Ground Check")]
    [Tooltip("Layers the player can stand on and jump from.")]
    [SerializeField] private LayerMask groundLayers = ~0;

    private Rigidbody2D rb;
    private ContactFilter2D groundFilter;
    private float moveInput;
    private float facing = 1f;
    private float dashTimer;
    private float cooldownTimer;
    private float defaultGravity;
    private bool isDashing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;

        // Only count contacts whose surface normal points up (floors, not walls or ceilings).
        groundFilter = new ContactFilter2D();
        groundFilter.SetLayerMask(groundLayers);
        groundFilter.SetNormalAngle(45f, 135f);
    }

    private void OnDisable()
    {
        // Don't leave the player floating if the script is turned off mid-dash.
        isDashing = false;
        if (rb != null)
        {
            rb.gravityScale = defaultGravity;
        }
    }

    private bool IsGrounded() => rb.IsTouching(groundFilter);

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0f)
        {
            facing = Mathf.Sign(moveInput);
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && cooldownTimer <= 0f && !isDashing)
        {
            StartDash();
        }

        if (Input.GetButtonDown("Jump") && IsGrounded() && !isDashing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
                rb.gravityScale = defaultGravity;
            }
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;

        // Dash in the input direction, or the last direction the player moved.
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facing * dashSpeed, 0f);
    }
}
