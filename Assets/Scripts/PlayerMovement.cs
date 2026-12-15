using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private int maxJumps = 2;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private bool jumpRequested;
    private bool wasGrounded;
    private int jumpsRemaining;
    private float knockbackControlTimer;
    public float FacingDirection { get; private set; } = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) { horizontalInput = 0f; jumpRequested = false; return; }
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
        if (horizontalInput != 0f)
        {
            FacingDirection = Mathf.Sign(horizontalInput);
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = FacingDirection < 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        Collider2D groundCollider = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
        bool isGrounded = groundCollider != null;

        // 공중에서 발판에 착지한 순간에만 점프 횟수를 회복한다.
        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }

        bool controlsLocked = knockbackControlTimer > 0f;
        if (controlsLocked)
        {
            knockbackControlTimer -= Time.fixedDeltaTime;
        }
        else
        {
            MovingPlatform movingPlatform = groundCollider != null
                ? groundCollider.GetComponent<MovingPlatform>()
                : null;
            float platformSpeed = movingPlatform != null && rb.linearVelocity.y <= 0.1f
                ? movingPlatform.SurfaceVelocity.x
                : 0f;
            rb.linearVelocity = new Vector2(
                horizontalInput * moveSpeed + platformSpeed,
                rb.linearVelocity.y
            );
        }

        if (jumpRequested && jumpsRemaining > 0 && !controlsLocked)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            GameAudio.Play(GameSound.Jump);
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("Grounded", isGrounded && rb.linearVelocity.y <= 0.1f);
            animator.SetBool(
                "DoubleJumpFalling",
                !isGrounded && jumpsRemaining == 0 && rb.linearVelocity.y < -0.1f
            );
        }

        jumpRequested = false;
        wasGrounded = isGrounded;
    }

    public void ResetJumpState()
    {
        jumpsRemaining = maxJumps;
        knockbackControlTimer = 0f;
        wasGrounded = false;
        jumpRequested = false;
        horizontalInput = 0f;
    }

    public void ApplyKnockback(Vector2 velocity, float controlLockDuration)
    {
        rb.linearVelocity = velocity;
        horizontalInput = 0f;
        jumpRequested = false;
        knockbackControlTimer = Mathf.Max(knockbackControlTimer, controlLockDuration);
    }
}
