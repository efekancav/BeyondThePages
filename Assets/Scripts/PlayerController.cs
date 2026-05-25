using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float crouchSpeed = 2f;
    public float rollSpeed = 8f;
    public float rollDuration = 0.4f;

    [Header("Jump Settings")]
    public float jumpHeightInTiles = 2.5f;
    public float jumpForwardDistanceInTiles = 5f;
    public float tileSize = 1f;

    [Header("Wall Slide")]
    public float wallSlideSpeed = 0f;

    [Header("Climb")]
    public float climbSpeed = 3f;

    [Header("Player Attack")]
    public Transform attackPoint;
    public float attackRadius = 0.5f;
    public float attackDamage = 25f;
    public LayerMask enemyLayer;
    public float attackHitDelay = 0.25f;

    [Header("Checks")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public Transform wallCheck;
    public float wallCheckRadius = 0.25f;
    public Transform headCheck;
    public float headCheckRadius = 0.2f;
    public LayerMask surfaceLayer;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator animator;
    public CapsuleCollider2D playerCollider;

    [Header("Crouch Collider")]
    public bool autoCalculateCrouchCollider = true;
    [Range(0.2f, 0.8f)] public float crouchHeightMultiplier = 0.38f;
    public Vector2 crouchColliderSize = new Vector2(0.55f, 0.25f);
    public Vector2 crouchColliderOffset = new Vector2(0.108f, -0.55f);

    [Header("Roll Collider")]
    public Vector2 rollColliderSize = new Vector2(0.79f, 0.85f);
    public Vector2 rollColliderOffset = new Vector2(0.108f, -0.45f);

    [Header("Crouch Stability")]
    public float groundedMemoryTime = 0.12f;

    private Vector2 standColliderSize;
    private Vector2 standColliderOffset;

    private float moveInput;
    private float verticalInput;

    private bool isGrounded;
    private bool wasGrounded;
    private bool isRunning;
    private bool isCrouching;
    private bool isRolling;
    private bool isWallSliding;
    private bool isShielding;

    private bool isOnLadder;
    private bool isClimbing;

    private bool isInDropZone;
    private float dropMaxFallSpeed;

    private float rollTimer;
    private int facingDirection = 1;

    private float jumpVelocity;
    private float jumpHorizontalVelocity;
    private float originalGravityScale;
    private float lastGroundedTime;

    private readonly HashSet<string> animatorParameters = new HashSet<string>();

    void Awake()
    {
        GetReferences();
        CacheAnimatorParameters();
    }

    void Start()
    {
        if (playerCollider != null)
        {
            standColliderSize = playerCollider.size;
            standColliderOffset = playerCollider.offset;

            if (autoCalculateCrouchCollider)
                CalculateCrouchCollider();
        }

        if (rb != null)
            originalGravityScale = rb.gravityScale;

        CalculateJumpValues();
    }

    void Update()
    {
        CheckEnvironment();
        HandleLanding();
        HandleInput();
        HandleJump();
        HandleRoll();
        HandleAttack();
        HandleShield();
        HandleFacing();
        UpdateCollider();
        UpdateAnimator();
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (isRolling)
        {
            rb.velocity = new Vector2(facingDirection * rollSpeed, rb.velocity.y);
            return;
        }

        HandleClimb();
        HandleMovement();
        HandleWallSlide();
        HandleDropZone();
    }

    void GetReferences()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (playerCollider == null)
            playerCollider = GetComponent<CapsuleCollider2D>();
    }

    void CacheAnimatorParameters()
    {
        animatorParameters.Clear();

        if (animator == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            animatorParameters.Add(parameter.name);
        }
    }

   void CalculateCrouchCollider()
{
    float newHeight = standColliderSize.y * crouchHeightMultiplier;

    // Collider küçülürken merkezi aşağı iner ama zeminin içine fazla gömülmez.
    float newOffsetY = standColliderOffset.y - ((standColliderSize.y - newHeight) * 0.30f);

    crouchColliderSize = new Vector2(standColliderSize.x * 0.9f, newHeight);
    crouchColliderOffset = new Vector2(standColliderOffset.x, newOffsetY);
}

    void CalculateJumpValues()
    {
        if (rb == null)
            return;

        float jumpHeight = jumpHeightInTiles * tileSize;
        float jumpDistance = jumpForwardDistanceInTiles * tileSize;
        float gravity = Mathf.Abs(Physics2D.gravity.y * rb.gravityScale);

        if (gravity <= 0f)
            gravity = Mathf.Abs(Physics2D.gravity.y);

        jumpVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);

        float timeToApex = jumpVelocity / gravity;
        float totalAirTime = timeToApex * 2f;

        jumpHorizontalVelocity = jumpDistance / totalAirTime;
    }

    void CheckEnvironment()
    {
        bool groundedNow = false;
        bool touchingWall = false;

        if (groundCheck != null)
            groundedNow = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, surfaceLayer);

        if (wallCheck != null)
            touchingWall = Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, surfaceLayer);

        isGrounded = groundedNow;

        if (isGrounded)
            lastGroundedTime = Time.time;

        isWallSliding = !isGrounded && touchingWall && !isClimbing && rb != null && rb.velocity.y <= 0f;
    }

    bool HasRecentGround()
    {
        return isGrounded || Time.time - lastGroundedTime <= groundedMemoryTime;
    }

    void HandleLanding()
    {
        if (!wasGrounded && isGrounded)
        {
            SetTriggerIfExists("Land");
        }

        wasGrounded = isGrounded;
    }

    void HandleInput()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        bool crouchPressed = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

        if (isRolling || isClimbing || isWallSliding)
        {
            isCrouching = false;
        }
        else if (crouchPressed && HasRecentGround() && !isShielding)
        {
            isCrouching = true;
        }
        else if (!crouchPressed && CanStandUp())
        {
            isCrouching = false;
        }

        isRunning = Input.GetKey(KeyCode.LeftShift)
                    && Mathf.Abs(moveInput) > 0.1f
                    && !isCrouching
                    && !isRolling
                    && !isShielding
                    && !isClimbing;
    }

    bool CanStandUp()
    {
        if (headCheck == null)
            return true;

        return !Physics2D.OverlapCircle(headCheck.position, headCheckRadius, surfaceLayer);
    }

    void HandleMovement()
    {
        if (rb == null)
            return;

        if (isClimbing)
        {
            rb.velocity = new Vector2(moveInput * walkSpeed, verticalInput * climbSpeed);

            if (Mathf.Abs(verticalInput) < 0.1f && Mathf.Abs(moveInput) < 0.1f)
                rb.velocity = Vector2.zero;

            return;
        }

        if (isShielding)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        if (isWallSliding)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        float currentSpeed = walkSpeed;

        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isRunning)
            currentSpeed = runSpeed;

        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
    }

    void HandleJump()
    {
        if (rb == null)
            return;

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W);

        if (!jumpPressed || isRolling || isShielding || isCrouching || isClimbing)
            return;

        if (isGrounded)
        {
            float horizontalVelocity = rb.velocity.x;

            if (Mathf.Abs(moveInput) > 0.1f)
            {
                float jumpMoveSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
                horizontalVelocity = Mathf.Sign(moveInput) * jumpMoveSpeed;
            }

            rb.velocity = new Vector2(horizontalVelocity, jumpVelocity);

            PlayJumpSFX();
            SetTriggerIfExists("Jump");

            return;
        }

        if (isWallSliding)
        {
            int jumpDirection = -facingDirection;

            rb.velocity = new Vector2(jumpDirection * jumpHorizontalVelocity, jumpVelocity);
            isWallSliding = false;
            isCrouching = false;

            PlayJumpSFX();
            SetTriggerIfExists("Jump");
        }
    }

    void HandleRoll()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl)
            && isGrounded
            && !isRolling
            && !isCrouching
            && !isShielding
            && !isClimbing)
        {
            isRolling = true;
            rollTimer = rollDuration;

            SetTriggerIfExists("Roll");
        }

        if (!isRolling)
            return;

        rollTimer -= Time.deltaTime;

        if (rollTimer <= 0f)
        {
            isRolling = false;
        }
    }

    void HandleAttack()
    {
        bool attackPressed = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0);

        if (!attackPressed)
            return;

        if (isRolling || isShielding || isCrouching || isClimbing)
            return;

        CancelInvoke(nameof(DealAttackDamage));

        int randomAttack = Random.Range(1, 4);

        SetIntegerIfExists("AttackIndex", randomAttack);
        SetTriggerIfExists("Attack");

        PlayHitSFX();

        Invoke(nameof(DealAttackDamage), attackHitDelay);
    }

    void DealAttackDamage()
    {
        if (attackPoint == null)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayer);

        HashSet<EnemyAI> hitEnemies = new HashSet<EnemyAI>();

        foreach (Collider2D hit in hits)
        {
            EnemyAI enemy = hit.GetComponentInParent<EnemyAI>();

            if (enemy == null)
                continue;

            if (!hitEnemies.Add(enemy))
                continue;

            Vector2 knockDirection = (hit.transform.position - transform.position).normalized;
            enemy.TakeDamage(attackDamage, knockDirection);
        }
    }

    void HandleShield()
    {
        isShielding = (Input.GetKey(KeyCode.K) || Input.GetMouseButton(1))
                      && !isRolling
                      && !isCrouching
                      && !isClimbing;

        if (isShielding && rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    void HandleClimb()
    {
        if (rb == null)
            return;

        if (!isOnLadder)
        {
            isClimbing = false;

            if (!isInDropZone)
                rb.gravityScale = originalGravityScale;

            return;
        }

        if (Mathf.Abs(verticalInput) > 0.1f)
            isClimbing = true;

        if (isClimbing)
            rb.gravityScale = 0f;
    }

    void HandleWallSlide()
    {
        if (!isWallSliding || rb == null)
            return;

        if (rb.velocity.y < -wallSlideSpeed)
        {
            rb.velocity = new Vector2(0f, -wallSlideSpeed);
        }
    }

    void HandleDropZone()
    {
        if (!isInDropZone || rb == null)
            return;

        if (rb.velocity.y < dropMaxFallSpeed)
        {
            rb.velocity = new Vector2(rb.velocity.x, dropMaxFallSpeed);
        }
    }

    void HandleFacing()
    {
        if (isRolling || isShielding)
            return;

        if (moveInput > 0.1f)
        {
            facingDirection = 1;
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (moveInput < -0.1f)
        {
            facingDirection = -1;
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    void UpdateCollider()
    {
        if (playerCollider == null)
            return;

        if (isRolling)
        {
            playerCollider.size = rollColliderSize;
            playerCollider.offset = rollColliderOffset;
            return;
        }

        if (isCrouching)
        {
            playerCollider.size = crouchColliderSize;
            playerCollider.offset = crouchColliderOffset;
            return;
        }

        playerCollider.size = standColliderSize;
        playerCollider.offset = standColliderOffset;
    }

    void UpdateAnimator()
    {
        if (animator == null || rb == null)
            return;

        SetFloatIfExists("Speed", Mathf.Abs(moveInput));
        SetFloatIfExists("YVelocity", rb.velocity.y);
        SetFloatIfExists("ClimbSpeed", Mathf.Abs(verticalInput));

        SetBoolIfExists("IsGrounded", isGrounded);
        SetBoolIfExists("IsRunning", isRunning);
        SetBoolIfExists("IsCrouching", isCrouching);
        SetBoolIfExists("IsWallSliding", isWallSliding);
        SetBoolIfExists("IsShielding", isShielding);
        SetBoolIfExists("IsClimbing", isClimbing);
        SetBoolIfExists("IsRolling", isRolling);
    }

    public void EnterDropZone(float gravity, float maxFall)
    {
        isInDropZone = true;
        dropMaxFallSpeed = maxFall;

        if (!isClimbing && rb != null)
            rb.gravityScale = gravity;
    }

    public void ExitDropZone()
    {
        isInDropZone = false;

        if (!isClimbing && rb != null)
            rb.gravityScale = originalGravityScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isOnLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isOnLadder = false;
            isClimbing = false;

            if (!isInDropZone && rb != null)
                rb.gravityScale = originalGravityScale;
        }
    }

    void PlayJumpSFX()
    {
        if (SFXManager.Instance != null && SFXManager.Instance.jump != null)
            SFXManager.Instance.PlaySFX(SFXManager.Instance.jump);
    }

    void PlayHitSFX()
    {
        if (SFXManager.Instance != null && SFXManager.Instance.hit != null)
            SFXManager.Instance.PlaySFX(SFXManager.Instance.hit);
    }

    void SetTriggerIfExists(string parameterName)
    {
        if (animator != null && animatorParameters.Contains(parameterName))
            animator.SetTrigger(parameterName);
    }

    void SetBoolIfExists(string parameterName, bool value)
    {
        if (animator != null && animatorParameters.Contains(parameterName))
            animator.SetBool(parameterName, value);
    }

    void SetFloatIfExists(string parameterName, float value)
    {
        if (animator != null && animatorParameters.Contains(parameterName))
            animator.SetFloat(parameterName, value);
    }

    void SetIntegerIfExists(string parameterName, int value)
    {
        if (animator != null && animatorParameters.Contains(parameterName))
            animator.SetInteger(parameterName, value);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheck.position, wallCheckRadius);
        }

        if (headCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(headCheck.position, headCheckRadius);
        }

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}