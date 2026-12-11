using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Health")]
    [SerializeField] private int numLives = 3;
    [SerializeField] private int maxLives = 4;
    [SerializeField] private float invulnerabilityTime = 1.5f;

    [Header("Damage Feedback")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashInterval = 0.1f;

    [Header("Combat")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.25f;
    [SerializeField] private float shootAnimDuration = 0.35f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Animator animator;
    private LivesUI livesUI;

    private float horizontalInput;
    private bool jumpPressed;
    private bool shootPressed;
    private bool isGrounded;

    private float invulnerabilityTimer;
    private Color originalColor;
    private float flashTimer;
    private bool isFlashingRed;

    private float fireTimer;
    private float shootAnimTimer;

    public int NumLives => numLives;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        originalColor = spriteRenderer.color;

        numLives = Mathf.Clamp(numLives, 0, maxLives);
        livesUI = FindFirstObjectByType<LivesUI>();
        UpdateLivesUI();
    }

    private void Update()
    {
        if (PauseController.IsPaused) return;

        ReadInput();
        UpdateTimers();
        HandleShootingInput();
    }

    private void FixedUpdate()
    {
        isGrounded = TouchingGround();
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            if (isGrounded)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
            }

            jumpPressed = false;
        }
    }

    private void LateUpdate()
    {
        if (PauseController.IsPaused) return;

        UpdateSpriteDirection();
        UpdateAnimations();
        HandleDamageFlash();
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                horizontalInput = 1f;
            else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                horizontalInput = -1f;

            if (keyboard.spaceKey.wasPressedThisFrame ||
                keyboard.wKey.wasPressedThisFrame ||
                keyboard.upArrowKey.wasPressedThisFrame)
            {
                jumpPressed = true;
            }

            if (keyboard.fKey.wasPressedThisFrame)
            {
                shootPressed = true;
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            shootPressed = true;
        }
    }

    private void UpdateTimers()
    {
        if (invulnerabilityTimer > 0f) invulnerabilityTimer -= Time.deltaTime;
        if (fireTimer > 0f) fireTimer -= Time.deltaTime;
        if (shootAnimTimer > 0f) shootAnimTimer -= Time.deltaTime;
    }

    private void HandleShootingInput()
    {
        if (!shootPressed) return;

        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireCooldown;
        }

        shootPressed = false;
    }

    private void Shoot()
    {
        shootAnimTimer = shootAnimDuration;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayShot();

        if (shotPrefab == null || firePoint == null) return;

        float direction = spriteRenderer.flipX ? -1f : 1f;
        Vector3 localOffset = firePoint.localPosition;
        Vector3 spawnPos = transform.position + new Vector3(Mathf.Abs(localOffset.x) * direction, localOffset.y, 0f);

        GameObject bullet = Instantiate(shotPrefab, spawnPos, Quaternion.identity);
        if (bullet.TryGetComponent(out ShotController shot))
        {
            shot.Launch(direction);
        }
    }

    private void UpdateSpriteDirection()
    {
        if (horizontalInput > 0f) spriteRenderer.flipX = false;
        else if (horizontalInput < 0f) spriteRenderer.flipX = true;
    }

    private void UpdateAnimations()
    {
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isRunning", horizontalInput != 0f);
        animator.SetBool("isShooting", shootAnimTimer > 0f);
    }

    private void HandleDamageFlash()
    {
        if (invulnerabilityTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                isFlashingRed = !isFlashingRed;
                spriteRenderer.color = isFlashingRed ? damageColor : originalColor;
                flashTimer = flashInterval;
            }
        }
        else if (spriteRenderer.color != originalColor)
        {
            spriteRenderer.color = originalColor;
            isFlashingRed = false;
            flashTimer = 0f;
        }
    }

    private bool TouchingGround()
    {
        Vector2 origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f);

        return hit.collider != null && hit.collider.CompareTag("Ground");
    }

    public void TakeDamage(int damage = 1)
    {
        if (PauseController.IsPaused || invulnerabilityTimer > 0f) return;

        numLives = Mathf.Max(0, numLives - damage);
        invulnerabilityTimer = invulnerabilityTime;
        isFlashingRed = true;
        spriteRenderer.color = damageColor;
        flashTimer = flashInterval;
        shootAnimTimer = 0f;

        animator.SetTrigger("Hurt");
        UpdateLivesUI();

        if (numLives <= 0)
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.LoseLevel();
            else
                Debug.LogWarning("Missing LevelManager in the scene.");
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDeath();
        }
    }

    public void AddLife(int amount = 1)
    {
        numLives = Mathf.Min(numLives + amount, maxLives);
        UpdateLivesUI();

        if (AudioManager.Instance != null) AudioManager.Instance.PlayLive();
    }

    private void UpdateLivesUI()
    {
        if (livesUI != null)
        {
            livesUI.UpdateLives(numLives, maxLives);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal") && LevelManager.Instance != null)
        {
            LevelManager.Instance.WinLevel(numLives);
        }
    }
}